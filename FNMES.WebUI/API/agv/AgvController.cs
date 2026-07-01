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
using System.Threading;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using Org.BouncyCastle.Asn1.X509;
using static OfficeOpenXml.ExcelErrorValue;
using Org.BouncyCastle.Ocsp;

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
        // 创建 Stopwatch 实例

        // 创建 Stopwatch 实例1111

        //AGV调用-->WMS:任务下发反馈
        [Route("api/agv/taskReport")]
        [HttpPost]
        public AgvRet TaskReport(dynamic param)
        {
            try
            {


                Stopwatch stopwatch = new Stopwatch();
                Stopwatch stopwatchtotal = new Stopwatch();
                // 开始计时
                stopwatch.Start();
                stopwatchtotal.Start();

                AgvRet ret;
                string paramStr = Convert.ToString(param);
                TaskReportParam model = JsonConvert.DeserializeObject<TaskReportParam>(paramStr);
                if (model == null)
                {
                    ret = new AgvRet(false, "参数无法转换为正常数据", string.Empty);
                    LogHelper.Error($"AGV调用任务反馈，参数无法转换为正常数据,AGV发送: {paramStr}");
                    return ret;
                }
                LogHelper.Info($"AGV调用任务反馈，任务号为:{model.taskId}开始");
                //这个任务是我们自身的
                Stopwatch taskIdSw = new Stopwatch();
                taskIdSw.Start();
                var currentTask = agvTaskLogic.GetByTaskId(model.taskId);
                taskIdSw.Stop();
                LogHelper.Info($"AGV调用任务反馈，任务号为:{model.taskId},当前任务为:{currentTask},查询任务耗时:{taskIdSw.ElapsedMilliseconds}");

                if (currentTask.IsNullOrEmpty())
                {
                    ret = new AgvRet(false, "找不到对应任务号", string.Empty);
                    LogHelper.Error($"任务下发反馈，找不到对应程序号，参数为{param}");
                    // 停止计时
                    stopwatch.Stop();
                    Logger.ErrorInfo($"AGV调用任务反馈，任务号{model.taskId},不在光大数据库,耗时{stopwatch.ElapsedMilliseconds}毫秒");
                    MesLogManager.LogInfo("AGV调用任务下发反馈", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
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

                LogHelper.Info($"AGV调用任务反馈，任务号为:{model.taskId}，任务状态为:{model.taskStatus},任务类型:{taskType}");

                bool result = false;
                string message = "";
                int i = 0;
                //1:成功（AGV退回前置节点后再反馈）AGV放料成功
                //3:取消
                //4:已开始(AGV任务开始时反馈)
                //6:离开起点(AGV在起点取货完成，开始退回前置节点时反馈)AGV取料成功
                //10:AGV取货完成，放货行走中

                Stopwatch stopwatchplc = new Stopwatch();
                stopwatchplc.Start();
                switch (model.taskStatus)
                {

                    case 1:
                        //点对点的放料完成,区域的可以不管，静置库需要寄存器有静置库放料寄存器

                        if (!currentTask.Target.IsNullOrEmpty())
                        {
                            var targetAgvWipInDone = PLCManager.GetPLCAskWipInHand(currentTask.Target);
                            var targetAgvWipInDoneBUSY = PLCManager.GetPLCAskWipInBusy(currentTask.Target);
                            Logger.RunningInfo($"AGV调用任务反馈，任务号{model.taskId},返回结果1(AGV放料成功)");
                            do
                            {
                                result = PLCManager.write(targetAgvWipInDone, 0);
                                if (result)
                                {
                                    i = i + 1;
                                    PLCManager.write(targetAgvWipInDoneBUSY, 0);
                                    Logger.RunningInfo($"AGV调用任务反馈，任务号{model.taskId},返回结果1(AGV放料成功),写入PLC名称:{targetAgvWipInDoneBUSY},值:{0}");
                                    if (i > 4)
                                    {
                                        Logger.RunningInfo($"AGV调用任务反馈，任务号{model.taskId},返回结果1(AGV放料成功),写入PLC名称:{targetAgvWipInDoneBUSY},值:{0}，进入重写循环");
                                        Thread.Sleep(100);
                                        break;
                                    }
                                }
                            } while (result == false);
                            stopwatchplc.Stop();
                            Logger.RunningInfo($"AGV调用任务反馈，任务号{model.taskId}，返回结果1(AGV放料成功)，结果为:{result}，写PLC结束，耗时:{(int)stopwatchplc.Elapsed.TotalMilliseconds}ms");
                            if (!result)
                            {
                                message = $"AGV调用任务反馈，任务号{model.taskId},返回结果1(AGV放料成功),PLC写入失败,寄存器名称{targetAgvWipInDone}";
                                Logger.RunningInfo(message);
                                Logger.ErrorInfo(message);
                            }
                        }
                        else
                        {
                            message = $"AGV调用任务反馈，返回状态1,任务号{currentTask.TaskId},终点为空";
                            Logger.ErrorInfo(message);
                        }
                        break;
                    case 9:
                        //取料完成
                        //Agv出料完成
                        if (!currentTask.Start.IsNullOrEmpty())
                        {
                            var startAgvWipOutDone = PLCManager.GetPLCAskWipOutHand(currentTask.Start);
                            var startAgvWipOutDoneBUSY = PLCManager.GetPLCAskWipOutBusy(currentTask.Start);
                            do
                            {
                                result = PLCManager.write(startAgvWipOutDone, 0);
                                if (result)
                                {
                                    i = i + 1;
                                    PLCManager.write(startAgvWipOutDoneBUSY, 0);
                                    Logger.RunningInfo($"AGV调用任务反馈，任务号{model.taskId}，返回结果9(AGV出料完成)，写入PLC名称:{startAgvWipOutDoneBUSY},值:{0}");
                                    if (i > 4)
                                    {
                                        Logger.RunningInfo($"AGV调用任务反馈，任务号{model.taskId}，返回结果9(AGV出料完成)，写入PLC名称:{startAgvWipOutDoneBUSY},值:{0}，进入重写循环");
                                        Thread.Sleep(100);
                                        break;
                                    }
                                }
                            } while (result == false);
                            stopwatchplc.Stop();
                            Logger.RunningInfo($"AGV调用任务反馈，任务号{model.taskId}，返回结果9(AGV出料完成)，结果为:{result}，写PLC结束，耗时:{(int)stopwatchplc.Elapsed.TotalMilliseconds}ms");
                            if (!result)
                            {
                                message = $"AGV调用任务反馈，任务号{model.taskId},返回结果9(AGV出料完成),PLC写入失败,寄存器名称{startAgvWipOutDone}";
                                Logger.RunningInfo(message);
                                Logger.ErrorInfo(message);
                            }
                        }
                        else
                        {
                            message = $"AGV调用任务反馈，返回状态9,任务号{currentTask.TaskId},起点为空";
                            Logger.ErrorInfo(message);
                        }
                        break;
                    default:
                        result = true;
                        break;
                }
                //成功了，就进入这个分支，这个分支会更新任务状态，只更新1,3,9,20，其余不管
                if (result)
                {
                    RecordAgvStatus recordAgvTask = new RecordAgvStatus();
                    recordAgvTask.任务号 = model.taskId;

                    Stopwatch sqlstopwatch = new Stopwatch();
                    sqlstopwatch.Start();
                    agvTaskLogic.UpdateAgvStatus(recordAgvTask, model.taskStatus, "", "");
                    sqlstopwatch.Stop();

                    Logger.RunningInfo($"AGV调用任务反馈更新数据库,任务号{model.taskId},状态为{model.taskStatus},耗时{sqlstopwatch.ElapsedMilliseconds}毫秒");
                }
                ret = new AgvRet(result, message, string.Empty);
                // 停止计时
                stopwatchtotal.Stop();
                Logger.RunningInfo($"AGV调用任务反馈,任务号{model.taskId},状态为{model.taskStatus},总耗时{stopwatchtotal.ElapsedMilliseconds}毫秒");
                MesLogManager.LogInfo("AGV调用任务下发反馈", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                return ret;
            }
            catch (Exception ex)
            {
                LogHelper.Error($"任务下发反馈，执行错误，参数为{param}",ex);
                return new AgvRet(false, $"任务下发反馈，执行错误,信息:{ex.Message}", string.Empty);
            }
        }

        //AGV调用，在区域点请求最终工位(AGV轮询)
        //在写busy为1前，要写工序和类型，只在这个地方需要给工序和类型，其余地方由单机给
        private static readonly object lockObj = new object();
        //区域轮询加锁
        [Route("api/agv/askTarget")]
        [HttpPost]
        public AgvRet AskTarget(dynamic param)
        {
            Stopwatch stopwatch = new Stopwatch();
            lock (lockObj) // 在方法开始时加锁
            {
                // 开始计时
                stopwatch.Start();
                AgvRet ret;
                string paramStr = Convert.ToString(param);
                bool result = false;
                bool result1 = false;
                bool result2 = false;
                string message = "";
                string target = "";
                string json = "";
                AskTargetParam model = JsonConvert.DeserializeObject<AskTargetParam>(paramStr);
                if (model.region == "GreenTray")
                {
                    //绿盘到焊接下线接驳台
                    short run1hand = -1;
                    short run1busy = -1;
                    short run2hand = -1;
                    short run2busy = -1;
                    string busyname = "";
                    
                    AgvTaskDeliverParamEx paramEx = new AgvTaskDeliverParamEx();
                    result1 = PLCManager.read("HP_1_PLC请求上料BUSY", out run1busy);
                    result2 = PLCManager.read("HP_2_PLC请求上料BUSY", out run2busy);
                    result1 = PLCManager.read("HP_1_PLC请求上料握手", out run1hand);
                    
                    result2 = PLCManager.read("HP_2_PLC请求上料握手", out run2hand);
                    
                    if (run1hand==1&& run1busy==0)
                    {
                        //符合区域到焊接下线接驳台1
                        
                        
                        busyname = "HP_1_PLC请求上料BUSY";
                        
                            int InAgvTarget = -1;
                            paramEx.taskId = model.taskId;
                            paramEx.target = "HP_1";
                            paramEx.region = model.region;
                            InAgvTarget = agvTaskLogic.InsertAgvTarget(paramEx);
                            //updateRet = agvTaskLogic.UpdateTaskTarget(recordAgvTask);
                            if (InAgvTarget == -1)
                            {
                                result = false;
                                message = "更新任务号的终点失败";
                                target = "";
                                Logger.RunningInfo($"区域轮询，任务号{paramEx.taskId},更新终点HP_1失败");
                            }
                            else
                            {
                                result = true;
                                message = "";
                                target = "HP_1";
                                PLCManager.write("HP_1_PLC请求上料BUSY", 1);
                                Logger.RunningInfo($"区域轮询，任务号{paramEx.taskId},终点HP_1");
                            }
                        
                    }
                    else if (run2hand == 1 && run2busy == 0)
                    {
                        //符合区域到焊接下线接驳台2

                        busyname = "HP_2_PLC请求上料BUSY";
                        
                            int InAgvTarget = -1;
                            paramEx.taskId = model.taskId;
                            paramEx.target = "HP_2";
                            paramEx.region = model.region;
                            InAgvTarget = agvTaskLogic.InsertAgvTarget(paramEx);
                            //updateRet = agvTaskLogic.UpdateTaskTarget(recordAgvTask);
                            if (InAgvTarget == -1)
                            {
                                result = false;
                                message = "更新任务号的终点失败";
                                target = "";
                                Logger.RunningInfo($"区域轮询，任务号{paramEx.taskId},更新终点HP_2失败");
                            }
                            else
                            {
                                result = true;
                                message = "";
                                target = "HP_2";
                                PLCManager.write("HP_2_PLC请求上料BUSY", 1);                                
                                Logger.RunningInfo($"区域轮询，任务号{paramEx.taskId},终点HP_2");
                            }
                        
                    }
                    ret = new AgvRet(result, message, target);
                    MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                    return ret;
                }
                else
                {
                    if (model.IsNullOrEmpty())
                    {
                        ret = new AgvRet(false, "参数错误", "");
                        // 停止计时
                        stopwatch.Stop();
                        Logger.RunningInfo($"区域轮询，任务号{model.taskId},参数错误,耗时{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }

                    //获取到当前任务,需要当前任务的产品类型，工序，类型从ParamRecipe中转为PlcCode，工序从ParamRoute中转为ProcessPlcCode
                    var currentTask = agvTaskLogic.GetByTaskId(model.taskId);

                    if (currentTask.IsNullOrEmpty())
                    {
                        ret = new AgvRet(false, "找不到对应任务号", string.Empty);
                        // 停止计时
                        stopwatch.Stop();
                        Logger.RunningInfo($"区域轮询，任务号{model.taskId},不在光大数据库,耗时{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }

                    if (currentTask.TargetProcess.IsNullOrEmpty() || currentTask.ProductType.IsNullOrEmpty())
                    {
                        ret = new AgvRet(false, "任务中工序为空或者类型为空", string.Empty);
                        stopwatch.Stop();
                        Logger.RunningInfo($"区域轮询，任务号{model.taskId},任务工序或类型为空,耗时{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }
                    if (currentTask.Region == "P12_Z120")
                    {
                        Logger.RunningInfo($"堆叠区域轮询，区域点为P12_Z120");
                        short busy = -1;
                        short hand = -1;
                        string[] handarray = { "P12_Z120_1_PLC请求上料握手", "P12_Z120_2_PLC请求上料握手", "P12_Z120_3_PLC请求上料握手", "P12_Z120_4_PLC请求上料握手" };
                        string[] busyarray = { "P12_Z120_1_PLC请求上料BUSY", "P12_Z120_2_PLC请求上料BUSY", "P12_Z120_3_PLC请求上料BUSY", "P12_Z120_4_PLC请求上料BUSY" };
                        bool[] boolArray = { true, true, true, true };
                        // 创建工位
                        var stations = new Station[]
                        {
                        new Station("P12_Z120_1", true),
                        new Station("P12_Z120_2", true),
                        new Station("P12_Z120_3", true),
                        new Station("P12_Z120_4", true)
                        };
                        for (int i = 0; i < 4; i++)
                        {
                            // 读取PLC状态
                            result = PLCManager.read(busyarray[i], out busy);
                            result = PLCManager.read(handarray[i], out hand);
                            boolArray[i] = !(hand == 1 && busy == 0);
                            // 根据hand和busy的值更新工位状态
                            stations[i] = new Station($"P12_Z120_{i + 1}", boolArray[i]);
                        }
                        Logger.RunningInfo($"堆叠区域轮询，区域点P12_Z120_1状态{boolArray[0]};P12_Z120_2状态{boolArray[1]};P12_Z120_3状态{boolArray[2]};P12_Z120_4状态{boolArray[3]}");
                        // 创建组
                        var group1 = new Group(1);
                        group1.AddStation(stations[0]);
                        group1.AddStation(stations[1]);

                        var group2 = new Group(2);
                        group2.AddStation(stations[2]);

                        var group3 = new Group(3);
                        group3.AddStation(stations[3]);

                        // 创建工位分配器
                        var allocator = new MultiGroupAllocator();
                        allocator.AddGroup(group1);
                        allocator.AddGroup(group2);
                        allocator.AddGroup(group3);

                        // 分配工位,输出分配的工位编号
                        var allocatedStationId = allocator.AllocateStation();
                        if (allocatedStationId== "NO")
                        {
                            ret = new AgvRet(result, message, "");
                            json = JsonConvert.SerializeObject(ret);
                            //string retn = ret.ToString();
                            // 停止计时
                            stopwatch.Stop();
                            Logger.RunningInfo($"区域轮询，任务号{currentTask.TaskId},反馈AGV{json},耗时{stopwatch.ElapsedMilliseconds}毫秒");
                            MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                            return ret;
                        }
                        Logger.RunningInfo($"堆叠区域轮询，区域点P12_Z120,终点{allocatedStationId}");
                        int updateRet = -1;
                        ret = new AgvRet(false, "", "");
                        RecordAgvTask recordAgvTask = new RecordAgvTask();
                        recordAgvTask.TaskId = model.taskId;
                        recordAgvTask.Target = allocatedStationId;
                        updateRet = agvTaskLogic.UpdateTaskTarget(recordAgvTask);
                        if (updateRet == -1)
                        {
                            result = false;
                            message = "更新任务号的终点失败";
                            target = "";
                            // 停止计时
                            stopwatch.Stop();
                            Logger.RunningInfo($"区域轮询，任务号{recordAgvTask.TaskId},更新终点{allocatedStationId}失败,耗时{stopwatch.ElapsedMilliseconds}毫秒");
                        }
                        else
                        {
                            string busyname = "";
                            foreach (var item in busyarray)
                            {
                                if (item.StartsWith(allocatedStationId))
                                {
                                    result = PLCManager.write(item, 1);
                                    busyname = item;
                                }
                            }

                            if (result)
                            {

                                message = "";
                                target = allocatedStationId;

                                string ProcessName = agvTaskLogic.GetstationName(allocatedStationId, recordAgvTask.TargetProcess);
                                RecordAgvStatus recordAgvTask1 = new RecordAgvStatus();
                                recordAgvTask1.任务号 = model.taskId;
                                //    recordAgvTask.Status = model.taskStatus.ToString();
                                //     updateRet = agvTaskLogic.UpdateTaskTarget(recordAgvTask);
                                agvTaskLogic.UpdateAgvStatus(recordAgvTask1, 20, allocatedStationId, ProcessName);
                                // 停止计时
                                stopwatch.Stop();
                                Logger.RunningInfo($"区域轮询，任务号{model.taskId},终点{allocatedStationId},耗时{stopwatch.ElapsedMilliseconds}毫秒");
                                Thread.Sleep(1500);
                            }
                            else
                            {
                                ret = new AgvRet(false, "", "");
                                Logger.RunningInfo($"区域轮询，任务号{model.taskId},写入PLC{busyname}=1失败,耗时{stopwatch.ElapsedMilliseconds}毫秒");
                                MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                                return ret;
                            }
                        }
                        ret = new AgvRet(result, message, target);
                        MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }
                    else
                    {
                        //获取Agv上料请求寄存器
                        var found = PLCManager.GetFinalTargets(currentTask.Region, out List<string> hands, out List<string> busys, out List<string> types, out List<string> processes);
                    paramRouteLogic.GetPlcCodeByProcessCode(currentTask.TargetProcess, out int processPlcCode);
                    paramRecipeLogic.GetPlcCodeByRecipeName(currentTask.ProductType, out int typePlcCode);
                    if (typePlcCode == -1 || processPlcCode == -1)
                    {
                        ret = new AgvRet(false, "产品类型或工序类型错误", string.Empty);
                        MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }


                    short hand = -1;
                    short busy = -1;
                    List<short> values = new List<short>();
                    for (int i = 0; i < hands.Count; i++)
                    {
                        result = PLCManager.read(busys[i], out busy);
                        result = PLCManager.read(hands[i], out hand);
                        
                        if (!result)
                        {
                            ret = new AgvRet(false, "读取plc失败", target);
                            MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                            return ret;
                        }
                        //如果读取到请求
                        if (hand == 1 && busy == 0)
                        {
                            int updateRet = -1;
                            //写工序给plc
                            PLCManager.write(processes[i], (short)processPlcCode);
                            //写类型给plc
                            PLCManager.write(types[i], (short)typePlcCode);
                            //写BUSY给plc
                            PLCManager.write(busys[i], 1);
                            int index = busys[i].IndexOf("_PLC请求上料BUSY");
                            string name = busys[i].Substring(0, index);
                            ret = new AgvRet(false, "", "");
                            RecordAgvTask recordAgvTask = new RecordAgvTask();
                            recordAgvTask.TaskId = model.taskId;
                            recordAgvTask.Target = name;
                            updateRet = agvTaskLogic.UpdateTaskTarget(recordAgvTask);
                            if (updateRet == -1)
                            {
                                result = false;
                                message = "更新任务号的终点失败";
                                target = "";
                                // 停止计时
                                stopwatch.Stop();
                                Logger.RunningInfo($"区域轮询，任务号{currentTask.TaskId},更新终点{name}失败,耗时{stopwatch.ElapsedMilliseconds}毫秒");
                            }
                            else
                            {
                                result = PLCManager.write(busys[i], 1);
                                
                                if(result)
                                {

                                    message = "";
                                    target = name;
                                    
                                    string ProcessName = agvTaskLogic.GetstationName(name, currentTask.TargetProcess);
                                    RecordAgvStatus recordAgvTask1 = new RecordAgvStatus();
                                    recordAgvTask1.任务号 = model.taskId;
                                    //    recordAgvTask.Status = model.taskStatus.ToString();
                                    //     updateRet = agvTaskLogic.UpdateTaskTarget(recordAgvTask);
                                    agvTaskLogic.UpdateAgvStatus(recordAgvTask1, 20, name, ProcessName);
                                    // 停止计时
                                    stopwatch.Stop();
                                    Logger.RunningInfo($"区域轮询，任务号{currentTask.TaskId},终点{name},耗时{stopwatch.ElapsedMilliseconds}毫秒");
                                    Thread.Sleep(1500);
                                }
                                else
                                {
                                    ret = new AgvRet(false, "", "");
                                    Logger.RunningInfo($"区域轮询，任务号{currentTask.TaskId},写入PLC{busys[i]}=1失败,耗时{stopwatch.ElapsedMilliseconds}毫秒");
                                        MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                                        return ret;
                                }
                            }
                            ret = new AgvRet(result, message, target);
                                MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                                return ret;
                            }
                    }
                    
                    ret = new AgvRet(result, message, "");
                    json = JsonConvert.SerializeObject(ret);
                    //string retn = ret.ToString();
                    // 停止计时
                    stopwatch.Stop();
                    Logger.RunningInfo($"区域轮询，任务号{currentTask.TaskId},反馈AGV{json},耗时{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用区域轮询", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }
                }
            }
        }

        //AGV调用，获取静置库状态，只是获取状态(传感器是否有料)
        [Route("api/agv/getStaticLibStatus")]
        [HttpPost]
        public getStaticLibStatus GetStaticLibStatus()
        {
            Stopwatch stopwatch = new Stopwatch();
            // 开始计时
            stopwatch.Start();
            getStaticLibStatus ret;
            
            bool result = false;
            short[] value;
            //只有一个寄存器，长度为46(静置库个数)
            result = PLCManager.read("静置库状态", out value);
            if (!result)
            {
                ret = new getStaticLibStatus(false, "", new JObject());
                ret.Msg = "读取plc失败";
                // 停止计时
                stopwatch.Stop();
                //输出耗时
                LogHelper.Info($"AGV获取静置库状态，读取PLC失败，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                MesLogManager.LogInfo("AGV调用获取静置库状态", $"光大返回: {ret.ToJson()} ");
                return ret;
            }
            List<string> valStr = new List<string>();
            for (int i = 0; i < value.Length; i++)
            {
                //valStr.Add($"\"JZGW{i+1}\":{value[i] == 1}");
                //valStr.Add($"\"JZGW{i + 1}\": {value[i] == 1}");
                valStr.Add($"\"JZGW{i + 1}\": {(value[i] == 1).ToString().ToLower()}");
            }
            string datastring = "{" + String.Join(",", valStr) + "}";
            JObject data = JObject.Parse(datastring);
            ret = new getStaticLibStatus(true, "", data);
            // 停止计时
            stopwatch.Stop();
            //输出耗时
            LogHelper.Info($"AGV获取静置库状态，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
            MesLogManager.LogInfo("AGV调用获取静置库状态", $"光大返回: {ret.ToJson()} ");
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
            Stopwatch stopwatch = new Stopwatch();
            //开始计时
            stopwatch.Start();
            AgvRet ret;
            string paramStr = Convert.ToString(param);
            AskCurtainParam model = JsonConvert.DeserializeObject<AskCurtainParam>(paramStr);
            LogHelper.Info($"AGV调用光栅请求，参数为{JsonConvert.SerializeObject(model)} ");
            
            if (model.IsNullOrEmpty())
            {
                ret = new AgvRet(false, "参数异常", "");
                LogHelper.Info($"AGV调用光栅请求，光栅请求id:{model.peripheralsId}，参数异常");
                MesLogManager.LogInfo("AGV调用光栅请求", $"参数异常，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                return ret;
            }

            var routes = paramRouteLogic.GetTableList<ParamRoute>();
            ParamRoute route = new ParamRoute();
            //去掉_In和_Out就得到光栅编号
            var gratingNo = model.gratingNo.Replace("_I1", "").Replace("_O1", "").Replace("_I", "").Replace("_O", "");
            if (!routes.Exists(it => it.CurtainCode.Contains(gratingNo)))
            {
                ret = new AgvRet(false, "光栅名称异常", "");
                LogHelper.Info($"AGV调用光栅请求，光栅请求id:{model.peripheralsId}，光栅名称异常");
                MesLogManager.LogInfo("AGV调用光栅请求", $"光栅名称异常，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                return ret;
            }

            route = routes.Where(it => it.CurtainCode.Contains(gratingNo)).First();
            int curtainTimeout = 10000;
            if (!route.IsNullOrEmpty())
            {
                if (int.TryParse(route.CurtainTimeOut, out int routeTimeout))
                    curtainTimeout = curtainTimeout > routeTimeout ? curtainTimeout : routeTimeout;
            }

            //命名应该为{工位编码_In}代表光栅从工位外进入工位，accessType为1代表请求通过，为2代表已经通过
            bool result = false;
            //AGV不带载发送PLC请求=1， AGV带载发送PLC请求2
            short value = 1;
            string loadState = "不带载";
            if (short.Parse(model.loadState) == 3) {
                value = 2;
                loadState = "带载";
            }
            rasterQueueExample rasterQueueExample = new rasterQueueExample();

            //_I是离开光栅
            if (model.gratingNo.Contains("_I"))
            {
                var agvAskEnter = PLCManager.GetAgvAskEnter(gratingNo);
                var agvAskLeave = PLCManager.GetAgvAskLeave(gratingNo);

                if (model.gratingNo.Contains("_I1"))
                {
                    Stopwatch plcStopwatch = new Stopwatch();
                    plcStopwatch.Start();
                    result = PLCManager.write(agvAskLeave, value);
                    plcStopwatch.Stop();

                    LogHelper.Info($"AGV调用光栅请求，收到光栅编号{model.gratingNo}，光栅请求id:{model.peripheralsId},AGV请求离开光栅,loadState={model.loadState},判定：{loadState}，写入{agvAskLeave}={value},结果{result},plc写入耗时:{plcStopwatch.ElapsedMilliseconds}ms");
                    if (result)
                    {
                        RecordAGVraster AGV = new RecordAGVraster();
                        AGV.任务ID = model.peripheralsId;
                        AGV.光栅PLC名称 = agvAskLeave;
                        AGV.光栅AGV名称 = model.gratingNo;
                        AGV.有效 = "1";
                        
                        result = rasterQueueExample.InAgvraster(AGV);
                        
                        if (!result)
                        {
                            ret = new AgvRet(false, "数据库异常raster", "");
                            MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求离开光栅，数据库异常，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                            return ret;
                        }
                        //请求添加进缓存区轮询
                        result = rasterQueueExample.AddToQueue(agvAskLeave);
                        if (!result)
                        {
                            ret = new AgvRet(false, "入队列异常Queue", "");
                            MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求离开光栅，入队列异常，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                            return ret;
                        }
                        stopwatch.Stop();
                        LogHelper.Info($"AGV调用光栅请求，光栅请求id:{model.peripheralsId}，AGV请求离开光栅，正常完成，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                        ret = new AgvRet(true, "", "");
                        MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求离开光栅，正常完成，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }
                    else
                    {
                        ret = new AgvRet(false, "plc操作失败", "");
                        stopwatch.Stop();
                        LogHelper.Info($"AGV调用光栅请求，光栅请求id:{model.peripheralsId}，AGV请求离开光栅，plc操作失败，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求离开光栅，plc操作失败，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }
                }
                else
                {
                    Stopwatch plcStopwatch = new Stopwatch();
                    plcStopwatch.Start();
                    result = PLCManager.write(agvAskEnter, value);
                    plcStopwatch.Stop();
                    LogHelper.Info($"AGV调用光栅请求，收到光栅编号{model.gratingNo}，光栅请求id:{model.peripheralsId},调用任务反馈，AGV请求进入,loadState={model.loadState},判定：{loadState}，写入{agvAskEnter}={value},结果{result},plc写入耗时:{plcStopwatch.ElapsedMilliseconds}ms");
                    if (result)
                    {
                        RecordAGVraster AGV = new RecordAGVraster();
                        AGV.任务ID = model.peripheralsId;
                        AGV.光栅PLC名称 = agvAskEnter;
                        AGV.光栅AGV名称 = model.gratingNo;
                        AGV.有效 = "1";
                        //上传本次请求到数据库
                        result = rasterQueueExample.InAgvraster(AGV);
                        if (!result)
                        {
                            ret = new AgvRet(false, "数据库异常raster", "");
                            MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求进入光栅，数据库异常raster，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                            return ret;
                        }
                        //请求添加进缓存区轮询
                        result = rasterQueueExample.AddToQueue(agvAskEnter);
                        if (!result)
                        {
                            ret = new AgvRet(false, "入队列异常Queue", "");
                            MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求进入光栅，入队列异常Queue，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                            return ret;
                        }
                        ret = new AgvRet(true, "", "");
                        // 停止计时
                        stopwatch.Stop();
                        //输出耗时
                        LogHelper.Info($"AGV调用光栅请求，光栅请求id:{model.peripheralsId}，AGV请求进入光栅，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用光栅请求", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }
                    else
                    {
                        ret = new AgvRet(false, "plc操作失败", "");
                        // 停止计时
                        stopwatch.Stop();
                        //输出耗时
                        LogHelper.Info($"AGV调用光栅请求，光栅请求id:{model.peripheralsId}，AGV请求进入光栅，plc操作失败，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用光栅请求", $"agv请求进入光栅，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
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
                    Stopwatch plcStopwatch = new Stopwatch();
                    plcStopwatch.Start();
                    result = PLCManager.write(agvIsLeft, 1);
                    plcStopwatch.Stop();

                    LogHelper.Info($"AGV调用光栅请求，收到光栅编号{model.gratingNo}，光栅请求id:{model.peripheralsId}，AGV请求已离开光栅，写入{agvIsLeft}=1,结果{result},,plc写入耗时:{plcStopwatch.ElapsedMilliseconds}ms");
                    if (result)
                    {
                        RecordAGVraster AGV = new RecordAGVraster();
                        AGV.任务ID = model.peripheralsId;
                        AGV.光栅PLC名称 = agvIsLeft;
                        AGV.光栅AGV名称 = model.gratingNo;
                        AGV.有效 = "1";
                        //上传本次请求到数据库
                        result= rasterQueueExample.InAgvraster(AGV);
                        if (!result)
                        {
                            ret = new AgvRet(false, "数据库异常raster", "");
                            MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求已离开光栅，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                            return ret;
                        }
                        //请求添加进缓存区轮询
                        result = rasterQueueExample.AddToQueue(agvIsLeft);
                        if (!result)
                        {
                            ret = new AgvRet(false, "入队列异常Queue", "");
                            MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求已离开光栅，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                            return ret;
                        }
                        ret = new AgvRet(true, "", "");
                        // 停止计时
                        stopwatch.Stop();
                        //输出耗时
                        LogHelper.Info($"光栅请求id:{model.peripheralsId}，AGV请求已离开光栅,完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用光栅请求", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }
                    else
                    {
                        ret = new AgvRet(false, "plc操作失败", "");
                        // 停止计时
                        stopwatch.Stop();
                        //输出耗时
                        LogHelper.Info($"光栅请求id:{model.peripheralsId}，AGV请求已离开光栅，plc操作失败，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用光栅请求", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }
                }
                else
                {
                    result = PLCManager.write(agvIsEntered, 1);
                    LogHelper.Info($"收到光栅编号{model.gratingNo}，光栅请求id:{model.peripheralsId}，AGV请求已进入光栅，写入{agvIsEntered}=1,结果{result}");
                    if (result)
                    {
                        RecordAGVraster AGV = new RecordAGVraster();
                        AGV.任务ID = model.peripheralsId;
                        AGV.光栅PLC名称 = agvIsEntered;
                        AGV.光栅AGV名称 = model.gratingNo;
                        AGV.有效 = "1";
                        //上传本次请求到数据库
                        result = rasterQueueExample.InAgvraster(AGV);
                        if (!result)
                        {
                            ret = new AgvRet(false, "数据库异常raster", "");
                            MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求已进入光栅，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                            return ret;
                        }
                        //请求添加进缓存区轮询
                        result = rasterQueueExample.AddToQueue(agvIsEntered);
                        if (!result)
                        {
                            ret = new AgvRet(false, "入队列异常Queue", "");
                            MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求已进入光栅，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                            return ret;
                        }

                        ret = new AgvRet(true, "", "");
                        // 停止计时
                        stopwatch.Stop();
                        //输出耗时
                        LogHelper.Info($"AGV调用光栅请求，AGV请求已进入光栅，光栅请求id:{model.peripheralsId}，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用光栅请求", $"AGV请求已进入光栅，AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }
                    else
                    {
                        ret = new AgvRet(false, "plc操作失败", "");
                        // 停止计时
                        stopwatch.Stop();
                        //输出耗时
                        LogHelper.Info($"AGV调用光栅请求，AGV请求已进入光栅，光栅请求id:{model.peripheralsId}，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                        MesLogManager.LogInfo("AGV调用光栅请求", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
                        return ret;
                    }
                }
            }

            ret = new AgvRet(result, "光栅名称异常", "");
            // 停止计时
            stopwatch.Stop();
            //输出耗时
            LogHelper.Info($"AGV调用光栅请求，光栅请求id:{model.peripheralsId}，光栅名称异常，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
            MesLogManager.LogInfo("AGV调用光栅请求", $"AGV发送: {paramStr},光大返回: {ret.ToJson()} ");
            return ret;
        }
        
        [Route("api/agv/taskDeliver")]
        [HttpPost]
        public RetMessage<AgvRet> AgvTaskDeliverApi(dynamic param)
        {
            Stopwatch stopwatch = new Stopwatch();
            // 开始计时
            stopwatch.Start();
            string paramStr = Convert.ToString(param);
            AgvTaskDeliverParamEx model = JsonConvert.DeserializeObject<AgvTaskDeliverParamEx>(paramStr);
            LogHelper.Info($"{JsonConvert.SerializeObject(model)} 下发任务！");
            WebServiceContract web = new WebServiceContract();
            var ret = web.AgvTaskDeliver(model);
            // 停止计时
            stopwatch.Stop();
            //输出耗时
            LogHelper.Info($"下发非静置库任务id:{model.taskId}，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
            MesLogManager.LogInfo("光大下发AGV非静置库任务", $"光大发送: {model.ToJson()},AGV返回: {ret.ToJson()} ");
            return ret;
        }

        [Route("api/agv/staticLibTaskDeliver")]
        [HttpPost]
        public async Task<RetMessage<AgvRet>> AgvStaticLibTaskDeliverApi(dynamic param)
        {
            Stopwatch stopwatch = new Stopwatch();
            // 开始计时
            stopwatch.Start();
            string paramStr = Convert.ToString(param);
            AgvStaticLibTaskDeliverParam model = JsonConvert.DeserializeObject<AgvStaticLibTaskDeliverParam>(paramStr);
            LogHelper.Info($"{JsonConvert.SerializeObject(model)} 下发静置库任务！");
            WebServiceContract web = new WebServiceContract();
            var ret = await web.AgvStaticLibTaskDeliver(model);
            // 停止计时
            stopwatch.Stop();
            //输出耗时
            LogHelper.Info($"下发静置库任务id:{model.taskId}，完成耗时:{stopwatch.ElapsedMilliseconds}毫秒");
            MesLogManager.LogInfo("光大下发AGV静置库任务", $"光大发送: {model.ToJson()},AGV返回: {ret.ToJson()} ");
            return ret;
        }
    }

    public static class helper
    {
        public static async Task loopAskCurtainAsync(string safeRegName,string peripheralsId, int curtainTimeout = 15000)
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
                LogHelper.Info($"光大调用光栅请求反馈，AGV返回报文{ret}");
                //LogHelper.Info($"光大MES调用光栅反馈发送报文{run}");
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