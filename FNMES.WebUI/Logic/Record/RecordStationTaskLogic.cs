using FNMES.Entity.DTO.ApiData;
using FNMES.Entity.Param;
using FNMES.Entity.Record;
using FNMES.Service.WebService;
using FNMES.Utility.Core;
using FNMES.Utility.Logs;
using FNMES.Utility.Network;
using FNMES.WebUI.Logic.Base;
using FNMES.WebUI.Logic.Param;
using JinianNet.JNTemplate.Nodes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using MySqlX.XDevAPI.Relational;
using Org.BouncyCastle.Asn1.X509;
using SqlSugar;
using SqlSugar.Extensions;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using System.Collections;
using System.Diagnostics;


namespace FNMES.WebUI.Logic.Record
{
    public class RecordStationTaskLogic : BaseLogic
    {
        private object _lock = new object();

        private const int READ_INTERVAL = 500;
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();

        public void startAgvTaskDispatcher()
        {
            LogHelper.Info("Agv调度服务启动");
        }
           /* var task = Task.Factory.StartNew(
                async () => await AgvTaskDispatcher(_cts.Token),
                _cts.Token,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default
            ).Unwrap();
        }
        //循环读取数据库，把满足条件的匹配起来，需要工艺表配置好
        public async Task AgvTaskDispatcher(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(READ_INTERVAL);
                    var db = GetInstance();
                    //查找所有未存在taskId的行,即未下发的行
                    List<RecordStationTask> allStation = await db.Queryable<RecordStationTask>().SplitTable(it=>it.Take(3)).Where(it =>it.Status == "1").Take(100).ToListAsync();//查询taskid为空，且为出料的行,为了不堵塞，只拿100行出来处理
                    //筛选岀起点工位,用distinctBy处理多个起点对一个终点的情况，如果终点一样，只处理第一个
                    List<RecordStationTask> allStartStation = allStation.Where(it => it.PointType == "1").DistinctBy(it=>it.NextProcessCode).ToList();
                    //筛选岀终点工位，包括Region
                    List<RecordStationTask> allTargetStation = allStation.Where(it => it.PointType == "2").ToList();
                    //foreach (var startStation in allStartStation)
                    await Parallel.ForEachAsync(allStartStation, async (startStation, ct) =>
                    {
                        //单机是否知道自己下一步是区域
                        bool result = GetNextProcessCode(startStation, out ParamRoute nextProcess);
                        if (result)
                        {
                            //判断下一个工序的工位类型，如果是终点
                            if (nextProcess.StationType == "EndPoint")
                            {
                                Stopwatch stopwatch = new Stopwatch();
                                stopwatch.Start();
                                //查询在工位任务表中是否存在对应的工序
                                var target = allTargetStation.Where(it => it.ProcessCode == nextProcess.ProcessCode).First();
                                if (!target.IsNullOrEmpty())
                                {
                                    AgvTaskDeliverParamEx agvTask = new AgvTaskDeliverParamEx()
                                    {
                                        start = startStation.StationCode,
                                        target = target.StationCode, //多对多的单机无法下发
                                        processStart = startStation.ProcessCode,
                                        processTarget = target.ProcessCode,
                                        productCode = startStation.ProductCode,
                                        productType = startStation.ProductType
                                    };

                                    //在这里下发，下发成功后，更新表格
                                    Logger.RunningInfo($"工站任务的下料Id{startStation.Id}和上料Id{target.Id}点对点配对成功，条码为:{startStation.ProductCode}，开始下发任务");
                                    WebServiceContract webService = new WebServiceContract();
                                    var ret = webService.AgvTaskDeliver(agvTask);

                                    if (ret.messageType == RetCode.Success && ret.data.Code == "0")
                                    {

                                        await db.Updateable<RecordStationTask>()
                                            .Where(it => it.Id == startStation.Id || it.Id == target.Id)
                                            .SetColumns(it => new RecordStationTask { TaskId = ret.data.DataEx, Status = "2" }).SplitTable(it => it.Take(3))
                                            .ExecuteCommandAsync();
                                        stopwatch.Stop();
                                        Logger.RunningInfo($"工站任务的下料Id{startStation.Id}和上料Id{target.Id}配对成功，条码为:{startStation.ProductCode}，下发任务成功，AGV任务号:{ret.data.DataEx},耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                                    }
                                    else
                                    {
                                        Logger.ErrorInfo($"工站任务的下料Id{startStation.Id}和上料Id{target.Id}配对成功，条码为:{startStation.ProductCode}，下发任务失败，AGV返回:{ret.data.Msg}");
                                    }
                                }
                            }
                            else if (nextProcess.StationType == "Region")
                            {
                                Stopwatch stopwatch = new Stopwatch();
                                stopwatch.Start();
                                AgvTaskDeliverParamEx agvTask = new AgvTaskDeliverParamEx()
                                {
                                    start = startStation.StationCode,
                                    region = nextProcess.StationCode,
                                    processStart = startStation.ProcessCode,
                                    processTarget = nextProcess.ProcessCode,
                                    productCode = startStation.ProductCode,
                                    productType = startStation.ProductType
                                };

                                //在这里下发，下发成功后，更新表格
                                Logger.RunningInfo($"工站任务的下料Id{startStation.Id}，条码为:{startStation.ProductCode}，开始下发区域任务");
                                WebServiceContract webService = new WebServiceContract();
                                var ret = webService.AgvTaskDeliver(agvTask);

                                if (ret.messageType == RetCode.Success && ret.data.Code == "0")
                                {
                                    await db.Updateable<RecordStationTask>()
                                        .Where(it => it.Id == startStation.Id)
                                        .SetColumns(it => new RecordStationTask { TaskId = ret.data.DataEx, Status = "2" }).SplitTable(it => it.Take(3))
                                        .ExecuteCommandAsync();
                                    Logger.RunningInfo($"工站任务的下料Id{startStation.Id}，条码为:{startStation.ProductCode}，下发任务成功，AGV任务号:{ret.data.DataEx},耗时:{stopwatch.ElapsedMilliseconds}毫秒");
                                }
                                else
                                {
                                    Logger.ErrorInfo($"工站任务的上料Id{startStation.Id}，条码为:{startStation.ProductCode}，下发任务失败，AGV返回:{ret.data.Msg}");
                                }
                            }
                        }
                    });
                }
                catch (Exception e)
                { 
                    LogHelper.Info("Agv调度任务发生异常",e);
                }
            }
        }*/

