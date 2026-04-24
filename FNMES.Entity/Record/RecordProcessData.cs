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
    [SugarTable("Record_ProcessData_{year}{month}{day}")]

    public class RecordProcessData : RecordBase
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
        /// 过程数据类型（例如：扭矩数据 njsj， 气密数据 qmsj）
        /// </summary>
        [SugarColumn(ColumnName = "ConType", IsNullable = true)]
        public string ConType { get; set; }

        /// <summary>
        /// 参数【字段名】
        /// </summary>
        [SugarColumn(ColumnName = "ParamNames", ColumnDataType = StaticConfig.CodeFirst_BigString, IsNullable = true)]
        public string ParamNames { get; set; }

        /// <summary>
        /// 参数【字段值】二维列表
        /// </summary>
        [SugarColumn(ColumnName = "ParamDatas", ColumnDataType = StaticConfig.CodeFirst_BigString, IsNullable = true)]
        public string ParamDatas { get; set; }  
    }
}


