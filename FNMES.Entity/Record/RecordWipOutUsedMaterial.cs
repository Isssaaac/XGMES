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
    [SugarTable("Record_WipOut_UsedMaterial_{year}{month}{day}")]

    public class RecordWipOutUsedMaterial:RecordBase
    {
        /// <summary>
        ///  WipOut的Id
        ///</summary>
        [SugarColumn(ColumnName = "Pid", IsNullable = true)]
        public long Pid { get; set; }

        /// <summary>
        ///  产品条码
        ///</summary>
        [SugarColumn(ColumnName = "WipNo", IsNullable = true)]
        public string WipNo { get; set; }

        /// <summary>
        ///  物料SN码/批次码
        ///</summary>
        [SugarColumn(ColumnName = "MaterialSn", IsNullable = true)]
        public string MaterialSn { get; set; }

        /// <summary>
        ///  物料编码
        ///</summary>
        [SugarColumn(ColumnName = "MaterialCode", IsNullable = true)]
        public string MaterialCode { get; set; }

        /// <summary>
        /// 物料数量
        /// </summary>
        [SugarColumn(ColumnName = "MaterialQty", IsNullable = true)]
        public string MaterialQty { get; set; }

        /// <summary>
        ///  备注1
        ///</summary>
        [SugarColumn(ColumnName = "Remark1", IsNullable = true)]
        public string Remark1 { get; set; }

        /// <summary>
        /// 备注2
        /// </summary>
        [SugarColumn(ColumnName = "Remark2", IsNullable = true)]
        public string Remark2 { get; set; }

        /// <summary>
        /// 备注3
        /// </summary>
        [SugarColumn(ColumnName = "Remark3", IsNullable = true)]
        public string Remark3 { get; set; }
    }
}
