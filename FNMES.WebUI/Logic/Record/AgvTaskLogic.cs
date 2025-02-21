using FNMES.Entity.DTO.ApiData;
using FNMES.Entity.Param;
using FNMES.Entity.Record;
using FNMES.Utility.Core;
using FNMES.Utility.Logs;
using FNMES.Utility.Network;
using FNMES.WebUI.API;
using FNMES.WebUI.Logic.Base;
using FNMES.WebUI.Logic.Param;
using JinianNet.JNTemplate.Nodes;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Relational;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X509;
using ServiceStack;
using SoapCore.Meta;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;


namespace FNMES.WebUI.Logic.Record
{
    public class AgvTaskLogic : BaseLogic
    {
        ParamRecipeLogic recipeLogic = new ParamRecipeLogic();
        RecordStationTaskLogic recordStationTaskLogic = new RecordStationTaskLogic();
        private readonly object _lock = new object();

        //获得列表分页
        public List<RecordAgvTask> GetSList(int pageIndex, int pageSize, ref int totalCount, string index, string keyWord,string flag)
        {
            try
            {
                DateTime today = DateTime.Today;
                DateTime startTime = today;
                DateTime endTime = today.AddDays(1);
                var db = GetInstance();
                ISugarQueryable<RecordAgvTask> queryable = db.Queryable<RecordAgvTask>();
                if (!keyWord.IsNullOrEmpty())
                {
                    queryable = queryable.Where(it=>it.TaskId.Contains(keyWord));
                }
                if (flag == "true")
                {
                    queryable = queryable.Where(it => it.Status != "1");
                }
                //查询当日
                if (index == "1")
                {

                }
                //近7天
                else if (index == "2")
                {
                    today = DateTime.Today;
                    startTime = today.AddDays(-6);
                    endTime = today.AddDays(1);
                }
                //近1月
                else if (index == "3")
                {
                    today = DateTime.Today;
                    startTime = today.AddDays(-29);
                    endTime = today.AddDays(1);
                }
                //近3月
                else if (index == "4")
                {
                    today = DateTime.Today;
                    startTime = today.AddDays(-91);
                    endTime = today.AddDays(1);
                }
                queryable = queryable.SplitTable(startTime, endTime).Where(it => it.CreateTime >= startTime && it.CreateTime < endTime);
                return queryable.OrderByDescending(it => it.Id).ToPageList(pageIndex, pageSize, ref totalCount);
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询记录失败", e);
                return new List<RecordAgvTask>();
            }
        }


        //直接往Record_AgvTask插入数据
        public int InsertAgvTask(AgvTaskDeliverParamEx param ,bool enableCall, out RetMessage<AgvRet> retMessage)
        {
            var db = GetInstance();
            try
            {
                long primaryKey = SnowFlakeSingle.Instance.NextId();
                param.taskId = primaryKey.ToString();

                //用于插入数据库
                RecordAgvTask task = new RecordAgvTask();
                task.CopyMatchingProperties(param);
                task.TargetProcess = param.processTarget;
                task.StartProcess = param.processStart;
                task.CreateTime = DateTime.Now;
                task.Status = "0";
                task.Flag = "0";

                Logger.RunningInfo($"下发AGV任务，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region}");

                //db.Ado.BeginTran();
                var result = InsertSplitTableRow(task);
                AgvTaskDeliverParam deliverPara=new AgvTaskDeliverParam();
                deliverPara.CopyMatchingProperties(param);
                
                if (result == 0)
                {
                    retMessage = new RetMessage<AgvRet>();
                    retMessage.data = new AgvRet();
                    retMessage.data.Result = "-1";
                    retMessage.data.Msg = "上传数据库失败";
                    Logger.RunningInfo($"下发AGV任务失败，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region},上传数据库失败");
                    //db.Ado.RollbackTran();
                    return -1;
                }

                if (enableCall)
                {
                    var ret = APIMethod.Call(Url.AgvTaskDeliverUrl, deliverPara);
                    AgvRet agvRet = JsonConvert.DeserializeObject<AgvRet>(ret);
                    retMessage = new RetMessage<AgvRet>(agvRet, RetCode.Success, "");
                }
                else
                {
                    var agvData = new AgvRet(true,"","");
                    retMessage = new RetMessage<AgvRet>(agvData, RetCode.Success, "屏蔽调用AGV接口");
                }

                if (retMessage.data.IsNullOrEmpty())
                {
                    retMessage.data = new AgvRet();
                    retMessage.data.Result = "-1";
                    retMessage.data.Msg = "AGV无返回";
                    Logger.RunningInfo($"下发AGV任务失败，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region},AGV无返回");
                    //db.Ado.RollbackTran();
                    return -1;
                }
                else if (retMessage.data.Code != "0")
                {
                    retMessage.data = new AgvRet();
                    retMessage.data.Result = "-1";
                    retMessage.data.Msg = $"AGV返回失败代码{retMessage.data.Code}";
                    Logger.RunningInfo($"下发AGV任务失败，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region},AGV返回失败代码{retMessage.data.Code}");
                    //db.Ado.RollbackTran();
                    return -1;
                }
                
                retMessage.data.DataEx = param.taskId;
                //db.Ado.CommitTran();
                Logger.RunningInfo($"下发AGV任务成功，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region}");
                return 1;
            }
            catch (Exception e)
            {
                //db.Ado.RollbackTran();
                retMessage = new RetMessage<AgvRet>(new AgvRet(),RetCode.Error,"开启任务异常");
                Logger.ErrorInfo($"开启任务异常", e);
                return -1;
            }
        }
        //
        public int UpdateTaskStatus(RecordAgvTask param)
        {
            try
            {
                var db = GetInstance();
                //仅更新对应任务的状态
                db.Updateable<RecordAgvTask>().SetColumns(it => it.Status == param.Status).Where(it => it.TaskId == param.TaskId).SplitTable(tabs => tabs.Take(3));
                return 1;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo($"更新任务状态异常", e);
                return -1;
            }
        }

        public RecordAgvTask GetByTaskId(string taskId)
        {
            var db = GetInstance();
            var ret = db.Queryable<RecordAgvTask>().SplitTable(tab=>tab.Take(3)).Where(it => it.TaskId == taskId).First();
            return ret;
        }

    }
}
