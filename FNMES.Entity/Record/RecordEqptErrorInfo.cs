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
    [SugarTable("Record_EqptErrorInfo_{year}{month}{day}")]

    public class RecordEqptErrorInfo : RecordBase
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
        ///  报警日期时间
        ///</summary>
        [SugarColumn(ColumnName = "ErrorTime", IsNullable = true)]
        public DateTime? ErrorTime { get; set; }
        /// <summary>
        /// 故障(报警)状态【0：开始，1：关闭】
        /// </summary>
        [SugarColumn(ColumnName = "ErrorState", IsNullable = true)]
        public string ErrorState { get; set; }
        /// <summary>
        ///  故障报警编码（唯一）
        ///</summary>
        [SugarColumn(ColumnName = "ErrorCode", IsNullable = true)]
        public string ErrorCode { get; set; }

        /// <summary>
        ///  故障原因描述
        ///</summary>
        [SugarColumn(ColumnName = "ErrorDesc", IsNullable = true)]
        public string ErrorDesc { get; set; }
    }
}
