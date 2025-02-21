using CCS.WebUI;
using FNMES.Entity.Record;
using FNMES.Utility.Core;
using FNMES.Utility.Network;
using FNMES.WebUI.Logic.Record;
using System.CodeDom;
using System.Diagnostics;
using System.Threading.Tasks;

namespace FNMES.WebUI.API
{
    public static class Url
    {
        public const string HeartbeatUrl = "/api/pa/healthCheck";                          //心跳接口
        public const string LoginUrl = "/api/pa/doLogin";                                  //人员登录接口
        public const string GetOrderUrl = "/api/pa/syncTaskOrders";                        //派工单同步接口
        public const string SelectOrderUrl = "/api/pa/syncTaskOrderStatus";                //派工单状态同步接口
        public const string GetRecipeUrl = "/api/pa/dispatchRecipe";                       //工艺参数和配方下发接口
        public const string GetLabelUrl = "/api/pa/applySNCode";                           //内控码&REESS码申请 
        public const string InStationUrl = "/api/pa/doInbound";                            //进站接口
        public const string PartUploadUrl = "/api/pa/uploadMaterialConsumption";           //追溯件信息上传接口（物料绑定）
        public const string ProcessUploadUrl = "/api/pa/uploadProcessParameters";          //过程数据上传接口
        public const string OutStationUrl = "/api/pa/doOutbound";                          //出站接口
        public const string EquipmentStateUrl = "/api/pa/syncEquipStatus";                 //工位/设备状态变更接口
        public const string EquipmentErrorUrl = "/api/pa/syncEquipAlarms";                 //工位/设备报警变更接口
        public const string EquipmentStopUrl = "/api/pa/shutdownEquip";                    //工位/设备停机接口
        public const string ReworkUrl = "/api/pa/uploadRepairInfo";                        //返修信息上传接口
        public const string ToolRemainUrl = "/api/pa/uploadWearPartLife";                  //夹治具寿命上传接口
        public const string QualityStop = "/api/pa/qualityStopTag";                        //质量停机牌下发接口
        public const string GetPackInfoUrl = "/api/pa/getPackInfo";                        //PACK信息获取接口  
        public const string BindPalletUrl = "/api/pa/bindSNAndAGV";                        //内控码与AGV工装码绑定上传接口
        public const string UnBindPalletUrl = "/api/pa/unbindSNAndAGV";                    //内控码与AGV工装码解绑上传接口
        public const string AndonUrl = "/api/pa/getAndonInfo";                             //ANDON接口
        public const string AndonParamUrl = "/api/pa/getAndonType";                        //ANDON异常类型下发接口
        public const string UnbindPackUrl = "/api/pa/unbindPack";                          //PACK拆解接口
        public const string BindPackUrl = "/api/pa/bindPack";                              //PACK重组接口
        public const string UnbindMaterial = "/api/pa/uploadUnbindMaterial";               //返修房PACK拆解接口

