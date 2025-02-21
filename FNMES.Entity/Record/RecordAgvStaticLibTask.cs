using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    //弃用
    //[SplitTable(SplitType.Month)]
    //[SugarTable("Record_AgvStaticLibTask_{year}{month}{day}")]
    //[SugarIndex("index_Param_AgvStaticLibTask_TaskId", nameof(RecordAgvStaticLibTask.TaskId), OrderByType.Asc)]
    //public class RecordAgvStaticLibTask : RecordBase
    //{
    //    /// <summary>
    //    ///  任务号
    //    ///</summary>
    //    [SugarColumn(ColumnName = "TaskId", IsNullable = true)]
    //    public string TaskId { get; set; }
    //    /// <summary>
    //    ///  产品条码
    //    ///</summary>
    //    [SugarColumn(ColumnName = "ProductCode", IsNullable = true)]
    //    public string ProductCode { get; set; }
    //    /// <summary>
    //    ///  产品类型
    //    ///</summary>
    //    [SugarColumn(ColumnName = "ProductType", IsNullable = true)]
    //    public string ProductType { get; set; }
    //    /// <summary>
    //    ///  工位地址
    //    ///</summary>
    //    [SugarColumn(ColumnName = "Start", IsNullable = true)]
    //    public string stationCode { get; set; }
    //    /// <summary>
    //    /// 呼叫类型
    //    /// 1.下料(线体-静置库)
    //    /// 2.上料(所有产品时间顺序)
    //    /// </summary>
    //    [SugarColumn(ColumnName = "CallType", IsNullable = true)]
    //    public string CallType { get; set; }
    //    //静置时间，单机设置
    //    [SugarColumn(ColumnName = "SitDuration", IsNullable = true)]
    //    public string SitDuration { get; set; }
    //}
}
