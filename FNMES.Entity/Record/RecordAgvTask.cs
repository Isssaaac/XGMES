using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_AgvTask_{year}{month}{day}")]
    [SugarIndex("index_Record_AgvTask_TaskId", nameof(RecordAgvTask.TaskId), OrderByType.Asc)]
    public class RecordAgvTask : RecordBase
    {
        /// <summary>
        ///  任务号
        ///</summary>
        [SugarColumn(ColumnName = "TaskId", IsNullable = true)]
        public string TaskId { get; set; }
        /// <summary>
        ///  产品条码
        ///</summary>
        [SugarColumn(ColumnName = "ProductCode", IsNullable = true)]
        public string ProductCode { get; set; }
        /// <summary>
        ///  产品类型
        ///</summary>
        [SugarColumn(ColumnName = "ProductType", IsNullable = true)]
        public string ProductType { get; set; }
        /// <summary>
        ///  起点
        ///</summary>
        [SugarColumn(ColumnName = "Start", IsNullable = true)]
        public string Start { get; set; }
        /// <summary>
        /// 终点
        /// </summary>
        [SugarColumn(ColumnName = "Target", IsNullable = true)]
        public string Target { get; set; }
        /// <summary>
        ///  区域
        ///</summary>
        [SugarColumn(ColumnName = "Region", IsNullable = true)]
        public string Region { get; set; }
        /// <summary>
        /// 下发时间
        /// </summary>
        [SugarColumn(ColumnName = "AssignTime", IsNullable = true)]
        public DateTime? AssignTime { get; set; }
        /// <summary>
        /// 任务开始时间,agv返回
        /// </summary>
        [SugarColumn(ColumnName = "StartTime", IsNullable = true)]
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 状态,agv返回
        /// </summary>
        [SugarColumn(ColumnName = "Status", IsNullable = true)]
        public string Status { get; set; }

        /// <summary>
        /// 保留
        /// </summary>
        [SugarColumn(ColumnName = "Flag", IsNullable = true)]
        public string Flag { get; set; }

        /// <summary>
        ///  起点工序
        ///</summary>
        [SugarColumn(ColumnName = "StartProcess", IsNullable = true)]
        public string StartProcess { get; set; }
        /// <summary>
        /// 终点工序
        /// </summary>
        [SugarColumn(ColumnName = "TargetProcess", IsNullable = true)]
        public string TargetProcess { get; set; }

        /// <summary>
        /// 标记NG，
        /// </summary>
        [SugarColumn(ColumnName = "Ng", IsNullable = true)]
        public string Ng { get; set; }

        /// <summary>
        /// 呼叫类型，这个不为空，就是静置库
        /// 1.下料(线体-静置库)
        /// 2.上料(所有产品时间顺序)
        /// </summary>
        [SugarColumn(ColumnName = "CallType", IsNullable = true)]
        public string CallType { get; set; }
        //静置时间，单机设置
        [SugarColumn(ColumnName = "SitDuration", IsNullable = true)]
        public string SitDuration { get; set; }
    }
}