        //通过当前工序获取下一个工序
        public bool GetNextProcessCode(RecordStationTask currentProcess,out ParamRoute NextProcessCode)
        {
            var db = GetInstance();
            NextProcessCode = null;
            if (!currentProcess.NextProcessCode.IsNullOrEmpty())
            {
                NextProcessCode = db.Queryable<ParamRoute>().Where(it => it.ProcessCode == currentProcess.NextProcessCode).First();
                return !NextProcessCode.IsNullOrEmpty();
            }
            else if (!currentProcess.ProcessCode.IsNullOrEmpty())
            {
                var routes = db.Queryable<ParamRoute>().Where(it => it.ProcessCode == currentProcess.StationCode && it.Status == "1").OrderBy(s => s.Step).ToList();
                // 找Bob对应的Student  
                var target = routes.FirstOrDefault(s => s.ProcessCode == currentProcess.ProcessCode);
                if (target != null)
                {
                    int index = routes.IndexOf(target);
                    if (index < routes.Count - 1)
                    {
                        NextProcessCode = routes[index + 1];
                    }
                    else
                    {
                        Logger.RunningInfo($"{currentProcess}已经是最后一道工序");
                        return false;

                    }
                }
                else
                {
                    Logger.RunningInfo($"未找到{currentProcess}的下一个工序");
                    return false;
                }
                return !NextProcessCode.IsNullOrEmpty();
            }
            else
            {
                NextProcessCode = null;
                return false;
            }
        }

        public bool InsertStationTask(StationTaskParam model,out long Id)
        {
            ISqlSugarClient db = null;
            try
            {
                RecordStationTask recordStationTask = new RecordStationTask();
                recordStationTask.CopyMatchingProperties(model);
                recordStationTask.Status = "1";
                //插入缓存任务表
                InsertSplitTableRow<RecordStationTask>(recordStationTask ,out Id);
                return true;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("工位任务下发失败", e);
                Id = -1;
                return false;
            }
        }

        /// <summary>
        /// 获得列表分页
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="keyWord"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public List<RecordStationTask> GetSList(int pageIndex, int pageSize, ref int totalCount, string index, string keyWord, string flag)
        {
            try
            {
                DateTime today = DateTime.Today;
                DateTime startTime = today;
                DateTime endTime = today.AddDays(1);
                var db = GetInstance();
                ISugarQueryable<RecordStationTask> queryable = db.Queryable<RecordStationTask>();
                if (!keyWord.IsNullOrEmpty())
                {
                    queryable = queryable.Where(it => it.TaskId.Contains(keyWord) || it.Id.ToString().Contains(keyWord));
                }
                if (flag == "true")
                {
                    //2是已下发
                    queryable = queryable.Where(it => it.Status != "2");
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
                return new List<RecordStationTask>();
            }
        }

    }
}
