using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 上传在制品用料数据
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_MaterialData_{year}{month}{day}")]

    public class RecordMaterialData : RecordBase
    {
        /// <summary>
        ///  工位编码
        ///</summary>
        [SugarColumn(ColumnName = "StationCode", IsNullable = true)]
        public string StationCode { get; set; }
        /// <summary>
        ///  工序编码
        ///</summary>
        [SugarColumn(ColumnName = "ProcessCode", IsNullable = true)]
        public string ProcessCode { get; set; }
        /// <summary>
        ///  产线编码
        ///</summary>
        [SugarColumn(ColumnName = "LineCode", IsNullable = true)]
        public string LineCode { get; set; }
        /// <summary>
        ///  在制品编号
        ///</summary>
        [SugarColumn(ColumnName = "WipNo", IsNullable = true)]
        public string WipNo { get; set; }
        /// <summary>
        /// 工单编号
        /// </summary>
        [SugarColumn(ColumnName = "OrderNo", IsNullable = true)]
        public string OrderNo { get; set; }
        /// <summary>
        ///  工步编号
        ///</summary>
        [SugarColumn(ColumnName = "StepNo", IsNullable = true)]
        public string StepNo { get; set; }
        /// <summary>
        /// 物料SN码/批次码
        /// </summary>
        [SugarColumn(ColumnName = "MaterialSn", IsNullable = true)]
        public string MaterialSn { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        [SugarColumn(ColumnName = "MaterialCode", IsNullable = true)]
        public DateTime MaterialCode { get; set; }

        /// <summary>
        /// 物料数量
        /// </summary>
        [SugarColumn(ColumnName = "MaterialQty", IsNullable = true)]
        public string MaterialQty { get; set; }

        /// <summary>
        /// 备注1
        /// </summary>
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

