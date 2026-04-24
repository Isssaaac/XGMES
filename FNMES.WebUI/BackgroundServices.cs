using CCS.WebUI;
using FNMES.Entity.DTO.ApiParam;
using FNMES.Entity.Param;
using FNMES.Utility.Core;
using FNMES.Utility.Network;
using FNMES.Utility.PLC;
using FNMES.WebUI.API;
using FNMES.WebUI.Logic;
using FNMES.WebUI.Logic.Base;
using FNMES.WebUI.Logic.Param;
using FNMES.WebUI.Logic.Sys;
using Microsoft.Extensions.Hosting;
using SqlSugar;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FNMES.WebUI.Logic.Record;
using FNMES.WebUI.API.agv;

namespace FNMES.WebUI
{
    //后台服务
    public class BackgroundServices : IHostedService, IDisposable
    {
        private Timer _timer;
        private SysLineLogic sysLineLogic;

        private ParamPLCLogic paramPLCLogic;
        private ParamPLCRegisterLogic paramPLCRegisterLogic;
        private AgvTaskLogic agvTaskLogic;


        /// <summary>
        /// 启动任务
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            
            //日志配置
            Utility.Logs.LogHelper.Init(File.ReadAllText(Utility.Extension.MyEnvironment.RootPath("Configs/log4net.config")));
            Logger.RunningInfo("运行日期框架初始化");
            Logger.ErrorInfo("错误日志框架初始化");
            Logger.OperateInfo("操作日志框架初始化");

            sysLineLogic = new SysLineLogic();
            BaseLogic baseLogic = new BaseLogic();
            //初始化表
            baseLogic.InitAllTable();

            var paramPLCLogic = new ParamPLCLogic();
            var paramPLCRegisterLogic = new ParamPLCRegisterLogic();
            var paramRecipeLogic = new ParamRecipeLogic();

            var stationtask = new RecordStationTaskLogic();
            agvTaskLogic = new AgvTaskLogic();

            var plcs = paramPLCLogic.Get();
            plcs.Select(it => it.Name).ToList();

            foreach (var plcPara in plcs)
            {
                if (!plcPara.Name.IsNullOrEmpty() && int.TryParse(plcPara.Port, out int port))
                {
                    Logger.RunningInfo($"添加名称:{plcPara.Name},IP:{plcPara.IP},端口:{plcPara.Port}");
                    var Parameter = new OmronFinsTCPPara(plcPara.Name, plcPara.IP, port, 2000);
                    var plcRegisterList = paramPLCRegisterLogic.GetList(plcPara.Name);
                    foreach (var register in plcRegisterList)
                    {
                        if (int.TryParse(register.Length, out int value))
                        {
                            Parameter.AddMemory(register.Name, register.Register, RegisterType.Int16, value, string.Empty);
                        }
                    }
                    var plc = new OmronFinsTCPPLC();
                    plc.Para = Parameter;
                    PLCManager.AddPLC(plc);
                }
            }
            //此处会等待所有都完成
            PLCManager.OpenningAllDone();
            Logger.RunningInfo($"PLC初始化完成");
            PLCManager.startTask();
            //Logger.RunningInfo($"PLC开启任务");

            //这里添加了配方，配方目前有:G01/G02/S06
            var types = paramRecipeLogic.GetTableList<ParamRecipe>();
            foreach (var type in types)
            {
                PLCManager.AddTypes(type.Name, type.PlcCode);
            }
            stationtask.startAgvTaskDispatcher();
            if (AppSetting.WorkId == 1)
            {
                //_timer = new Timer(DoHeartbeat, null, TimeSpan.Zero, TimeSpan.FromSeconds(10));
            }

            rasterQueueExample example = new rasterQueueExample();
            example.stringToQueue(); // 先初始化队列
            example.StartInfiniteLoop(); // 启动异步循环
            ////声明光栅后台
            //rasterQueueExample example = new rasterQueueExample();

            ////初始化光栅缓存区
            //example.stringToQueue();

            ////创建光栅信号的缓存区线程
            //Thread loopThread = new Thread(example.InfiniteLoop);

            ////运行光栅信号的缓存区线程
            //loopThread.Start();
            ////return Task.CompletedTask;
        }

        //private void DoHeartbeat(object state)
        //{
            
        //    System.Collections.Generic.List<Entity.Sys.SysLine> sysLines = sysLineLogic.GetList();
            
        //    foreach (var item in sysLines)
        //    {
        //        if (item.IsEnabled)
        //        {
        //            FactoryStatus status = GetStatus(item.ConfigId);
        //            HeartbeatParam param = new()
        //            {
        //                productionLine = item.EnCode,
        //                ipAddress = "10.11.13.4",
        //                sourceSys = "GD-111"
        //            };
        //            string ret = APIMethod.Call(Url.GetServieNameUrl, param,true);
        //            RetMessage<object> retMessage = ret.IsNullOrEmpty() ? null : ret.ToObject<RetMessage<object>>();
        //            //没有响应，根据状态当前状态处理，
        //            if (retMessage == null || retMessage.messageType != "S")
        //            {
        //                if (status.Status == 1 && status.Retry < 3)
        //                {
        //                    status.Retry++;
        //                    factoryLogic.Update(status);
        //                }
        //                else if (status.Status == 1 && status.Retry == 3)
        //                {
        //                    factoryLogic.Insert(new FactoryStatus()
        //                    {
        //                        Id = SnowFlakeSingle.instance.NextId(),
        //                        Status = 0,
        //                        ConfigId = item.ConfigId,
        //                        CreateTime = DateTime.Now,
        //                        Retry = 0
        //                    });
        //                }
        //                else if (status.Status == 0)
        //                {
        //                    //之前没连上，什么都不用做
        //                }
        //            }
        //            else if (retMessage.messageType == "S")
        //            {
        //                if (status.Status == 0 && status.Retry < 3)
        //                {
        //                    status.Retry++;
        //                    factoryLogic.Update(status);
        //                }
        //                else if (status.Status == 0 && status.Retry == 3)
        //                {
        //                    factoryLogic.Insert(new FactoryStatus()
        //                    {
        //                        Id = SnowFlakeSingle.instance.NextId(),
        //                        Status = 1,
        //                        ConfigId = item.ConfigId,
        //                        CreateTime = DateTime.Now,
        //                        Retry = 0
        //                    });
        //                    //todo此处需要异步处理离线接口程序。
        //                }
        //                else if (status.Status == 1)
        //                {
        //                    //之前已连上，什么都不用做
        //                }
        //            } 
        //        }
        //    }
        //}

        /// <summary>
        /// 停止任务
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task StopAsync(CancellationToken cancellationToken)
        {
            //停止时处理，如果有线程，需要中断
            _timer?.Change(Timeout.Infinite, Timeout.Infinite);
            return Task.CompletedTask;
        }

        public void Dispose()
        
        {
            _timer?.Dispose();
        }

    }
}