        //厂级mes接口
        public static string GetServieNameUrl = AppSetting.FactoryUrl + "/GetServieName";                            //接口测试，进行心跳测试判断网络，数据库是否正常。
        public static string GetWorkOrderListUrl = AppSetting.FactoryUrl + "/Service/ApiService/GetWorkOrderList";                      //获取已下发的工单列表。
        public static string GetWipCodesUrl = AppSetting.FactoryUrl + "/Service/ApiService/GetWipCodes";                                //申请在制品编号。
        public static string SendWipInUrl = AppSetting.FactoryUrl + "/Service/ApiService/SendWipIn";                                    //发送在制品进站。
        public static string CheckLoadMaterialUrl = AppSetting.FactoryUrl + "/Service/ApiService/CheckLoadedMaterial";                  //对工位物料条码进行验证，并返回每一个物料条码验证结果。
        public static string SendMaterialDataUrl = AppSetting.FactoryUrl + "/Service/ApiService/SendMaterialData";                      //上传在制品用料数据。
        public static string SendWipOutUrl = AppSetting.FactoryUrl + "/Service/ApiService/SendWipOut";                                  //发送在制品出站（并包含需要的过站测试判定数据及物料信息）。
        public static string SendResultDataUrl = AppSetting.FactoryUrl + "/Service/ApiService/SendResultData";                          //上传在制品出站的测试结果数据。
        public static string SendEqptStateInfoUrl = AppSetting.FactoryUrl + "/Service/ApiService/SendEqptStateInfo";                    //发送设备状态变更信息。
        public static string SendEqptErrorInfoUrl = AppSetting.FactoryUrl + "/Service/ApiService/SendEqptErrorInfo";                    //上报设备故障报警信息。
        public static string UpdateWipQaStateUrl = AppSetting.FactoryUrl + "/Service/ApiService/UpdateWipQaState";                      //判定在制品质量状态。
        public static string GetWipRealInfoUrl = AppSetting.FactoryUrl + "/Service/ApiService/GetWipRealInfo";                          //上报设备故障报警信息。
        public static string SendMaterialDataForFdUrl = AppSetting.FactoryUrl + "/Service/ApiService/SendMaterialDataForFd";            //上传在制品用料数据。
        public static string SendMultMaterialDataForFdUrl = AppSetting.FactoryUrl + "/Service/ApiService/SendMultMaterialDataForFd";    //上传在制品用料数据。
        public static string SendProcessData = AppSetting.FactoryUrl + "/Service/ApiService/SendProcessData";                           //上传在制品关联的过程性数据（如：拧紧）
        public static string SendMultProcessData = AppSetting.FactoryUrl + "/Service/ApiService/SendMultProcessData";                   //上传在制品关联的过程性数据（如：拧紧）
        public static string TranscodeCellInfo = AppSetting.FactoryUrl + "/Service/ApiService/TranscodeCellInfo";                       //电芯转码

        //Agv接口
        public static string AgvTaskDeliverUrl = AppSetting.AgvUrl + "/api/XCMG/nonStaticLibraryTaskDistribution";   //Agv非静置库任务下发
        public static string AgvTaskFeedbackUrl = AppSetting.AgvUrl + "/TaskFeedBack";                               //Agv任务反馈
        public static string AgvStaticLibTaskDeliverUrl = AppSetting.AgvUrl + "/api/XCMG/batteryStorageTaskDistribution";               //Agv静置库任务下发
        public static string AgvAskCurtainFeedbackUrl = AppSetting.AgvUrl + "/api/XCMG/gratingSecurityRequestFeedback";                    //Agv光栅安全请求反馈
        //public static string AgvAskCurtainFeedbackUrl = AppSetting.AgvUrl +"/AskCurtainFeedBack";                    //Agv光栅安全请求反馈
    }
    public class APIMethod
    {
        private static readonly RecordApiLogic logic;
        private static readonly string url;

        static APIMethod() { 
            logic = new RecordApiLogic();
            //url = AppSetting.FactoryUrl;
        }

        public static string Call(string method, object param, bool disableLog = false)
        {
            //method =  url + method;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            string response = WebApiRequest.DoPostJson(method, param);
            
            if(response.IsNullOrEmpty()) {
                //此处用F表示，访问接口失败。。用于区分访问接口失败和调用结果的E
                response = "{\"messageType\":\"F\",\"message\":\"工厂接口超时或无响应\",\"data\":null}";
            }
            stopwatch.Stop();
            if(!disableLog)
            {
                var task = Task.Run(() => logic.Insert(new RecordApi()
                {
                    Url = method,
                    RequestBody = param.ToJson(),
                    ResponseBody = response,
                    Elapsed = (int)stopwatch.Elapsed.TotalMilliseconds
                }));
            }
            return response;
        }

        public static string Call(string method,string jsonData,bool disableLog=false)
        {
            //method = url + method;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            string response = WebApiRequest.DoPostJsonData(method, jsonData);

            if (response.IsNullOrEmpty())
            {
                //此处用F表示，访问接口失败。。用于区分访问接口失败和调用结果的E
                response = "{\"messageType\":\"F\",\"message\":\"工厂接口超时或无响应\",\"data\":null}";
            }
            stopwatch.Stop();
            if (!disableLog)
            {
                logic.Insert(new RecordApi()
                {
                    Url = method,
                    RequestBody = jsonData,
                    ResponseBody = response,
                    Elapsed = (int)stopwatch.Elapsed.TotalMilliseconds
                });
            }
            return response;
        }
    }
}

