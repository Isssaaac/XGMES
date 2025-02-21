using FNMES.Entity.DTO.ApiData;
using FNMES.Entity.Param;
using FNMES.Entity.Record;
using FNMES.Utility.Core;
using FNMES.Utility.Logs;
using FNMES.Utility.Network;
using FNMES.Utility.PLC;
using FNMES.WebUI.Filters;
using FNMES.WebUI.Logic.Param;
using FNMES.WebUI.Logic.Record;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using FNMES.Service.WebService;
using FNMES.WebUI.API;
using System.Linq;
using FNMES.WebUI.Logic;

//进工位请求光栅:PC置位进入请求→PLC屏蔽光栅/打开卷帘门后，复位进入请求→PC读取进入请求为0，通过接口告诉AGV可以进入→AGV反馈已进入，PC置位已进入→PLC启用光栅/关闭卷帘门后，PLC复位已进入
//岀工位请求光栅:PC置位离开请求→PLC屏蔽光栅/打开卷帘门后，复位离开请求→PC读取离开请求为0，通过接口告诉AGV可以进入→AGV反馈已离开，PC置位已离开→PLC启用光栅/关闭卷帘门后，PLC复位已离开
//每个工位理论上都配置了光栅请求，没有光栅的工位，理论上也可以不给，根据实际情况确定要不要启用
//区域到终点的上料BUSY由服务器来置位/复位，置位BUSY前要先给物料类型
//起点到终点的上料BUSY由单机来置位/复位，置位BUSY前要先给物料类型
//AGV在区域点请求最终工位，读取的是终点所有机台的上料请求，理论上只有一个AGV在轮训(不允许多个)
//静置库查询状态，只是转了一手传感器感应信号
//单机采用"推"的形式来下发任务，既是，查询下一个工位的上料请求，和自己工位的出料请求是否都为1，才下发任务
//特殊的机台有区域点的话，出料的单机只管出料的请求，而上料的单机只管上料的请求
//所有机台采用单握手的方式来交互，即发起方置请求，接收方复位请求，以请求为0作为流程的结束信号，BUSY作为状态，用于反馈已收到

namespace FNMES.WebUI.API.agv
{
    [ApiController]
    public class AgvController : Controller
    {
        AgvTaskLogic agvTaskLogic = new AgvTaskLogic();
        ParamRecipeLogic paramRecipeLogic = new ParamRecipeLogic();
        ParamRouteLogic paramRouteLogic = new ParamRouteLogic();

        //AGV调用-->WMS:任务下发反馈
        [Route("api/agv/taskReport")]
        [HttpPost]
        public AgvRet TaskReport(dynamic param)
        {
            AgvRet ret;
            string paramStr = Convert.ToString(param);
            TaskReportParam model = JsonConvert.DeserializeObject<TaskReportParam>(paramStr);

            var currentTask = agvTaskLogic.GetByTaskId(model.taskId);
            
            if (currentTask.IsNullOrEmpty())
            {
                ret = new AgvRet(false, "找不到对应任务号", string.Empty);
                LogHelper.Error($"任务下发反馈，找不到对应程序号，参数为{param}");
                return ret;
            }

            string taskType = "";
            if (!currentTask.CallType.IsNullOrEmpty())
                taskType = "静置库任务";
            else if (!currentTask.Target.IsNullOrEmpty())
                taskType = "点对点任务";
            else if (!currentTask.Region.IsNullOrEmpty())
                taskType = "区域任务";
            else
                taskType = "未知任务";
            LogHelper.Error($"任务下发反馈，任务号为:{model.taskId}，任务状态为:{model.taskStatus},任务类型:{taskType}");

            int updateRet = -1;
            bool result = false;
            string message = "";

            //1:成功（AGV退回前置节点后再反馈）AGV放料成功
            //3:取消
            //4:已开始(AGV任务开始时反馈)
            //6:离开起点(AGV在起点取货完成，开始退回前置节点时反馈)AGV取料成功
            //10:AGV取货完成，放货行走中
            switch (model.taskStatus)
            {
                case 1:
                    //点对点的放料完成,区域的可以不管，静置库需要寄存器有静置库放料寄存器
                    if (!currentTask.Target.IsNullOrEmpty())
                    {
                        var targetAgvWipInDone = PLCManager.GetPLCAskWipInHand(currentTask.Target);
                        Logger.OperateInfo($"AGV调用任务反馈，任务号{currentTask},任务类型{taskType}，返回结果1(AGV放料成功)");
                        result = PLCManager.write(targetAgvWipInDone, 0);
                    }
                    break;
                case 3:

                    break;
                case 4:
                    
                    break;                
                case 10:
                    //取料完成
                    //Agv出料完成
                    if (!currentTask.Start.IsNullOrEmpty())
                    {
                        var startAgvWipOutDone = PLCManager.GetPLCAskWipOutHand(currentTask.Start);
                        Logger.OperateInfo($"AGV调用任务反馈，任务号{currentTask},任务类型{taskType}，返回结果10(AGV出料完成)");
                        result = PLCManager.write(startAgvWipOutDone, 0);
                    }
                    break;
                default:
                    break;
            }
            if (result)
            {
                
                RecordAgvTask recordAgvTask = new RecordAgvTask();
                recordAgvTask.TaskId = model.taskId;
                recordAgvTask.Status = model.taskStatus.ToString();
                updateRet = agvTaskLogic.UpdateTaskStatus(recordAgvTask);
                if (updateRet >= 0)
                {
                    result = false;
                    message = "更新数据库失败";
                }
            }
            else
                message = "PLC写入失败";
            ret = new AgvRet(result , message, string.Empty);
            return ret;
        }

