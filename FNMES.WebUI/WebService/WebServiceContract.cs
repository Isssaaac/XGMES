using CCS.WebUI;
using FNMES.Entity.DTO;
using FNMES.Entity.DTO.ApiData;
using FNMES.Entity.DTO.ApiParam;
using FNMES.Entity.DTO.AppData;
using FNMES.Entity.Param;
using FNMES.Entity.Record;
using FNMES.Entity.Sys;
using FNMES.Utility.Core;
using FNMES.Utility.Network;
using FNMES.Utility.PLC;
using FNMES.Utility.Security;
using FNMES.WebUI.API;
using FNMES.WebUI.Logic;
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
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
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

        private readonly AgvTaskLogic agvTaskLogic;
        private readonly AgvStaticLibTaskLogic agvStaticLibTaskLogic;

        private readonly ApiSettingLogic apiSettingLogic;
        private readonly RecordStationTaskLogic recordStationTaskLogic;
        private readonly TestDataLogic testDataLogic;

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
        public RetMessage<List<OutCheckLoadedMaterialDTO>> CheckLoadedMaterial(CheckLoadedMaterialParam param)
        {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                string ret = APIMethod.Call(Url.CheckLoadMaterialUrl, param);
                var retMessage = ret.ToObject<RetMessage<List<OutCheckLoadedMaterialDTO>>>();

                if (FNMES.Utility.Core.StringHelper.IsNullOrEmpty(retMessage.data))
                {
                    retMessage.data = new List<OutCheckLoadedMaterialDTO>();
                    return retMessage;
                }

                List<RecordLoadedMaterial> models = new List<RecordLoadedMaterial>();
                if (retMessage.messageType == RetCode.Success)
                {
                    foreach (var e in retMessage.data)
                    {
                        RecordLoadedMaterial model = new RecordLoadedMaterial();
                        model.CopyMatchingProperties(param);
                        model.CopyMatchingProperties(retMessage.data);
                        models.Add(model);
                    }
                    checkLoadedMaterialLogic.InsertSplitTableList(models);
                }
                return retMessage;
            }
            else
            {
                List < OutCheckLoadedMaterialDTO > data = new List<OutCheckLoadedMaterialDTO >();
                var retMessage = new RetMessage<List<OutCheckLoadedMaterialDTO>>(data, RetCode.Success, "屏蔽厂级mes结果");
                return retMessage;
            }
        }

        //上传在制品用料数据
        [OperationContract]
        public RetMessage<string> SendMaterialData(SendMaterialDataParam param)
        {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                string ret = APIMethod.Call(Url.SendMaterialDataUrl, param);
                //var retMessage = ret.ToObject<RetMessage<string>>();
                var retData = ret.ToObject<MesRet>();
                RetMessage<string> retMessage;
                if (retData.Code == "0")
                    retMessage = new RetMessage<string>(retData.Message, RetCode.Success);
                else
                    retMessage = new RetMessage<string>(retData.Message, RetCode.Ng);
                retMessage.data = retData.Data;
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
                sendMaterialDataLogic.InsertSplitTableList(models);
                return retMessage;
            }
            else
            {
                var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                return retMessage;
            }
        }

        //获取在制品编号
        [OperationContract]
        public RetMessage<List<string>> GetWipCodes(GetWipCodesParam param)
            {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                string ret = APIMethod.Call(Url.GetWipCodesUrl, param);
                var retMessage = ret.ToObject<RetMessage<List<string>>>();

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
                return retMessage;
            }
            else
            {
                List<string> data = new List<string>();
                var retMessage = new RetMessage<List<string>>(data, RetCode.Success, "屏蔽厂级mes结果");
                return retMessage;
            }
        }

        //发送在制品进站
        [OperationContract]
        public RetMessage<OutSendWipInDTO> SendWipIn(SendWipInParam param)
        {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                string ret = APIMethod.Call(Url.SendWipInUrl, param);
                var retMessage = ret.ToObject<RetMessage<OutSendWipInDTO>>();
                if (retMessage.data.IsNullOrEmpty())
                {
                    retMessage.data = new OutSendWipInDTO();
                    return retMessage;
                }

                RecordWipIn model = new RecordWipIn();
                model.CopyMatchingProperties(retMessage.data);
                List<RecordWipIn> models = new List<RecordWipIn>() { model };

                sendWipInLogic.InsertSplitTableList(models);

                return retMessage;
            }
            else
            {
                OutSendWipInDTO data = new OutSendWipInDTO();
                var retMessage = new RetMessage<OutSendWipInDTO>(data, RetCode.Success, "屏蔽厂级mes结果");
                return retMessage;
            }
        }   

        //发送在制品出站
        [OperationContract]
        public RetMessage<string> SendWipOut(SendWipOutParam param)
        {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                string ret = APIMethod.Call(Url.SendWipOutUrl, param);
                //var retMessage = ret.ToObject<RetMessage<string>>();
                var retData = ret.ToObject<MesRet>();
                RetMessage<string> retMessage;
                if (retData.Code == "0")
                    retMessage = new RetMessage<string>(retData.Message, RetCode.Success);
                else
                    retMessage = new RetMessage<string>(retData.Message, RetCode.Ng);
                retMessage.data = retData.Data;
                if (retMessage.data.IsNullOrEmpty())
                {
                    retMessage.data = "";
                    return retMessage;
                }

                RecordWipOut model = new RecordWipOut();
                model.CopyMatchingProperties(retMessage.data);
                List<RecordWipOut> models = new List<RecordWipOut>() { model };
                sendWipOutLogic.InsertSplitTableList(models);
                return retMessage;
            }
            else
            {
                var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                return retMessage;
            }
        }

        //上传在制品结果数据
        [OperationContract]
        public RetMessage<string> SendResultData(SendResultDataParam param)
        {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                string ret = APIMethod.Call(Url.SendResultDataUrl, param);
                //var retMessage = ret.ToObject<RetMessage<string>>();
                var retData = ret.ToObject<MesRet>();
                RetMessage<string> retMessage;
                if (retData.Code == "0")
                    retMessage = new RetMessage<string>(retData.Message, RetCode.Success);
                else
                    retMessage = new RetMessage<string>(retData.Message, RetCode.Ng);
                retMessage.data = retData.Data;
                if (retMessage.data.IsNullOrEmpty())
                {
                    retMessage.data = "";
                    return retMessage;
                }

                RecordResultData model = new RecordResultData();
                model.CopyMatchingProperties(param);
                List<RecordResultData> models = new List<RecordResultData>() { model };
                sendResultDataLogic.InsertSplitTableList(models);
                return retMessage;
            }
            else
            {
                var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                return retMessage;
            }
        }

        //发送报警信息
        [OperationContract]
        public RetMessage<string> SendEqptErrorInfo(SendEqptErrorInfoParam param)
        {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                string ret = APIMethod.Call(Url.SendEqptErrorInfoUrl, param);

                //var tring = JsonConvert.DeserializeObject<string>(ret);
                //var retMessage = new RetMessage<string>();
                // retMessage.data = ret;
                // retMessage.message = "";
                // retMessage.messageType = RetCode.Success;
                //var retMessage = new RetMessage<string>(tring, RetCode.Success, "");
                //var retMessage = ret.ToObject<RetMessage<string>>();
                //var retMessage = ret.ToObject<RetMessage<string>>();
                var retData = ret.ToObject<MesRet>();
                RetMessage<string> retMessage;
                if (retData.Code == "0")
                    retMessage = new RetMessage<string>(retData.Message, RetCode.Success);
                else
                    retMessage = new RetMessage<string>(retData.Message, RetCode.Ng);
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
                sendEqptErrorInfoLogic.InsertSplitTableList(models);
                return retMessage;
            }
            else
            {
                var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                return retMessage;
            }
        }

        //发送设备状态变更信息
        [OperationContract]
        public RetMessage<string> SendEqptStateInfo(SendEqptStateInfoParam param)
        {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                string ret = APIMethod.Call(Url.SendEqptStateInfoUrl, param);
                var retData = ret.ToObject<MesRet>();
                RetMessage<string> retMessage;
                
                //var retMessage = ret.ToObject<RetMessage<string>>();
                if (retData.Code =="0")
                    retMessage = new RetMessage<string>(retData.Message, RetCode.Success);
                else
                    retMessage = new RetMessage<string>(retData.Message, RetCode.Ng);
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
                sendEqptStateInfoLogic.InsertSplitTableList(models);
                return retMessage;
            }
            else
            {
                var retMessage = new RetMessage<string>("", RetCode.Success, "屏蔽厂级mes结果");
                return retMessage;
            }
        }

        //获取在制品实时信息
        [OperationContract]
        public RetMessage<OutGetWipRealInfoDTO> GetWipRealInfo(GetWipRealInfoParam param)
        {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                string ret = APIMethod.Call(Url.GetWipRealInfoUrl, param);
                //var retData=ret.ToObject<OutGetWipRealInfoDTO>
                var retMessage = ret.ToObject<RetMessage<OutGetWipRealInfoDTO>>();
                if (retMessage.data.IsNullOrEmpty())
                {
                    retMessage.data = new OutGetWipRealInfoDTO();
                    return retMessage;
                }

                RecordWipRealInfo model = new RecordWipRealInfo();
                List<RecordWipRealInfo> models = new List<RecordWipRealInfo>() { model };

                getWipRealInfoLogic.InsertSplitTableList(models);
                return retMessage;
            }
            else
            {
                OutGetWipRealInfoDTO data = new OutGetWipRealInfoDTO();
                var retMessage = new RetMessage<OutGetWipRealInfoDTO>(data, RetCode.Success, "屏蔽厂级mes结果");
                return retMessage;
            }
        }

        //电芯转码
        [OperationContract]
        public RetMessage<OutTranscodeCellCode> TranscodeCellInfo(TranscodeCellInfoParam param)
        {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                string ret = APIMethod.Call(Url.TranscodeCellInfo, param);
                var retMessage = ret.ToObject<RetMessage<OutTranscodeCellCode>>();
                List<RecordTranscodeCellCode> models = new List<RecordTranscodeCellCode>();

                if (retMessage.data.IsNullOrEmpty())
                {
                    retMessage.data = new OutTranscodeCellCode();
                    return retMessage;
                }

                foreach (var e in retMessage.data.TranscodeCellCodes)
                {
                    RecordTranscodeCellCode model = new RecordTranscodeCellCode();
                    model.CopyMatchingProperties(e);
                    models.Add(model);
                }
                transcodeCellInfoLogic.InsertSplitTableList(models);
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

        //获取工单列表
        //如果多次获取，需要筛选掉同样的，不要再插入
        [OperationContract]
        public RetMessage<List<OrderDTO>> GetWorkOrderList(GetWorkOrderListParam param)
        {
            apiSettingLogic.GetEnable(out bool agvEnable, out bool mesEnable);
            if (mesEnable)
            {
                param.States = new List<int> { 3 };
                string ret = APIMethod.Call(Url.GetWorkOrderListUrl, param);

                var retData = ret.ToObject<MesRet>();
                
                List<OrderDTO> orderList = retData.Data.ToObject<List<OrderDTO>>();

                RetMessage<List<OrderDTO>> retMessage;
                //List<OrderDTO>
                //var retMessage = ret.ToObject<RetMessage<List<OrderDTO>>>();
                if (retData.Code == "0")
                    retMessage = new RetMessage<List<OrderDTO>>(orderList, RetCode.Success);
                else
                    retMessage = new RetMessage<List<OrderDTO>>(null, RetCode.Ng);              
                //if (retMessage.messageType == RetCode.Success)
                //{
                 //   List<ParamOrder> models = new List<ParamOrder>();
                 //   foreach (var e in retMessage.data)
                  //  {
                 //       ParamOrder model = new ParamOrder();
                 //       model.CopyMatchingProperties(e);
                 //       models.Add(model);
                 //   }
                 //   getWorkOrderListLogic.insertOrders(models);
               // }
                return retMessage;
            }
            else
            {
                List<OrderDTO> data = new List<OrderDTO>();
                var retMessage = new RetMessage<List<OrderDTO>>(data, RetCode.Success, "屏蔽厂级mes结果");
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

        //静置库任务下发,不需要反馈
        [OperationContract]
        public RetMessage<AgvRet> AgvStaticLibTaskDeliver(AgvStaticLibTaskDeliverParam param)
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
                
                agvStaticLibTaskLogic.InsertAgvStaticLibTask(param, out RetMessage<AgvRet> ret);
                return ret;
            }
            else
            {
                AgvRet data = new AgvRet();
                var retMessage = new RetMessage<AgvRet>(data, RetCode.Success, "屏蔽AGVZ结果");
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