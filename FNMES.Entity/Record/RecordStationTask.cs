using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 1、插入起点数据的时候，查下一个工序
    /// 2、插入终点数据的时候，查上一个工序
    /// 3、查询到对应数据后，生成任务号派发给Agv，更新对应行的taskId，以及把状态更新为完成
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_StationTask_{year}{month}{day}")]
    [SugarIndex("index_Record_StationTask_TaskId", nameof(RecordStationTask.ProcessCode), OrderByType.Asc)]
    public class RecordStationTask : RecordBase
    {
        /// <summary>
        ///  任务号，如果起点终点都存在对应的行，就能生成任务号
        ///</summary>
        [SugarColumn(ColumnName = "TaskId", IsNullable = true)]
        public string TaskId { get; set; }
        /// <summary>
        ///  可能是托盘码，可能是产品码，出料的时候要给
        ///</summary>
        [SugarColumn(ColumnName = "ProductCode", IsNullable = true)]
        public string ProductCode { get; set; }
        /// <summary>
        ///  类型，出料的时候要给G01,G02,S06
        ///</summary>
        [SugarColumn(ColumnName = "ProductType", IsNullable = true)]
        public string ProductType { get; set; }
        /// <summary>
        ///  定义这个是起点，还是终点，1是起点，2是终点
        ///</summary>
        [SugarColumn(ColumnName = "PointType", IsNullable = true)]
        public string PointType { get; set; }
        /// <summary>
        ///  StationCode当前工位编码
        ///</summary>
        [SugarColumn(ColumnName = "StationCode", IsNullable = true)]
        public string StationCode { get; set; }
        /// <summary>
        ///  ProcessCode当前工序编码
        ///</summary>
        [SugarColumn(ColumnName = "ProcessCode", IsNullable = true)]
        public string ProcessCode { get; set; }

        /// <summary>
        /// 单机在下发下料请求时候如果可以给下一个工位编码，就以单机的为准，如果没给就以工艺配置为准
        ///</summary>
        [SugarColumn(ColumnName = "NextStationCode", IsNullable = true)]
        public string NextStationCode { get; set; }
        /// <summary>
        /// 单机在下发下料请求时候如果可以给下一个工序编码，就以单机的为准，如果没给就以工艺配置为准
        ///</summary>
        [SugarColumn(ColumnName = "NextProcessCode", IsNullable = true)]
        public string NextProcessCode { get; set; }

        /// <summary>
        /// Status用来标记是否已经生成任务，1是未生成任务，2是已生成
        /// </summary>
        [SugarColumn(ColumnName = "Status", IsNullable = true)]
        public string Status { get; set; }

        /// <summary>
        /// Ng
        /// </summary>
        [SugarColumn(ColumnName = "Ng", IsNullable = true)]
        public string Ng { get; set; }

    }
}
