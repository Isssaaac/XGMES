using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 在制品上料验证，两份表并作一份
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_LoadedMaterial_{year}{month}{day}")]

    public class RecordLoadedMaterial : RecordBase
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
        /// 工单号
        /// </summary>
        [SugarColumn(ColumnName = "OrderNo", IsNullable = true)]
        public string OrderNo { get; set; }
        /// <summary>
        ///  产品规格型号
        ///</summary>
        [SugarColumn(ColumnName = "ProductSpec", IsNullable = true)]
        public string ProductSpec { get; set; }
        /// <summary>
        /// 工步编号
        /// </summary>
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
        public string MaterialCode { get; set; }

        /// <summary>
        /// 验证是否成功
        /// </summary>
        [SugarColumn(ColumnName = "IsOk", IsNullable = true)]
        public string IsOk { get; set; }
        /// <summary>
        /// 验证描述代码（见右侧对照表）
        /// </summary>
        [SugarColumn(ColumnName = "MsgCode", IsNullable = true)]
        public string MsgCode { get; set; }

        /// <summary>
        /// 验证描述
        /// </summary>
        [SugarColumn(ColumnName = "MsgDesc", IsNullable = true)]
        public string MsgDesc { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        [SugarColumn(ColumnName = "MaterialName", IsNullable = true)]
        public string MaterialName { get; set; }

        /// <summary>
        /// 线边库存数量
        /// </summary>
        [SugarColumn(ColumnName = "MaterialQty", IsNullable = true)]
        public string MaterialQty { get; set; }

        /// <summary>
        /// 物料类别（Y:原料，C:电芯，M:模组，P:PACK）
        /// </summary>
        [SugarColumn(ColumnName = "MaterialType", IsNullable = true)]
        public string MaterialType { get; set; }
        /// <summary>
        /// 追溯方式（0：精确件，1：批次件，2：标准件）
        /// </summary>
        [SugarColumn(ColumnName = "TraceType", IsNullable = true)]
        public string TraceType { get; set; }
    }
}

