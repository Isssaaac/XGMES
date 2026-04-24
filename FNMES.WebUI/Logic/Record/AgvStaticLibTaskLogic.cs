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
using SoapCore.Meta;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;


namespace FNMES.WebUI.Logic.Record
{
    public class AgvStaticLibTaskLogic : BaseLogic
    {
        //直接往Param_AgvTask插入数据
        public async Task<RetMessage<AgvRet>> InsertAgvStaticLibTask(AgvStaticLibTaskDeliverParam param)
        {
            RetMessage<AgvRet> retMessage = new RetMessage<AgvRet>();
            try
            {
                
                long primaryKey = SnowFlakeSingle.Instance.NextId();
                param.taskId = primaryKey.ToString();

                RecordAgvTask task = new RecordAgvTask();
                task.CopyMatchingProperties(param);
                task.CreateTime = DateTime.Now;

                Logger.RunningInfo($"下发静置库AGV任务，任务号:{task.TaskId},呼叫类型:{task.CallType},物料类型:{task.ProductType}");
                if (param.callType == "1")
                {
                    
                    //task.Target = "BYJZSL2";
                    task.Start = param.stationCode;
                }
                else if (param.callType == "2")
                {
                    //task.Start = "BYJZSL2";
                    task.Target=param.stationCode;
                }
                var db = GetInstance();
                //Db.BeginTran();
                var result = InsertSplitTableRow(task);
                if (result == 0)
                {
                    retMessage = new RetMessage<AgvRet>();
                    retMessage.data = new AgvRet();
                    retMessage.data.Result = "-1";
                    retMessage.data.Msg = "上传AGV数据失败";
                    Logger.RunningInfo($"下发静置库AGV任务失败，任务号:{task.TaskId},呼叫类型:{task.CallType},物料类型:{task.ProductType},上传数据库失败");
                    //Db.RollbackTran();
                    return retMessage;
                }
                string ret =  await APIMethod.CallAsync(Url.AgvStaticLibTaskDeliverUrl, param);
                AgvRet agvRet = JsonConvert.DeserializeObject<AgvRet> (ret);
                retMessage = new RetMessage<AgvRet>(agvRet, RetCode.Success, "");
                //retMessage = ret.ToObject<RetMessage<AgvRet>>();
                if (agvRet.Data == "超时")
                {
                    retMessage.data.Code = "0";
                    retMessage.data.Result = "0";
                    retMessage.data.Msg = "AGV响应超时";
                    Logger.RunningInfo($"下发AGV任务超时，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region},AGV无返回");
                }
                else
                {
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = new AgvRet();
                        retMessage.data.Result = "-1";
                        retMessage.data.Msg = "AGV无返回";
                        Logger.RunningInfo($"下发静置库AGV任务失败，任务号:{task.TaskId},呼叫类型:{task.CallType},物料类型:{task.ProductType},AGV无返回");
                        //Db.RollbackTran();
                        return retMessage;
                    }
                    else if (retMessage.data.Code != "0")
                    {
                        retMessage.data = new AgvRet();
                        retMessage.data.Result = "-1";
                        retMessage.data.Msg = $"AGV返回异常代码{retMessage.data.Code},异常信息{retMessage.data.Msg}";
                        Logger.RunningInfo($"下发静置库AGV任务失败，任务号:{task.TaskId},呼叫类型:{task.CallType},物料类型:{task.ProductType}。AGV返回异常代码{retMessage.data.Code},异常信息{retMessage.data.Msg}");
                        //Db.RollbackTran();
                        return retMessage;
                    }
                }
                return retMessage;
            }
            catch (Exception e)
            {
                //Db.RollbackTran();
                retMessage = new RetMessage<AgvRet>(new AgvRet(), RetCode.Error, "开启静置库任务异常");
                Logger.ErrorInfo($"开启静置库任务异常", e);
                return retMessage;
            }
        }
    }
}
