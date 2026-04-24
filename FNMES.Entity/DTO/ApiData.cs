using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Bcpg;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

//工厂mes的DTO
namespace FNMES.Entity.DTO.ApiData
{
    public class StringParam
    {
        public string Data;
    }
    public class StringListParam
    {
        public List<string> Data;
    }
    //上料验证接口参数
    public class CheckLoadedMaterialParam
    {
        public string StationCode;
        public string LineCode;
        public string ProcessCode;
        public string WipNo;
        public string OrderNo;
        public string ProductSpec;
        public List<MaterialOfCheck> MaterialList;
    }
    public class MaterialOfCheck
    {
        public string MaterialCode;
        public string MaterialSn;
        public string FeederNo;
    }

    //上料验证接口Data返回
    public class OutCheckLoadedMaterialDTO
    {
        public int StepNo;                             //工步编号
        public string MaterialSn;                      //物料SN码/批次码
        public string MaterialCode;                    //
        public bool IsOk;
        public string MsgCode;
        public string MsgDesc;
        public string MaterialName;
        public string MaterialType;
        public string TraceType;
        public OutCheckLoadedMaterialBP180DTO WipAB;
    }

    public class OutCheckLoadedMaterialBP180DTO
    {
        public string WipNoType;
        public string WipNoA;
        public string WipNoExA;
        public int QaStateA;
        public string QaRemarkA;
        public int QaStateB;
        public string QaRemarkB;
        public int UnionQaState;
        public string UnionQaRemark;
    }

    //上传在制品用料数据
    public class SendMaterialDataParam
    {
        public string StationCode;
        public string ProcessCode;
        public string LineCode;
        public string WipNo;
        public string OrderNo;
        public List<UsedMaterialDTO> MaterialDatas; 
    }
    public class UsedMaterialDTO
    {
        public int StepNo;
        public string MaterialSn;
        public string MaterialCode;
        public decimal MaterialQty;
        public string Remark1;
        public string Remark2;
        public string Remark3;
    }
    //申请在制品编号
    public class GetWipCodesParam
    {
        public string StationCode;
        public string ProcessCode;
        public string LineCode;
        public string OrderNo;
        public int CodeNum;
        public string ProductSpec;
    }

    //发送在制品进站
    public class SendWipInParam
    {
        public string StationCode;
        public string LineCode;
        public string ProcessCode;
        public string WipNo;
        public string TrayNo;
        public string EqptNo;
        public DateTime StartTime;
        public string UserId;
        public string OrderNo;
        public int OnTrayQty;
        public bool IsDebug;
        public string ProductSpec;
    }
    public class OutSendWipInDTO
    {
        public string OrderNo;
        public string OrderState;
        public string OrderType;
        public string WipNo;
        public string QaStatus;
        public string ProcessCode;
        public string LineCode;
        public string ProductCode;
        public string ProductName;
        public string ProductSpec;
        public string WipNoEx;
        public string TrayNo;
        public string OnTrayWips;
        public string OpActionCode;
        public string OpMark;
        public string WipNoType;
    }
    //发送在制品出站
    public class SendWipOutParam
    {
        public string StationCode;
        public string LineCode;
        public string ProcessCode;
        public string OrderNo;
        public string WipNo;
        public string TrayNo;
        public string EqptNo;
        public DateTime EndTime;
        public float UserdTime;
        public string UserId;
        public string QaStatus;
        public string QaRemark;
        public int OnTrayQty;
        public string ShiftUser;
        public string ShiftCode;
        public DateTime ShiftDate;
    }
    public class TestItemDTO 
    {
        public string ItemName;
        public string ItemParamName;
        public string ItemParamValue;
        public string ItemParamUnit;
        public string ItemParamLimt;
        public DateTime ItemParamTime;
        public string ItemParamCond;
        public string ItemAppName;
        public string ItemParamResult;
        public string ItemParamResultDesc;
        public string ItemParamLimtDown;
        public string ItemParamLimtUp;
        public string ChildWipNo;
    }
    //上传在制品结果数据
    public class SendResultDataParam
    {
        public string StationCode;
        public string ProcessCode;
        public string LineCode;
        public string WipNo;
        public string OrderNo;
        public List<TestItemDTO> ResultDatas;
    }
    //发送设备报警信息
    public class SendEqptErrorInfoParam
    {
        public List<EqptErrorDTO> DataList;
    }
    public class EqptErrorDTO
    {
        public string StationCode;
        public string LineCode;
        public string EqptNo;
        public DateTime ErrorTime;
        public int ErrorState;
        public string ErrorCode;
        public string ErrorDesc;
    }
    //发送设备状态信息
    public class SendEqptStateInfoParam
    {
        public List<EqptStateDTO> DataList;
    }