        //AGV调用，在区域点请求最终工位(AGV轮询)
        //在写busy为1前，要写工序和类型，只在这个地方需要给工序和类型，其余地方由单机给
        [Route("api/agv/askTarget")]
        [HttpPost]
        public AgvRet AskTarget(dynamic param)
        {
            AgvRet ret;
            string paramStr = Convert.ToString(param);
            AskTargetParam model = JsonConvert.DeserializeObject<AskTargetParam>(paramStr);
            if (model.IsNullOrEmpty())
            {
                ret = new AgvRet(false, "参数错误", "");
                return ret;
            }

            //获取到当前任务,需要当前任务的产品类型，工序，类型从ParamRecipe中转为PlcCode，工序从ParamRoute中转为ProcessPlcCode
            var currentTask = agvTaskLogic.GetByTaskId(model.taskId);

            if (currentTask.IsNullOrEmpty())
            {
                ret = new AgvRet(false, "找不到对应任务号", string.Empty);
                return ret;
            }

            if (currentTask.TargetProcess.IsNullOrEmpty() || currentTask.ProductType.IsNullOrEmpty())
            {
                ret = new AgvRet(false, "任务中工序为空或者类型为空", string.Empty);
               return ret;
            }

            //获取Agv上料请求寄存器
            var found = PLCManager.GetFinalTargets(currentTask.Region ,out List<string> hands, out List<string> busys, out List<string> types,out List<string> processes);
            paramRouteLogic.GetPlcCodeByProcessCode(currentTask.TargetProcess, out int processPlcCode);
            paramRecipeLogic.GetPlcCodeByRecipeName(currentTask.ProductType ,out int typePlcCode);
            if (typePlcCode == -1 || processPlcCode == -1)
            {
                ret = new AgvRet(false, "产品类型或工序类型错误", string.Empty);
                return ret;
            }

            bool result = false;
            short hand = -1;
            short busy = -1;
            string message = "";
            List<short> values = new List<short>();
            for(int i = 0; i < hands.Count;i++ )
            {
                result = PLCManager.read(hands[i], out hand);
                result = PLCManager.read(busys[i], out busy);
                if (!result)
                {
                    ret = new AgvRet(false, "读取plc失败", string.Empty);
                    return ret;
                }
                //如果读取到请求
                if (hand == 1 && busy == 0)
                {
                    //写工序给plc
                    PLCManager.write(processes[i], (short)processPlcCode);
                    //写类型给plc
                    PLCManager.write(types[i], (short)typePlcCode);
                    //写BUSY给plc
                    PLCManager.write(busys[i], 1);
                    int index = busys[i].IndexOf("_PLC请求上料BUSY");
                    string name = busys[i].Substring(0, index);
                    ret = new AgvRet(true, "", name);
                    Logger.OperateInfo($"区域-终点，发送AGV前往放料{index}");
                    return ret;
                }
            }
            ret = new AgvRet(result, message, "");
            return ret;
        }

        //AGV调用，获取静置库状态，只是获取状态(传感器是否有料)
        [Route("api/agv/getStaticLibStatus")]
        [HttpPost]
        public AgvRet GetStaticLibStatus()
        {
            AgvRet ret;
            bool result = false;
            short[] value;
            //只有一个寄存器，长度为46(静置库个数)
            result = PLCManager.read("静置库状态", out value);
            if (!result)
            {
                ret = new AgvRet(false, "", "");
                ret.Msg = "读取plc失败";
                return ret;
            }
            List<string> valStr = new List<string>();
            for (int i = 0; i < value.Length; i++)
            {
                valStr.Add($"\"工位{i+1}\":{value[i] == 1}");
            }
            string data = String.Join(",", valStr);
            ret = new AgvRet(true, "", data);
            return ret;
        }



