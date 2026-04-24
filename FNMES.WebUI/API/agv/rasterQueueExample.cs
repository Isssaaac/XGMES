using System.Collections.Generic;
using System.Threading;
using System;
using FNMES.WebUI.Logic.Record;
using Google.Protobuf.WellKnownTypes;
using FNMES.Utility.PLC;
using FNMES.Entity.DTO.ApiData;
using MySqlX.XDevAPI.Common;
using FNMES.Utility.Logs;
using Newtonsoft.Json;
using System.Xml.Linq;
using FNMES.Entity.Record;
using System.Collections;
using System.Threading.Tasks;
using System.Diagnostics;

namespace FNMES.WebUI.API.agv
{
    public class rasterQueueExample
    {
        AgvTaskLogic agvTaskLogic = new AgvTaskLogic();
        AgvRasterResult agvRasterResult = new AgvRasterResult();
        private static readonly object raster = new object();
        int c = 0;

        // 新增：Task 运行取消令牌，用于优雅停止任务
        private CancellationTokenSource _cts;
        private Task _loopTask;

        /// <summary>
        /// 启动异步循环任务（替代原来的线程启动）
        /// </summary>
        public void StartInfiniteLoop()
        {
            // 如果任务已在运行，不再重复启动
            if (_loopTask != null && !_loopTask.IsCompleted)
                return;

            _cts = new CancellationTokenSource();
            // 启动长生命周期后台 Task
            _loopTask = Task.Run(InfiniteLoopAsync, _cts.Token);
        }

