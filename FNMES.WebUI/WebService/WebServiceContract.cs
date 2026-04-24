using CCS.WebUI;
using FNMES.Entity.DTO;
using FNMES.Entity.DTO.ApiData;
using FNMES.Entity.DTO.ApiParam;
using FNMES.Entity.DTO.AppData;
using FNMES.Entity.Param;
using FNMES.Entity.Record;
using FNMES.Entity.Sys;
using FNMES.Utility.Core;
using FNMES.Utility.Logs;
using FNMES.Utility.Network;
using FNMES.Utility.PLC;
using FNMES.Utility.Security;
using FNMES.WebUI.API;
using FNMES.WebUI.Logic;
using FNMES.WebUI.Logic.Base;
using FNMES.WebUI.Logic.Param;
using FNMES.WebUI.Logic.Record;
using FNMES.WebUI.Logic.Sys;
using JinianNet.JNTemplate;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using OfficeOpenXml.Style;
using Org.BouncyCastle.Asn1.X509.Qualified;
using Org.BouncyCastle.Ocsp;
using ServiceStack;
using ServiceStack.Script;
using SoapCore.Meta;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using Ubiety.Dns.Core;
using UEditorNetCore.Handlers;
using static ServiceStack.LicenseUtils;


namespace FNMES.Service.WebService
{
    [ServiceContract]
    public class WebServiceContract
    {
        private readonly SysLineLogic lineLogic;
        private readonly SysPermissionLogic permissionLogic;

        private readonly CheckLoadedMaterialLogic checkLoadedMaterialLogic;
        private readonly GetWipCodesLogic getWipCodesLogic;
        private readonly GetWipRealInfoLogic getWipRealInfoLogic;
        private readonly GetWorkOrderListLogic getWorkOrderListLogic;
        private readonly SendEqptErrorInfoLogic sendEqptErrorInfoLogic;
        private readonly SendEqptStateInfoLogic sendEqptStateInfoLogic;
        private readonly SendMaterialDataLogic sendMaterialDataLogic;
        private readonly SendResultDataLogic sendResultDataLogic;
        private readonly SendWipInLogic sendWipInLogic;
        private readonly SendWipOutLogic sendWipOutLogic;
        private readonly TranscodeCellInfoLogic transcodeCellInfoLogic;
        private readonly SendMaterialBatchInfoLogic sendMaterialBatchInfoLogic;

        private readonly ParamKeyLogic paramKeyLogic;
        private readonly AgvTaskLogic agvTaskLogic;
        private readonly AgvStaticLibTaskLogic agvStaticLibTaskLogic;

        private readonly ApiSettingLogic apiSettingLogic;
        private readonly RecordStationTaskLogic recordStationTaskLogic;
        private readonly TestDataLogic testDataLogic;


        private const int TIMEOUT = 30000;
        public WebServiceContract()
        {
            lineLogic = new SysLineLogic();
            permissionLogic = new SysPermissionLogic();

            checkLoadedMaterialLogic = new CheckLoadedMaterialLogic();
            getWipCodesLogic = new GetWipCodesLogic();
            getWipRealInfoLogic = new GetWipRealInfoLogic();
            getWorkOrderListLogic = new GetWorkOrderListLogic();
            sendEqptErrorInfoLogic = new SendEqptErrorInfoLogic();
            sendEqptStateInfoLogic = new SendEqptStateInfoLogic();
            sendMaterialDataLogic = new SendMaterialDataLogic();
            sendResultDataLogic = new SendResultDataLogic();
            sendWipInLogic = new SendWipInLogic();
            sendWipOutLogic = new SendWipOutLogic();
            transcodeCellInfoLogic = new TranscodeCellInfoLogic();
            agvTaskLogic = new AgvTaskLogic();
            apiSettingLogic = new ApiSettingLogic();
            recordStationTaskLogic = new RecordStationTaskLogic();
            testDataLogic = new TestDataLogic();
            paramKeyLogic = new ParamKeyLogic();
            agvStaticLibTaskLogic = new AgvStaticLibTaskLogic();
        }