        /// <summary>
        /// 光栅安全请求
        /// 1、接受到agv通过光栅请求，置位plc寄存器,发起请求
        /// 2、agv会轮训光栅请求，直到plc给了ok
        /// </summary>
        /// <param name="gratingNo">通过工位编号获取对应接驳台响应</param>
        /// <param name="accessType">1.安全光栅进入;2.安全光栅离开</param>
        /// <returns></returns>
        //AGV调用，请求进入光栅
        [Route("api/agv/askCurtain")]
        [HttpPost]
        public AgvRet AskCurtain(dynamic param)
        {
            AgvRet ret;
            string paramStr = Convert.ToString(param);
            AskCurtainParam model = JsonConvert.DeserializeObject<AskCurtainParam>(paramStr);
            LogHelper.Info($"{JsonConvert.SerializeObject(model)} 发起光栅请求");

            if (model.IsNullOrEmpty())
            {
                ret = new AgvRet(false, "参数异常", "");
                return ret;
            }

            var routes = paramRouteLogic.GetTableList<ParamRoute>();
            ParamRoute route = new ParamRoute();
            //去掉_In和_Out就得到光栅编号
            var gratingNo = model.gratingNo.Replace("_I1", "").Replace("_O1", "").Replace("_I", "").Replace("_O", "");
            if (!routes.Exists(it => it.CurtainCode.Contains(gratingNo)))
            {
                ret = new AgvRet(false, "光栅名称异常", "");
                return ret;
            }
            route = routes.Where(it => it.CurtainCode.Contains(gratingNo)).First();
            int curtainTimeout = 3000;
            if (!route.IsNullOrEmpty())
            {
                if (int.TryParse(route.CurtainTimeOut, out int routeTimeout))
                    curtainTimeout = curtainTimeout > routeTimeout ? curtainTimeout : routeTimeout;
            }

            //命名应该为{工位编码_In}代表光栅从工位外进入工位，accessType为1代表请求通过，为2代表已经通过
            bool result = false;

            if (model.gratingNo.Contains("_I"))
            {
                var agvAskEnter = PLCManager.GetAgvAskEnter(gratingNo);
                var agvAskLeave = PLCManager.GetAgvAskLeave(gratingNo);

                if (model.gratingNo.Contains("_I1"))
                {
                    result = PLCManager.write(agvAskLeave, 1);
                    LogHelper.Operate($"收到光栅编号{model.gratingNo}，调用任务反馈，AGV请求离开，写入{agvAskLeave}=1,结果{result}");
                    if (result)
                    {
                        _ = helper.loopAskCurtainAsync(agvAskLeave, model.peripheralsId, curtainTimeout).ContinueWith(t =>
                        {
                            if (t.IsFaulted)
                                Logger.ErrorInfo("监控光栅状态时异常", t.Exception);
                        });
                        ret = new AgvRet(true, "", "");
                        return ret;
                    }
                    else
                    {
                        ret = new AgvRet(false, "plc操作失败", "");
                        return ret;
                    }
                }
                else
                {
                    result = PLCManager.write(agvAskEnter, 1);
                    LogHelper.Operate($"收到光栅编号{model.gratingNo}，调用任务反馈，AGV请求进入，写入{agvAskEnter}=1,结果{result}");
                    if (result)
                    {
                        _ = helper.loopAskCurtainAsync(agvAskEnter, model.peripheralsId, curtainTimeout).ContinueWith(t =>
                        {
                            if (t.IsFaulted)
                                Logger.ErrorInfo("监控光栅状态时异常", t.Exception);
                        });
                        ret = new AgvRet(true, "", "");
                        return ret;
                    }
                    else
                    {
                        ret = new AgvRet(false, "plc操作失败", "");
                        return ret;
                    }
                }
            }
            else if (model.gratingNo.Contains("_O"))
            {
                var agvIsEntered = PLCManager.GetAgvIsEntered(gratingNo);
                var agvIsLeft = PLCManager.GetAgvIsLeft(gratingNo);

                if (model.gratingNo.Contains("_O1"))
                {
                    result = PLCManager.write(agvIsLeft, 1);
                    LogHelper.Operate($"收到光栅编号{model.gratingNo}，调用任务反馈，AGV已离开，写入{agvIsLeft}=1,结果{result}");
                    if (result)
                    {
                        Task.Run(() => helper.loopAskCurtainAsync(agvIsLeft, model.peripheralsId, curtainTimeout));
                        ret = new AgvRet(true, "", "");
                        return ret;
                    }
                    else
                    {
                        ret = new AgvRet(false, "plc操作失败", "");
                        return ret;
                    }
                }
                else
                {
                    result = PLCManager.write(agvIsEntered, 1);
                    LogHelper.Operate($"收到光栅编号{model.gratingNo}，调用任务反馈，AGV已进去，写入{agvIsEntered}=1,结果{result}");
                    if (result)
                    {
                        Task.Run(() => helper.loopAskCurtainAsync(agvIsEntered, model.peripheralsId, curtainTimeout));
                        ret = new AgvRet(true, "", "");
                        return ret;
                    }
                    else
                    {
                        ret = new AgvRet(false, "plc操作失败", "");
                        return ret;
                    }
                }
            }

            ret = new AgvRet(result, "光栅名称异常", "");
            return ret;
        }