        /// <summary>
        /// 停止异步循环任务
        /// </summary>
        public void StopInfiniteLoop()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }
        }
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        /// <summary>
        /// 异步无限循环（改造后的核心方法）
        /// </summary>
        private async Task InfiniteLoopAsync()
        {
            AskCurtainFeedbackParam askCurtainFeedbackParam = new AskCurtainFeedbackParam();
            AgvRasterResult agvRasterResult2 = new AgvRasterResult();
            string item = "";

            // 使用异步等待，不阻塞线程，支持取消
            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    // 队列操作加锁
                    await _semaphore.WaitAsync();
                    //lock (raster)
                    {
                        if (GlobalQueue.Queue.Count > 0)
                        {
                            item = "";
                            //item = GlobalQueue.Queue.Dequeue();

                            bool queueResult = GlobalQueue.Queue.TryDequeue(out string? queueElem);
                            item = queueElem;

                            if (queueElem != null && ConditionMet(item) && !string.IsNullOrEmpty(item))
                            {
                                Stopwatch sqlStopWatch = new Stopwatch();
                                sqlStopWatch.Start();
                                agvRasterResult2 = IDAgvraster(item);
                                sqlStopWatch.Stop();
                                

                                if (agvRasterResult2 != null)
                                {
                                    LogHelper.Info($"光大调用光栅请求反馈,任务ID为{agvRasterResult2.任务ID},读取数据库耗时:{sqlStopWatch.ElapsedMilliseconds}ms");
                                    askCurtainFeedbackParam.gratingNo = null;
                                    askCurtainFeedbackParam.peripheralsId = agvRasterResult2.任务ID;
                                    askCurtainFeedbackParam.status = "1";
                                    askCurtainFeedbackParam.reason = null;

                                    //调用光栅反馈，只有在status等于1的时候才会调用agv的光栅反馈
                                    Stopwatch apiStopWatch = new Stopwatch();
                                    apiStopWatch.Start();
                                    //这个接口在agv程序内部会调用taskReport接口，一旦taskReport接口耗时长，会导致这个接口耗时长
                                    //可以考虑不在这里等待，用continuewith来执行后续的操作
                                    /////////////////////////////////////异步执行，不等待///////////////////////////
                                    //var rasterTask = APIMethod.CallAsync(FNMES.WebUI.API.Url.AgvAskCurtainFeedbackUrl, askCurtainFeedbackParam);
                                    //rasterTask.ContinueWith(t =>
                                    //{
                                    //    if (t.Result == "0")
                                    //    {
                                    //        MesLogManager.LogInfo("光大调用AGV光栅反馈", $"任务ID为{agvRasterResult2.任务ID}，光大通过光栅{item}请求，发送任务ID{agvRasterResult2.任务ID},AGV返回: {t.Result} ");
                                    //        bool result = QueueTostring();
                                    //        UpAgvraster(agvRasterResult2.任务ID);
                                    //    }
                                    //    else
                                    //    {
                                    //        GlobalQueue.Queue.Enqueue(item);
                                    //    }
                                    //}, TaskContinuationOptions.OnlyOnRanToCompletion);

                                    //rasterTask.ContinueWith(t =>
                                    //{
                                    //    LogHelper.Error($"AGV光栅队列循环异常", t.Exception?.InnerException);
                                    //}, TaskContinuationOptions.OnlyOnFaulted);
                                    ////////////////////////////////////////////////////////////////////////////////////

                                    string ret = APIMethod.Call(FNMES.WebUI.API.Url.AgvAskCurtainFeedbackUrl, askCurtainFeedbackParam);
                                    apiStopWatch.Stop();

                                    LogHelper.Info($"光大调用光栅请求反馈，任务ID为{agvRasterResult2.任务ID}，AGV返回报文{ret}，调用接口耗时:{apiStopWatch.ElapsedMilliseconds}ms");
                                    AgvRet model = JsonConvert.DeserializeObject<AgvRet>(ret);
                                    if (model.Result == "0")
                                    {
                                        MesLogManager.LogInfo("光大调用AGV光栅反馈", $"任务ID为{agvRasterResult2.任务ID}，光大通过光栅{item}请求，发送任务ID{agvRasterResult2.任务ID},AGV返回: {ret} ");
                                        bool result = QueueTostring();
                                        UpAgvraster(agvRasterResult2.任务ID);
                                    }
                                    else
                                    {
                                        GlobalQueue.Queue.Enqueue(item);
                                    }
                                }
                                else
                                    LogHelper.Info($"光大调用光栅请求反馈,agvRasterResult2为空,读取数据库耗时:{sqlStopWatch.ElapsedMilliseconds}ms");
                            }
                            else if (!string.IsNullOrEmpty(item))
                            {
                                GlobalQueue.Queue.Enqueue(item);
                            }
                        }
                    }

                    // 异步等待 100ms，不阻塞线程，支持取消
                    await Task.Delay(100, _cts.Token);
                }
                catch (TaskCanceledException)
                {
                    // 任务被正常取消，退出循环
                    break;
                }
                catch (Exception ex)
                {
                    LogHelper.Error($"AGV光栅队列循环异常：{ex.Message}", ex);
                    await Task.Delay(1000, _cts.Token);
                }
                finally
                {
                    _semaphore.Release();
                }
            }
        }

        // 光栅信号入队列
        public bool AddToQueue(string item)
        {
            if (!IsItemInQueue(item))
            {
                lock (raster)
                {
                    GlobalQueue.Queue.Enqueue(item);
                }
                var result = QueueTostring();
                return result;
            }
            else
            {
                return false;
            }
        }

        //光栅队列更新到数据库
        public bool QueueTostring()
        {
            string gratingNo_cache = "";
            lock (raster)
            {
                gratingNo_cache = string.Join(",", GlobalQueue.Queue);
            }
            bool result = agvTaskLogic.UpdateAgvraster_cache(gratingNo_cache);
            return result;
        }

        //初始化光栅队列
        public void stringToQueue()
        {
            string result = agvTaskLogic.SelectAgvraster_cache();
            if (result != "-1" && result != null)
            {
                lock (raster)
                {
                    foreach (string item in result.Split(','))
                    {
                        if (!IsItemInQueue(item))
                        {
                            GlobalQueue.Queue.Enqueue(item);
                        }
                    }
                }
            }
        }

        // 光栅队列插入前查重
        public bool IsItemInQueue(string item)
        {
            bool result = false;
            lock (raster)
            {
                result = GlobalQueue.Queue.Contains(item);
            }
            return result;
        }

        // 判断光栅信号是否为0
        public bool ConditionMet(string item)
        {
            short value = -1;
            var result = PLCManager.read(item, out value);
            return result && value == 0;
        }

        //上传本次光栅请求到数据库
        public bool InAgvraster(RecordAGVraster param)
        {
            int result = agvTaskLogic.Insertraster(param);
            return result != -1;
        }

        //更新光栅信号失效
        public bool UpAgvraster(string ID)
        {
            return agvTaskLogic.UpdateAgvraster(ID);
        }

        //获取AGV光栅请求最新任务ID及AGV光栅名称
        public AgvRasterResult IDAgvraster(string rasterPLCname)
        {
            agvRasterResult = agvTaskLogic.SelectAgvraster(rasterPLCname);
            return agvRasterResult;
        }
    }
}