        /**************************************原始方法********************************************/
        [OperationContract]
        public RetMessage<nullObject> GetServiceName()
        {
            string ret = APIMethod.Call(Url.GetServieNameUrl, null, true);
            var retMessage = ret.ToObject<RetMessage<nullObject>>();
            return retMessage;
        }

        //上料验证
        [OperationContract]
        public async Task<RetMessage<List<OutCheckLoadedMaterialDTO>>> CheckLoadedMaterial(CheckLoadedMaterialParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        List<OutCheckLoadedMaterialDTO> data = new List<OutCheckLoadedMaterialDTO>();
            //        var retMessage = new RetMessage<List<OutCheckLoadedMaterialDTO>>(data, RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {

                    string ret = await APIMethod.CallAsync(Url.CheckLoadMaterialUrl, param,false, TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<List<OutCheckLoadedMaterialDTO>> retMessage = new() //这句会报错
                    {
                        messageType = retData.Code == "0" ? RetCode.Success : RetCode.Ng,
                        message = retData.Message,
                        data = JsonConvert.DeserializeObject<List<OutCheckLoadedMaterialDTO>>(retData.Data)
                    };

                    if (FNMES.Utility.Core.StringHelper.IsNullOrEmpty(retMessage.data))
                    {
                        retMessage.data = new List<OutCheckLoadedMaterialDTO>();
                        return retMessage;
                    }

                    //List<RecordLoadedMaterial> models = new List<RecordLoadedMaterial>();
                    //if (retMessage.messageType == RetCode.Success && retMessage.data.)
                    //{
                    //    foreach (var e in retMessage.data)
                    //    {
                    //        RecordLoadedMaterial model = new RecordLoadedMaterial();
                    //        model.CopyMatchingProperties(param);
                    //        model.CopyMatchingProperties(retMessage.data);
                    //        models.Add(model);
                    //    }
                    //    checkLoadedMaterialLogic.InsertSplitTableList(models);
                    //}
                    //MesLogManager.LogInfo("CheckLoadedMaterial", $"request: {param.ToJson()},ret: {ret}");
                    //Logger.RunningInfo($"CheckLoadedMaterial:{retMessage.ToJson()}");
        
                    return retMessage;
                }
                else
                {
                    List<OutCheckLoadedMaterialDTO> data = new List<OutCheckLoadedMaterialDTO>();
                    var retMessage = new RetMessage<List<OutCheckLoadedMaterialDTO>>(data, RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                List<OutCheckLoadedMaterialDTO> data = new List<OutCheckLoadedMaterialDTO>();
                var retMessage = new RetMessage<List<OutCheckLoadedMaterialDTO>>(data, RetCode.Error, "上料校验异常");
                Logger.ErrorInfo("上料校验异常", ex);
                return retMessage;
            }
        }

        //上传在制品用料数据
        [OperationContract]
        public async Task<RetMessage<string>> SendMaterialData(SendMaterialDataParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {                    
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.SendMaterialDataUrl, param,false, TIMEOUT);
                    //var retMessage = ret.ToObject<RetMessage<string>>();
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);

                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    List<RecordMaterialData> models = new List<RecordMaterialData>();
                    foreach (var e in param.MaterialDatas)
                    {
                        RecordMaterialData model = new RecordMaterialData();
                        model.CopyMatchingProperties(e);
                        models.Add(model);
                    }
                    //sendMaterialDataLogic.InsertSplitTableList(models);
                    //MesLogManager.LogInfo("SendMaterialData", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"SendMaterialData:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "上传在制品用料数据");
                Logger.ErrorInfo("上传在制品用料数据", ex);
                return retMessage;
            }
        }

        //获取在制品编号
        [OperationContract]
        public async Task< RetMessage<List<string>>> GetWipCodes(GetWipCodesParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<List<string>>(new List<string>(), RetCode.Error, "网络异常");
                    
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.GetWipCodesUrl, param,false, TIMEOUT);

                    var retData = ret.ToObject<MesRet>();