    public class EqptStateDTO
    {
        public string StationCode;
        public string LineCode;
        public string EqptNo;
        public DateTime EqptTime;
        public string EqptState;
        public string EqptReason;
        //public string ErrorCode;
        //public string ErrorDesc;
    }
    //获取在制品实时信息
    public class GetWipRealInfoParam
    {
        public string WipNo;
    }
    
    public class MesRet
    {
        public string Code;
        public string Message;
        public string Data;
    }

    public class OutGetWipRealInfoDTO
    {
        public string WipNo;
        public string WipNoEx;
        public string StationCode;
        public string ProcessCode;
        public string LineCode;
        public string OrderNo;
        public string WipGrade;
        public string WipClassify;
        public int WipQaStatus;
        public string TrayNo;
        public int WipPtX;
        public int WipPtY;
        public int WipPtZ;
    }

    //电芯转码
    public class TranscodeCellInfoParam
    {
        public string LineCode;
        public List<string> CellCodes;
    }

    public class OutTranscodeCellCode
    {
        public OutTranscodeCellCode() {
            TranscodeCellCodes = new List<TranscodeCellCode>();
        }
        public List<TranscodeCellCode> TranscodeCellCodes;
    }
    public class TranscodeCellCode
    {
        public string CellCode;
        public string Transcode;
    }
    //获取工单列表
    public class GetWorkOrderListParam
    {
        public string StationCode;
        public string LineCode;
        public string ProcessCode;
        public List<int> States;
        public List<string> OrderNos;
    }

    public class SendProcessDataParamEX
    {
        public string StationCode;
        public string ProcessCode;
        public string LineCode;
        public string WipNo;
        public string OrderNo;
        public string ConType;
        public List<string> ParamNames;
        public List<List<string>> ParamDatas;
    }
    public class SendProcessDataParam
    {
        public string StationCode;
        public string ProcessCode;
        public string LineCode;
        public string WipNo;
        public string OrderNo;
        public string ConType;
        public List<string> ParamNames;
        public List<string> ParamDatas;
      
    }

    public class OrderDTO
    {
        public string OrderNo;
        public string PlanNo;
        public int OrderSort;
        public int OrderState;
        public int OrderType;
        public decimal PlanQty;
        public decimal FinishQty;
        public decimal OnLineQty;
        public string ProductCode;
        public string ProductName;
        public string ProductSpec;
        public string LineCode;
        public DateTime PlanTime;
        public string Remark;
    }
    
    //获取电芯数据
    public class GetCellInfoParam
    {
        public List<string> CellList;
    }

    //获取所有电芯数据
    public class GetCellAllInfoParam
    {
        public List<string> CellList;
    }

    //获取包体标签信息
    public class GetWipNoLabelInfoParam
    {
        public string WipNo;
        public string LineCode;
    }

    

    //获取在制品下一工序
    public class GetWipInfoWithNextProcessParam
    {
        public string WipNo;
    }


    public class GetPackMinCapacityParam
    {
        public string packno;
    }

    //上传最新物料批次信息
    public class SendMaterialBatchInfoParam
    {
        public string LineCode;
        public string StationCode;
        public string MMaterialName;
        public string MMaterialSn;
        public string MMaterialCode;
        public string ProcessCode;
        public string MMaterialUnit;
        public string MMaterialTraceType;
    }

    //获取返修工序
    public class GetReworkProcessParam
    {
        public string WipNo;
    }


    /*************************************/
    //WMS->agv：任务下发(静置库)
    public class AgvStaticLibTaskDeliverParam
    {
        //任务号
        public string taskId { get; set; }
        //产品条码
        public string productCode { get; set; }
        //产品类型
        //1、当callType为2，且产品类型不为空的情况下，静置库优先楚这个类型的产品
        //2、当callType为1，必须对产品类型赋值，告知静置库产品类型，例如上层电芯，托盘等等
        public string productType { get; set; }
        //工位地址，上料和下料的工位实际上是固定的，因为是一进一出
        public string stationCode { get; set; }
        //1.下料（线体-静置库）
        //2.上料（所有产品时间顺序）
        public string callType { get; set; }
        //当callType等于1的时候必送(分钟)
        public string sitDuration { get; set; }
    }

    //单机->线体mes：webservices任务下发,包含了起点和终点的工序(非静置库)
    //工序和工位是多对多的关系，但是工位和工序结合起来是一对一的
    public class AgvTaskDeliverParamEx
    {
        //任务号
        public string taskId { get; set; }
        //产品条码
        public string productCode { get; set; }
        //类型
        public string productType { get; set; }

