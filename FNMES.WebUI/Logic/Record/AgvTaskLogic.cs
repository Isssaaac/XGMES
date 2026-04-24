using FNMES.Entity.DTO.ApiData;
using FNMES.Entity.Param;
using FNMES.Entity.Record;
using FNMES.Utility.Core;
using FNMES.Utility.Logs;
using FNMES.Utility.Network;
using FNMES.WebUI.API;
using FNMES.WebUI.Logic.Base;
using FNMES.WebUI.Logic.Param;
using JinianNet.JNTemplate;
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
                //var result = InsertSplitTableRow(task);
                AgvTaskDeliverParam deliverPara=new AgvTaskDeliverParam();
                deliverPara.CopyMatchingProperties(param);
                if (deliverPara.taskType == "")
                {
                    deliverPara.taskType = "Transport";
                }
                //if (result == 0)
                //{
                //    retMessage = new RetMessage<AgvRet>();
                //    retMessage.data = new AgvRet();
                //    retMessage.data.Result = "-1";
                //    retMessage.data.Msg = "上传数据库失败";
                //    Logger.RunningInfo($"下发AGV任务失败，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region},上传数据库失败");
                //    //db.Ado.RollbackTran();
                //    return -1;
                //}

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
                if (retMessage.data.Data=="超时")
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
                        Logger.RunningInfo($"下发AGV任务失败，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region},AGV无返回");
                        //db.Ado.RollbackTran();
                        return -1;
                    }
                    else if (retMessage.data.Code != "0")
                    {
                        string msg = retMessage.data.Msg;
                        retMessage.data = new AgvRet();
                        retMessage.data.Result = "-1";
                        retMessage.data.Msg = $"AGV返回失败代码{retMessage.data.Code}，失败msg：{msg}";
                        Logger.RunningInfo($"下发AGV任务失败，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region},AGV返回失败代码{retMessage.data.Code}");
                        //db.Ado.RollbackTran();
                        return -1;
                    }
                }
                
                retMessage.data.DataEx = param.taskId;
                var result = InsertSplitTableRow(task);
                if (result == 0)
                {
                    Logger.RunningInfo($"数据插入失败，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region}");
                    retMessage = new RetMessage<AgvRet>(new AgvRet(), RetCode.Error, $"数据插入失败，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region},请手动插入，或者取消Agv任务");
                    return -1;
                }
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

        //换盘上传任务
        public int InsertAgvTarget(AgvTaskDeliverParamEx param)
        {
            var db = GetInstance();
            try
            {
                //long primaryKey = SnowFlakeSingle.Instance.NextId();
                //param.taskId = primaryKey.ToString();

                //用于插入数据库
                RecordAgvTask task = new RecordAgvTask();
                task.CopyMatchingProperties(param);
                task.TargetProcess = param.processTarget;
                task.StartProcess = param.processStart;
                task.CreateTime = DateTime.Now;
                task.Status = "0";
                task.Flag = "0";
                var result = InsertSplitTableRow(task);
                Logger.RunningInfo($"下发AGV任务，任务号:{task.TaskId},起点:{task.Start},终点:{task.Target},区域:{task.Region}");
                return 0;
            }
            catch (Exception e)
            {
                //db.Ado.RollbackTran();                
                Logger.ErrorInfo($"AGV轮询换盘区域上传异常", e);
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
                db.Updateable<RecordAgvTask>().SetColumns(it => it.Status == param.Status).Where(it => it.TaskId == param.TaskId).SplitTable(tabs => tabs.Take(3)).ExecuteCommand();
                return 1;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo($"更新任务状态异常", e);
                return -1;
            }
        }

        public int UpdateTaskTarget(RecordAgvTask param)
        {
            try
            {
                var db = GetInstance();
                //仅更新对应任务的终点
                db.Updateable<RecordAgvTask>().SetColumns(it => it.Target == param.Target).Where(it => it.TaskId == param.TaskId).SplitTable(tabs => tabs.Take(3)).ExecuteCommand();
                return 1;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo($"更新终点异常", e);
                return -1;
            }
        }

        public int UpdateAgvStatus(RecordAgvStatus param,int value,string Target,string TargetName)
        {
            try
            {
                
                var db = GetInstance();
                if (value == 1)
                {
                    var result = db.Updateable<RecordAgvStatus>()
                          .SetColumns(it => it.任务状态1 == "终点放料完成") // 设置任务状态1为"终点放料完成"
                          .Where(it => it.任务号 == param.任务号) // 只更新任务号为1的记录
                          .ExecuteCommand(); // 执行更新操作
                }else if (value == 3)
                {
                    var result = db.Updateable<RecordAgvStatus>()
                         .SetColumns(it => it.任务状态3 == "任务取消") // 设置任务状态3为"任务取消"
                         .Where(it => it.任务号 == param.任务号) // 只更新任务号为1的记录
                         .ExecuteCommand(); // 执行更新操作
                }else if(value == 9)
                {
                    var result = db.Updateable<RecordAgvStatus>()
                         .SetColumns(it => it.任务状态9 == "起点取料完成") // 设置任务状态9为"起点取料完成"
                         .Where(it => it.任务号 == param.任务号) // 只更新任务号为1的记录
                         .ExecuteCommand(); // 执行更新操作
                }else if(value == 20)
                {
                    var result = db.Updateable<RecordAgvStatus>()
                         .SetColumns(it => it.终点位置编码 == Target) // 设置终点位置编码为Target
                         .SetColumns(it => it.终点位置名称 == TargetName)
                         .Where(it => it.任务号 == param.任务号) // 只更新任务号为1的记录
                         .ExecuteCommand(); // 执行更新操作
                }
                else
                {
                    return 1;
                }               
                return 1;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo($"更新终点异常", e);
                return -1;
            }
        }

        public string GetstationName(string PositionCode,string ProcessCode)
        {
            string ProcessName = "";
            var db = GetInstance();
            // 查询 Param_Route 表中 PositionCode == "A" 且 ProcessCode == "A1" 的 StationName 字段值
            ProcessName = db.Queryable<ParamRoute>()
                                .Where(it => it.PositionCode == PositionCode && it.ProcessCode == ProcessCode)
                                .Select(it => it.ProcessName)
                                .First(); // 获取第一个匹配的 StationName

            return ProcessName;
        }

        public RecordAgvTask GetByTaskId(string taskId)
        {
            var db = GetInstance();
            var ret = db.Queryable<RecordAgvTask>().SplitTable(tab=>tab.Take(3)).Where(it => it.TaskId == taskId).First();
            return ret;
        }


        //AGV光栅任务ID上传数据库
        public bool InsertAgvraster(RecordAGVraster param)
        {
            var db = GetInstance();
            try
            {
                //用于插入数据库
                var ret = db.Insertable(param).SplitTable().ExecuteCommand();                
                return true;
            }
            catch (Exception e)
            {
                //db.Ado.RollbackTran();                
                Logger.ErrorInfo($"AGV光栅任务ID上传数据库失败", e);
                return false;
            }
        }

        //AGV光栅任务ID更新有效值
        public bool UpdateAgvraster(string ID)
        {
            var db = GetInstance();
            try
            {
                var result = db.Updateable<RecordAGVraster>()
                         .SetColumns(it => it.有效 == "0") // 设置本条任务失效
                         .Where(it => it.任务ID == ID) // 只更新任务号对应的记录
                         .ExecuteCommand(); // 执行更新操作
                if (result == 1)
                {
                    return true;
                }
                else
                    return false;
                
            }
            catch (Exception e)
            {
                //db.Ado.RollbackTran();                
                Logger.ErrorInfo($"AGV光栅任务ID更新失败", e);
                return false;
            }
        }

        
        //查询AGV光栅任务最新的ID
        public AgvRasterResult  SelectAgvraster(string rasterPLCname)
        {
            var db = GetInstance();

            try
            {
                var result = db.Queryable<RecordAGVraster>()
                         .Where(it => it.光栅PLC名称 == rasterPLCname && it.有效 == "1") // 只查询任务号对应的记录
                         .OrderBy(r => r.CreateTime, OrderByType.Desc)  // 按照时间字段 CreateTime 降序排序
                         .Take(1)  // 只取最新的一条记录
                         .Select(r => new { r.任务ID, r.光栅AGV名称 })  // 选择 任务ID 和 光栅AGV名称
                         .First();  // 获取结果中的第一条记录

                if (result != null)
                {
                    return new AgvRasterResult
                    {
                        任务ID = result.任务ID,
                        光栅AGV名称 = result.光栅AGV名称
                    };

                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                //db.Ado.RollbackTran();                
                Logger.ErrorInfo($"AGV光栅任务ID更新失败", e);
                return null;
            }
        }

        //查询AGV光栅缓存区
        public string SelectAgvraster_cache()
        {
            var db = GetInstance();
            var result = "";
            try
            {  
                // 查询 `record` 表中最新的一条数据的字段 C 的值
                 result = db.Queryable<RecordAGVraster_cache>()
                    .OrderBy(r => r.CreateTime, OrderByType.Desc)  // 按照时间字段 data 降序排序
                    .Take(1)  // 只取最新的一条记录
                    .Select(r => r.光栅AGV名称集合)  // 只选择字段 C
                    .First();  // 获取结果
                return result;
            }
            catch (Exception e)
            {
                //db.Ado.RollbackTran();                
                Logger.ErrorInfo($"AGV光栅任务ID更新失败", e);
                return "-1";
            }
        }


        //更新AGV光栅请求缓存区
        public bool UpdateAgvraster_cache(string gratingNo_cache)
        {
            var db = GetInstance();
            try
            {
                var result = db.Updateable<RecordAGVraster_cache>()
                            .SetColumns(it => it.光栅AGV名称集合 == gratingNo_cache)
                            .Where(r => r.CreateTime == db.Queryable<RecordAGVraster_cache>().OrderByDescending(x => x.CreateTime).Select(x => x.CreateTime).First())
                            .ExecuteCommand();
                return true;
            }
            catch (Exception e)
            {
                //db.Ado.RollbackTran();                
                Logger.ErrorInfo($"AGV光栅任务ID更新失败", e);
                return false;
            }
        }






    }
}