                    List<string> orderList = retData.Data.ToObject<List<string>>();
                    RetMessage<List<string>> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<List<string>>(orderList, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<List<string>>(null, RetCode.Ng, retData.Message);


                    //var retMessage = ret.ToObject<RetMessage<List<string>>>();

                    if (StringHelper.IsNullOrEmpty(retMessage.data))
                    {
                        retMessage.data = new List<string>();
                        return retMessage;
                    }

                    List<RecordWipCodes> models = new List<RecordWipCodes>();
                    foreach (var e in retMessage.data)
                    {
                        RecordWipCodes model = new RecordWipCodes();
                        model.WipNo = e;
                        models.Add(model);
                    }

                    getWipCodesLogic.InsertSplitTableList(models);
                    //MesLogManager.LogInfo("GetWipCodes", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"GetWipCodes:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    List<string> data = new List<string>();
                    var retMessage = new RetMessage<List<string>>(data, RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<List<string>>(new List<string>(), RetCode.Error, "获取在制品编号");
                Logger.ErrorInfo("获取在制品编号", ex);
                return retMessage;
            }
        }

        //发送在制品进站
        [OperationContract]
        public async Task<RetMessage<OutSendWipInDTO>> SendWipIn(SendWipInParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        OutSendWipInDTO data = new OutSendWipInDTO();
            //        var retMessage = new RetMessage<OutSendWipInDTO>(data, RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.SendWipInUrl, param, false, TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<OutSendWipInDTO> retMessage = new RetMessage<OutSendWipInDTO>()
                    {
                        messageType = retData.Code == "0" ? RetCode.Success : RetCode.Ng,
                        message = retData.Message,
                        data = JsonConvert.DeserializeObject<OutSendWipInDTO>(retData.Data)
                    };

                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = new OutSendWipInDTO();
                        return retMessage;
                    }