        //工位起点
        public string start { get; set; }
        //工位终点
        public string target { get; set; }

        //区域
        public string region { get; set; }

        //工序起点
        public string processStart { get; set; }
        //工序终点
        public string processTarget { get; set; }
        //ng标志，1ng，0正常
        public string ng { set; get; }

        //任务优先级
        public string priority {  set; get; }

        //任务类型
        public string taskType { set; get; }
    }

    //WMS->AGV：任务下发(非静置库)
    public class AgvTaskDeliverParam
    {
        //任务号
        public string taskId { get; set; }
        //产品条码
        public string productCode { get; set; }
        //类型
        public string productType { get; set; }
        //起点
        public string start { get; set; }
        //终点
        public string target { get; set; }
        //区域
        public string region { get; set; }
        //ng，1ng，0正常
        public string ng { get; set; }

        //任务优先级
        public string priority { set; get; }

        //任务类型
        public string taskType { set; get; }
    }
    //AGV-->WMS：任务下发反馈(非静置库)
    public class TaskReportParam
    {
        //执行任务的Agv编码
        public string agvCode;
        //起点
        public string start;
        //终点
        public string target;
        //任务id
        public string taskId;
        //任务状态
        public int taskStatus;
        //任务类型
        public string taskType;
        //时间戳
        public string timestamp;
    }

    public class StationTaskParam
    {
        //条码
        public string ProductCode { get; set; }
        //产品类型
        public string ProductType { get; set; }
        //位置类型
        public string PointType { get; set; }
        //当前工位编码
        public string StationCode { get; set; }
        //当前工序编码
        public string ProcessCode { get; set; }
        //下一个工位编码
        public string NextStationCode { get; set; }
        //下一个工序编码
        public string NextProcessCode { get; set; }
        //Ng
        public string Ng { get; set; }
    }

    public class AskTargetParam
    {
        //任务号
        public string taskId { get; set; }
        //产品条码
        public string productCode { get; set; }
        //指当前物料的类型
        public string productType { get; set; }
        //起点
        public string start { get; set; }
        //区域点
        public string region { get; set; }
    }
    //光栅安全请求
    public class AskCurtainParam
    {
        public string gratingNo { get; set; }
        public string accessType { get; set; }
        public string peripheralsId { get; set; }

        //带载
        public string loadState { get; set; }  
    }
    //光栅安全请求反馈
    public class AskCurtainFeedbackParam
    {
        public string gratingNo;
        public string status;
        public string reason;
        public string peripheralsId;
    }

    //agv交互返回
    public class AgvRet
    {
        //结果
        public string Result;
        //Code:0-任务创建成功，非 0-任务创建失败
        public string Code;
        //错误信息
        public string Msg;
        //Agvjson数据
        public string Data;
        //PRIMARYKEY
        public string DataEx;

        public AgvRet(bool result, string Msg, string Data,string DataEx="")
        {
            Result = result ? "0" : "-1";
            Code = result ? "0" : "-1";
            this.Msg = Msg;
            this.Data = Data;
            this.DataEx = DataEx;
        }
        public AgvRet()
        {
            Result = "-1";
            Code = "-1";
        }
    }

   

    //反查数据库获取AGV光栅请求，最新ID及名称
    public class AgvRasterResult
    {
        public string 任务ID { get; set; }
        public string 光栅AGV名称 { get; set; }
    }




    public class getStaticLibStatus
    {
        //结果
        public string Result;
        //Code:0-任务创建成功，非 0-任务创建失败
        public string Code;
        //错误信息
        public string Msg;
        //Agvjson数据
        public JObject Data;
        //PRIMARYKEY
        public string DataEx;

        public getStaticLibStatus(bool result, string Msg, JObject Data, string DataEx = "")
        {
            Result = result ? "0" : "-1";
            Code = result ? "0" : "-1";
            this.Msg = Msg;
            this.Data = Data;
            this.DataEx = DataEx;
        }
        public getStaticLibStatus()
        {
            Result = "-1";
            Code = "-1";
        }
    }

    //public class AgvRetEx : AgvRet
    //{
    //    public string DataEx;

    //    public AgvRetEx()
    //    {
    //        Result = "-1";
    //        Code = "=1";
    //    }
    //}
    /*************************************************/
    public class LoginData
    {
        public string operatorName { get; set; }
        public string operatorNo {  get; set; }
        public List<string> operatorRoleCode {  get; set; }
    }

    [DataContract]
    public class nullObject
    {

    }
}