        [Route("api/agv/taskDeliver")]
        [HttpPost]
        public RetMessage<AgvRet> AgvTaskDeliverApi(dynamic param)
        {
            string paramStr = Convert.ToString(param);
            AgvTaskDeliverParamEx model = JsonConvert.DeserializeObject<AgvTaskDeliverParamEx>(paramStr);
            LogHelper.Info($"{JsonConvert.SerializeObject(model)} 下发任务！");
            WebServiceContract web = new WebServiceContract();
            var ret = web.AgvTaskDeliver(model);
            return ret;
        }

        [Route("api/agv/staticLibTaskDeliver")]
        [HttpPost]
        public RetMessage<AgvRet> AgvStaticLibTaskDeliverApi(dynamic param)
        {
            string paramStr = Convert.ToString(param);
            AgvStaticLibTaskDeliverParam model = JsonConvert.DeserializeObject<AgvStaticLibTaskDeliverParam>(paramStr);
            LogHelper.Info($"{JsonConvert.SerializeObject(model)} 下发静置库任务！");
            WebServiceContract web = new WebServiceContract();
            var ret = web.AgvStaticLibTaskDeliver(model);
            return ret;
        }
    }

    public static class helper
    {
        public static async Task loopAskCurtainAsync(string safeRegName,string peripheralsId, int curtainTimeout = 3000)
        {
            AskCurtainFeedbackParam askCurtainFeedbackParam = new AskCurtainFeedbackParam();
            try
            {
                //5是超时时间
                TimeSpan timeout = TimeSpan.FromMilliseconds(curtainTimeout);
                DateTime startTime = DateTime.Now;

                short value = -1;
                bool result = false;
                while (true)
                {
                    result = PLCManager.read(safeRegName, out value);
                    if (!result)
                    {
                        LogHelper.Error($"读取光栅安全<{safeRegName}>失败");
                        askCurtainFeedbackParam.status = "2";
                        askCurtainFeedbackParam.reason = "读取plc失败";
                        askCurtainFeedbackParam.peripheralsId = peripheralsId;
                        break;
                    }

                    if (value == 0)
                    {
                        LogHelper.Error($"读取光栅安全<{safeRegName}>为0");
                        askCurtainFeedbackParam.status = "1";
                        askCurtainFeedbackParam.peripheralsId = peripheralsId;
                        break;
                    }
                    else
                        await Task.Delay(100);

                    if (DateTime.Now - startTime > timeout)
                    {
                        LogHelper.Error($"读取光栅安全<{safeRegName}>超时");
                        askCurtainFeedbackParam.status = "2";
                        askCurtainFeedbackParam.reason = "PLC光栅安全返回超时";
                        askCurtainFeedbackParam.peripheralsId = peripheralsId;
                        break;
                    }
                }
                //异步
                string ret = APIMethod.Call(FNMES.WebUI.API.Url.AgvAskCurtainFeedbackUrl, askCurtainFeedbackParam);
                LogHelper.Operate($"光栅反馈{ret}");
                var retMessage = ret.ToObject<RetMessage<AgvRet>>();
                return;
            }
            catch (Exception e)
            {
                LogHelper.Error($"读取光栅安全<{safeRegName}>异常", e);
                askCurtainFeedbackParam.status = "2";
                askCurtainFeedbackParam.reason = "系统异常";
                askCurtainFeedbackParam.peripheralsId = peripheralsId;
                try
                {

                    APIMethod.Call(FNMES.WebUI.API.Url.AgvAskCurtainFeedbackUrl, askCurtainFeedbackParam);
                    LogHelper.Operate($"光栅反馈[{askCurtainFeedbackParam.status},{askCurtainFeedbackParam.reason},{askCurtainFeedbackParam.peripheralsId}]");


                }
                catch (Exception callEx)
                {
                    LogHelper.Error("发送反馈失败", callEx);

                }
                return;
            }
        }
    }
}