                    RecordWipIn model = new RecordWipIn();
                    model.CopyMatchingProperties(retMessage.data);
                    List<RecordWipIn> models = new List<RecordWipIn>() { model };
                    //sendWipInLogic.InsertSplitTableList(models);
                    //MesLogManager.LogInfo("SendWipIn", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"SendWipIn:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    OutSendWipInDTO data = new OutSendWipInDTO();
                    var retMessage = new RetMessage<OutSendWipInDTO>(data, RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                OutSendWipInDTO data = new OutSendWipInDTO();
                var retMessage = new RetMessage<OutSendWipInDTO>(data, RetCode.Error, "发送在制品进站异常");
                Logger.ErrorInfo("发送在制品进站异常", ex);
                return retMessage;
            }
        }

        //上传测试数据
        [OperationContract]
        public async Task<RetMessage<string>> SendProcessData(SendProcessDataParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    SendProcessDataParamEX paramEX =new SendProcessDataParamEX();
                    List<List<string>> tableEx = new List<List<string>>();
                    paramEX.StationCode=param.StationCode;
                    paramEX.ProcessCode=param.ProcessCode;
                    paramEX.LineCode=param.LineCode;
                    paramEX.WipNo=param.WipNo;
                    paramEX.OrderNo=param.OrderNo;
                    paramEX.ConType=param.ConType;
                    paramEX.ParamNames=param.ParamNames;
                    foreach (var e in param.ParamDatas)
                    {
                        List<string> list = e.Split(',').ToList();
                        tableEx.Add(list);
                    }
                    paramEX.ParamDatas = tableEx;
                    string ret = await APIMethod.CallAsync(Url.SendProcessData, paramEX,false, TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    RecordProcessData model = new RecordProcessData();
                    model.CopyMatchingProperties(paramEX);
                    model.ParamNames = JsonConvert.SerializeObject(paramEX.ParamNames);
                    model.ParamDatas = JsonConvert.SerializeObject(paramEX.ParamDatas);
                    BaseLogic logic = new BaseLogic();
                    //logic.InsertSplitTableRow<RecordProcessData>(model);
                    //MesLogManager.LogInfo("SendProcessData", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"SendProcessData:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "上传测试数据异常");
                Logger.ErrorInfo("上传测试数据异常", ex);
                return retMessage;
            }
        }

        //获取电芯数据
        [OperationContract]
        public async Task< RetMessage<string>> GetCellInfo(GetCellInfoParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.GetCellInfo, param, false, TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    //RecordWipOut model = new RecordWipOut();
                    //model.CopyMatchingProperties(retMessage.data);
                    //sendWipOutLogic.InsertSplitTableRow(model);
                    //MesLogManager.LogInfo("GetCellInfo", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"GetCellInfo:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "获取电芯数据");
                Logger.ErrorInfo("获取电芯数据", ex);
                return retMessage;
            }
        }

        //获取所有电芯数据
        [OperationContract]
        public async Task<RetMessage<string>> GetCellAllInfo(GetCellAllInfoParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.GetCellAllInfo, param,false,30000);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    //RecordWipOut model = new RecordWipOut();
                    //model.CopyMatchingProperties(retMessage.data);
                    //MesLogManager.LogInfo("GetCellAllInfo", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"GetCellAllInfo:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "获取所有电芯数据");
                Logger.ErrorInfo("获取电芯数据", ex);
                return retMessage;
            }
        }



        //获取在制品下一工序
        [OperationContract]
        public async Task< RetMessage<string>> GetWipInfoWithNextProcess(GetWipInfoWithNextProcessParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.GetWipInfoWithNextProcess, param,false,30000);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    RecordWipOut model = new RecordWipOut();
                    //model.CopyMatchingProperties(retMessage.data);
                    //sendWipOutLogic.InsertSplitTableRow(model);
                    //MesLogManager.LogInfo("GetWipInfoWithNextProcess", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"GetWipInfoWithNextProcess:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "获取在制品下一工序");
                Logger.ErrorInfo("获取在制品下一工序", ex);
                return retMessage;
            }
        }


        
        //发送在制品出站
        [OperationContract]
        public async Task<RetMessage<string>> SendWipOut(SendWipOutParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Success, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.SendWipOutUrl, param, false, TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    RecordWipOut model = new RecordWipOut();
                    model.CopyMatchingProperties(retMessage.data);
                    //sendWipOutLogic.InsertSplitTableRow(model);
                    //MesLogManager.LogInfo("SendWipOut", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"SendWipOut:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "发送在制品出站");
                Logger.ErrorInfo("发送在制品出站", ex);
                return retMessage;
            }
        }

        //上传在制品结果数据
        [OperationContract]
        public async Task<RetMessage<string>> SendResultData(SendResultDataParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.SendResultDataUrl, param,false, TIMEOUT);
                    //var retMessage = ret.ToObject<RetMessage<string>>();
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }
                    RecordResultData model = new RecordResultData();
                    model.CopyMatchingProperties(param);
                    List<RecordResultData> models = new List<RecordResultData>() { model };
                    //sendResultDataLogic.InsertSplitTableList(models);
                    stopwatch.Stop();
                    Logger.RunningInfo($"request: {param.ToJson()},ret: {ret},耗时:{stopwatch.ElapsedMilliseconds}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "上传在制品结果数据异常");
                Logger.ErrorInfo("上传在制品结果数据异常", ex);
                return retMessage;
            }
        }

        //发送报警信息
        [OperationContract]
        public async Task<RetMessage<string>> SendEqptErrorInfo(SendEqptErrorInfoParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.SendEqptErrorInfoUrl, param,false, TIMEOUT);

                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;

                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    List<RecordEqptErrorInfo> models = new List<RecordEqptErrorInfo>();
                    foreach (var e in param.DataList)
                    {
                        RecordEqptErrorInfo model = new RecordEqptErrorInfo();
                        model.CopyMatchingProperties(e);
                        models.Add(model);
                    }
                    //sendEqptErrorInfoLogic.InsertSplitTableList(models);
                    //MesLogManager.LogInfo("SendEqptErrorInfo", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"SendEqptErrorInfo:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "发送报警信息异常");
                Logger.ErrorInfo("发送报警信息异常", ex);
                return retMessage;
            }
        }

        //发送设备状态变更信息
        [OperationContract]
        public async Task<RetMessage<string>> SendEqptStateInfo(SendEqptStateInfoParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.SendEqptStateInfoUrl, param, false, TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;

                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    List<RecordEqptStateInfo> models = new List<RecordEqptStateInfo>();
                    foreach (var e in param.DataList)
                    {
                        RecordEqptStateInfo model = new RecordEqptStateInfo();
                        model.CopyMatchingProperties(e);
                        models.Add(model);
                    }
                    //sendEqptStateInfoLogic.InsertSplitTableList(models);
                    //MesLogManager.LogInfo("SendEqptStateInfo", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"SendEqptStateInfo:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "发送设备状态变更信息异常");
                Logger.ErrorInfo("发送设备状态变更信息异常", ex);
                return retMessage;
            }
        }

        //获取在制品实时信息
        [OperationContract]
        public async Task< RetMessage<OutGetWipRealInfoDTO>> GetWipRealInfo(GetWipRealInfoParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        OutGetWipRealInfoDTO data = new OutGetWipRealInfoDTO();
            //        var retMessage = new RetMessage<OutGetWipRealInfoDTO>(data, RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.GetWipRealInfoUrl, param,false, TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<OutGetWipRealInfoDTO> retMessage = new RetMessage<OutGetWipRealInfoDTO>()
                    {
                        messageType = retData.Code == "0" ? RetCode.Success : RetCode.Ng,
                        message = retData.Message,
                        data = JsonConvert.DeserializeObject<OutGetWipRealInfoDTO>(retData.Data)
                    };
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = new OutGetWipRealInfoDTO();
                        return retMessage;
                    }

                    RecordWipRealInfo model = new RecordWipRealInfo();
                    List<RecordWipRealInfo> models = new List<RecordWipRealInfo>() { model };

                    //getWipRealInfoLogic.InsertSplitTableList(models);
                    //MesLogManager.LogInfo("GetWipRealInfo", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"GetWipRealInfo:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    OutGetWipRealInfoDTO data = new OutGetWipRealInfoDTO();
                    var retMessage = new RetMessage<OutGetWipRealInfoDTO>(data, RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                OutGetWipRealInfoDTO data = new OutGetWipRealInfoDTO();
                var retMessage = new RetMessage<OutGetWipRealInfoDTO>(data, RetCode.Error, "获取在制品实时信息异常");
                Logger.ErrorInfo("获取在制品实时信息异常", ex);
                return retMessage;
            }
        }

        //电芯转码
        [OperationContract]
        public async Task<RetMessage<OutTranscodeCellCode>> TranscodeCellInfo(TranscodeCellInfoParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        OutTranscodeCellCode data = new OutTranscodeCellCode();
            //        var retMessage = new RetMessage<OutTranscodeCellCode>(data, RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.TranscodeCellInfo, param,false);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<OutTranscodeCellCode> retMessage = new RetMessage<OutTranscodeCellCode>()
                    {
                        messageType = retData.Code == "0" ? RetCode.Success : RetCode.Ng,
                        message = retData.Message,
                        data = JsonConvert.DeserializeObject<OutTranscodeCellCode>(retData.Data)
                    };

                    
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = new OutTranscodeCellCode();
                        return retMessage;
                    }
                    List<RecordTranscodeCellCode> models = new List<RecordTranscodeCellCode>();
                    foreach (var e in retMessage.data.TranscodeCellCodes)
                    {
                        RecordTranscodeCellCode model = new RecordTranscodeCellCode()
                        {
                            CellCode = e.CellCode,
                            Transcode = e.Transcode,
                        };
                        models.Add(model);
                    }
                    //transcodeCellInfoLogic.InsertSplitTableList(models);
                    //MesLogManager.LogInfo("TranscodeCellInfo", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"TranscodeCellInfo:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    OutTranscodeCellCode data = new OutTranscodeCellCode();
                    TranscodeCellCode transcodeCellCode = new TranscodeCellCode();
                    transcodeCellCode.Transcode = "TEST01234567890123456789";
                    data.TranscodeCellCodes.Add(transcodeCellCode);
                    var retMessage = new RetMessage<OutTranscodeCellCode>(data, RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                OutTranscodeCellCode data = new OutTranscodeCellCode();
                var retMessage = new RetMessage<OutTranscodeCellCode>(data, RetCode.Error, "电芯转码异常");
                Logger.ErrorInfo("电芯转码异常", ex);
                return retMessage;
            }
        }

        //获取工单列表
        //如果多次获取，需要筛选掉同样的，不要再插入
        [OperationContract]
        public async Task<RetMessage<List<OrderDTO>>> GetWorkOrderList(GetWorkOrderListParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        List<OrderDTO> data = new List<OrderDTO>();
            //        var retMessage = new RetMessage<List<OrderDTO>>(data, RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    param.States = new List<int> { 3 };
                    string ret = await APIMethod.CallAsync(Url.GetWorkOrderListUrl, param ,false);

                    var retData = ret.ToObject<MesRet>();

                    List<OrderDTO> orderList = retData.Data.ToObject<List<OrderDTO>>();

                    RetMessage<List<OrderDTO>> retMessage;
                    //List<OrderDTO>
                    //var retMessage = ret.ToObject<RetMessage<List<OrderDTO>>>();
                    if (retData.Code == "0")
                        retMessage = new RetMessage<List<OrderDTO>>(orderList, RetCode.Success,retData.Message);
                    else
                        retMessage = new RetMessage<List<OrderDTO>>(null, RetCode.Ng, retData.Message);
                    if (retMessage.messageType == RetCode.Success)
                    {
                        List<ParamOrder> models = new List<ParamOrder>();
                        foreach (var e in retMessage.data)
                        {
                            ParamOrder model = new ParamOrder()
                            {
                                StationCode = param.StationCode,
                                LineCode = param.LineCode,  
                                ProcessCode = param.ProcessCode,
                                OrderNo = e.OrderNo,
                                PlanNo = e.PlanNo,
                                OrderSort = e.OrderSort.ToString(),
                                OrderState = e.OrderState.ToString(),
                                OrderType = e.OrderType.ToString(),
                                PlanQty = e.PlanQty.ToString(),
                                FinishQty = e.FinishQty.ToString(),
                                OnLineQty = e.OnLineQty.ToString(),
                                ProductCode = e.ProductCode,
                                ProductName = e.ProductName,
                                ProductSpec = e.ProductSpec,
                                PlanTime =  e.PlanTime,
                                Remark = e.Remark,
                            };
                            models.Add(model);
                        }
                        getWorkOrderListLogic.insertOrders(models);
                    }
                    //MesLogManager.LogInfo("GetWorkOrderList", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"GetWorkOrderList:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    List<OrderDTO> data = new List<OrderDTO>();
                    var retMessage = new RetMessage<List<OrderDTO>>(data, RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                List<OrderDTO> data = new List<OrderDTO>();
                var retMessage = new RetMessage<List<OrderDTO>>(data, RetCode.Error, "获取工单异常");
                Logger.ErrorInfo("获取工单异常", ex);
                return retMessage;
            }
        }

        //上传最新批次物料信息
        [OperationContract]
        public async Task<RetMessage<string>> SendMaterialBatchInfo(SendMaterialBatchInfoParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.SendMaterialBatchInfo, param,false, TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    RecordSendMaterialBatchInfo model = new RecordSendMaterialBatchInfo();
                    model.CopyMatchingProperties(retMessage.data);
                    //sendMaterialBatchInfoLogic.InsertSplitTableRow(model);
                    //MesLogManager.LogInfo("SendMaterialBatchInfo", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"SendMaterialBatchInfo:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "上传最新批次物料信息");
                Logger.ErrorInfo("上传最新批次物料信息", ex);
                return retMessage;
            }
        }


        //获取在线返修工序
        [OperationContract]
        public async Task<RetMessage<string>> GetReworkProcess(GetReworkProcessParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.GetReworkProcess, param,false, TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    //RecordSendMaterialBatchInfo model = new RecordSendMaterialBatchInfo();
                    //model.CopyMatchingProperties(retMessage.data);
                    //sendMaterialBatchInfoLogic.InsertSplitTableRow(model);
                    //MesLogManager.LogInfo("GetReworkProcess", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"GetReworkProcess:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "获取在线返修工序");
                Logger.ErrorInfo("获取在线返修工序", ex);
                return retMessage;
            }
        }

        //GetWipNoLabelInfo
        //获取包体标签信息
        [OperationContract]
        public async Task<RetMessage<string>> GetWipNoLabelInfo(GetWipNoLabelInfoParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.GetWipNoLabelInfo, param,false , TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }
                    //RecordWipOut model = new RecordWipOut();
                    //model.CopyMatchingProperties(retMessage.data);
                    //sendWipOutLogic.InsertSplitTableRow(model);
                    //MesLogManager.LogInfo("GetWipNoLabelInfo", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"GetWipNoLabelInfo:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "获取包体标签信息");
                Logger.ErrorInfo("获取包体标签信息", ex);
                return retMessage;
            }
        }


        //获取电池包中电芯的最小容量
        [OperationContract]
        public async Task<RetMessage<string>> GetPackMinCapacity(GetPackMinCapacityParam param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        var retMessage = new RetMessage<string>("", RetCode.Error, "网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    string ret = await APIMethod.CallAsync(Url.GetPackMinCapacity, param,false, TIMEOUT);
                    var retData = ret.ToObject<MesRet>();
                    RetMessage<string> retMessage;
                    if (retData.Code == "0")
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Success, retData.Message);
                    else
                        retMessage = new RetMessage<string>(retData.Data, RetCode.Ng, retData.Message);
                    retMessage.data = retData.Data;
                    if (retMessage.data.IsNullOrEmpty())
                    {
                        retMessage.data = "";
                        return retMessage;
                    }

                    RecordWipOut model = new RecordWipOut();
                    //model.CopyMatchingProperties(retMessage.data);
                    //sendWipOutLogic.InsertSplitTableRow(model);
                    //MesLogManager.LogInfo("GetPackMinCapacity", $"request: {param.ToJson()},ret: {ret} ");
                    //Logger.RunningInfo($"GetPackMinCapacity:{retMessage.ToJson()}");
                    return retMessage;
                }
                else
                {
                    var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                var retMessage = new RetMessage<string>("", RetCode.Error, "获取在制品下一工序");
                Logger.ErrorInfo("获取在制品下一工序", ex);
                return retMessage;
            }
        }





        /************************************************************************************/
        /***************************************AGV任务由单机下发的接口*********************************************/
        //非静置库任务下发,需要taskReport反馈
        //单机在下发任务的时候需要，给工序
        [OperationContract]
        public RetMessage<AgvRet> AgvTaskDeliver(AgvTaskDeliverParamEx param)
        {
            var key = paramKeyLogic.GetLatestParamKeyOrDefault();
            var result = KEY.Validate(key, "");
            //if (result.Success == false)
            //{
            //    Random random = new Random();
            //    if (random.NextDouble() < 0.5)  // 10% 概率
            //    {
            //        AgvRet data = new AgvRet();
            //        var retMessage = new RetMessage<AgvRet>(data, RetCode.Error, "非静置库任务下发网络异常");
            //        return retMessage;
            //    }
            //}
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                var agvTaskDeliverParam = new AgvTaskDeliverParamEx();
                agvTaskDeliverParam.CopyMatchingProperties(param);
                RetMessage<AgvRet> retMessage = new RetMessage<AgvRet>(new AgvRet());

                if (param.start.IsNullOrEmpty() || (param.target.IsNullOrEmpty() && param.region.IsNullOrEmpty()))
                {
                    retMessage.data.Result = "-1";
                    retMessage.data.Msg = $"下发参数不全，当前起点<{param.start}>,终点<{param.target}>,区域<{param.region}>";
                    return retMessage;
                }
                agvTaskLogic.InsertAgvTask(agvTaskDeliverParam, mesEnable, out RetMessage<AgvRet> ret);

                return ret;
            }
            catch (Exception ex)
            {
                AgvRet data = new AgvRet();
                var retMessage = new RetMessage<AgvRet>(data, RetCode.Error, "非静置库任务下发异常");
                Logger.ErrorInfo("非静置库任务下发异常", ex);
                return retMessage;
            }
        }

        //静置库任务下发,不需要反馈
        [OperationContract]
        public async Task<RetMessage<AgvRet>> AgvStaticLibTaskDeliver(AgvStaticLibTaskDeliverParam param)
        {
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                if (mesEnable)
                {
                    RetMessage<AgvRet> retMessage = new RetMessage<AgvRet>(new AgvRet());
                    if (param.stationCode.IsNullOrEmpty() || param.callType.IsNullOrEmpty())
                    {
                        retMessage.data.Result = "-1";
                        retMessage.data.Msg = $"下发参数不全，当前工位编码<{param.stationCode}>，下发类型<{param.callType}>";
                        return retMessage;
                    }

                    retMessage = await agvStaticLibTaskLogic.InsertAgvStaticLibTask(param);
                    return retMessage;
                }
                else
                {
                    AgvRet data = new AgvRet();
                    var retMessage = new RetMessage<AgvRet>(data, RetCode.Success, "屏蔽AGV结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                AgvRet data = new AgvRet();
                var retMessage = new RetMessage<AgvRet>(data, RetCode.Error, "静置库任务下发异常");
                Logger.ErrorInfo("静置库任务下发异常", ex);
                return retMessage;
            }
        }
        /***********************************************************************************************************/


        [OperationContract]
        public string CheckLink()
        {
            TestData D = new TestData()
            {
                productCode = "t",
                result = "ok",
                data = "nono"
            };
            string j = JsonConvert.SerializeObject(D);
            return "success";
        }
        /************************************改善AGV**********************************/
        //这种做法单机可以只管本站，不管其它站，目前未启用
        [OperationContract]
        public RetMessage<AgvRet> StationAgvTaskDeliver(StationTaskParam param)
        {
            try
            {
                apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
                RetMessage<AgvRet> retMessage = new RetMessage<AgvRet>(new AgvRet());
                if (mesEnable)
                {
                    bool result = recordStationTaskLogic.InsertStationTask(param, out long Id);
                    AgvTaskDeliverParam urlParam = new AgvTaskDeliverParam();
                    if (result)
                    {
                        retMessage.messageType = RetCode.Success;
                        retMessage.data.Result = "1";
                        retMessage.data.DataEx = Id.ToString();
                    }
                    else
                    {
                        retMessage.messageType = RetCode.Error;
                        retMessage.data.Result = "2";
                        retMessage.data.DataEx = Id.ToString();
                    }
                    return retMessage;
                }
                else
                {
                    AgvRet data = new AgvRet();
                    retMessage = new RetMessage<AgvRet>(data, RetCode.Success, "屏蔽厂级mes结果");
                    return retMessage;
                }
            }
            catch (Exception ex)
            {
                AgvRet data = new AgvRet();
                var retMessage = new RetMessage<AgvRet>(data, RetCode.Error, "工位任务下发异常");
                Logger.ErrorInfo("工位任务下发异常", ex);
                return retMessage;
            }
        }
        /*****************************************测试机台***************************************/
        [OperationContract]
        public RetMessage<TestUploadRes> UploadTestData(TestData data, string stationCode)
        {
            Logger.RunningInfo($"接收到工位号<{stationCode}>条码为{data.productCode}的测试数据上传请求");
            if (stationCode.IsNullOrEmpty())
            {
                return new RetMessage<TestUploadRes>(new TestUploadRes(), RetCode.Error, "工位号不能为空");
            }
            RecordTestData model = new()
            {
                Id = SnowFlakeSingle.instance.NextId(),
                ProductCode = data.productCode,
                Data = data.data,
                Result = data.result,
                StationCode = stationCode,
                CreateTime = DateTime.Now
            };
            int v = testDataLogic.InsertSplitTableRow<RecordTestData>(model);
            if (v == -1L)
            {
                return new RetMessage<TestUploadRes>(new TestUploadRes(), RetCode.Error, "上传数据失败");
            }
            return new RetMessage<TestUploadRes>(new TestUploadRes()
            {
                primaryKey = model.Id
                //primaryKey = v
            }, RetCode.Success, "上传成功");
        }

        [OperationContract]
        public RetMessage<TestData> QueryTestData(string primaryKey)
        {
            if (primaryKey.IsNullOrEmpty())
            {
                return new RetMessage<TestData>(new TestData(), RetCode.Error, "主键不能为空");
            }
            var record = testDataLogic.GetSplitTableRowByID<RecordTestData>(primaryKey);

            if (record == null)
            {
                return new RetMessage<TestData>(new TestData(), RetCode.Error, "未查询到数据");
            }
            var data = new TestData();
            data.CopyMatchingProperties(record);
            return new RetMessage<TestData>(data, RetCode.Success, "查询成功");
        }
    }
}