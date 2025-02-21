using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 历史表
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_EqptStateInfo_{year}{month}{day}")]

    public class RecordEqptStateInfo:RecordBase
    {
        /// <summary>
        ///  工位编码
        ///</summary>
        [SugarColumn(ColumnName = "StationCode", IsNullable = true)]
        public string StationCode { get; set; }
        /// <summary>
        ///  产线编码
        ///</summary>
        [SugarColumn(ColumnName = "LineCode", IsNullable = true)]
        public string LineCode { get; set; }
        /// <summary>
        ///  设备编码
        ///</summary>
        [SugarColumn(ColumnName = "EqptNo", IsNullable = true)]
        public string EqptNo { get; set; }
        /// <summary>
        ///  状态变更时间
        ///</summary>
        [SugarColumn(ColumnName = "EqptTime", IsNullable = true)]
        public DateTime EqptTime { get; set; }
        /// <summary>
        /// 设备状态（10待机、20负载、30停机、40故障）
        /// </summary>
        [SugarColumn(ColumnName = "EqptState", IsNullable = true)]
        public string EqptState { get; set; }
        /// <summary>
        ///  变更原因
        ///</summary>
        [SugarColumn(ColumnName = "EqptReason", IsNullable = true)]
        public string EqptReason { get; set; }
    }
}
