using System;
using System.Collections.Generic;
using System.Linq;
using FNMES.Entity.Record;
using SqlSugar;
namespace FNMES.Entity.Param
{
    /// <summary>
    /// 申请在制品编号
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_WipCodes_{year}{month}{day}")]
    public class RecordWipCodes : RecordBase
    {
        /// <summary>
        ///  工位编码
        ///</summary>
        [SugarColumn(ColumnName = "stationCode", IsNullable = true)]
        public string StationCode { get; set; }

        /// <summary>
        ///  工序编码
        ///</summary>
        [SugarColumn(ColumnName = "ProcessCode", IsNullable = true)]
        public string ProcessCode { get; set; }

        /// <summary>
        ///  产线编码
        ///</summary>
        [SugarColumn(ColumnName = "lineCode", IsNullable = true)]
        public string LineCode { get; set; }
        
        /// <summary>
        ///  在制品编号
        ///</summary>
        [SugarColumn(ColumnName = "OrderNo", IsNullable = true)]
        public string OrderNo { get; set; }
        /// <summary>
        ///  需要的编号个数
        ///</summary>
        [SugarColumn(ColumnName = "CodeNum", IsNullable = true)]
        public string CodeNum { get; set; }
        /// <summary>
        /// 产品规格型号
        /// </summary>
        [SugarColumn(ColumnName = "ProductSpec", IsNullable = true)]
        public string ProductSpec { get; set; }

        /// <summary>
        /// 在制品编号
        /// </summary>
        [SugarColumn(ColumnName = "WipNo", IsNullable = true)]
        public string WipNo { get; set; }
    }
}
