using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 上传在制品结果数据
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_ResultData_{year}{month}{day}")]

    public class RecordResultData :RecordBase
    {
        /// <summary>
        ///  工位编码
        ///</summary>
        [SugarColumn(ColumnName = "StationCode", IsNullable = true)]
        public string StationCode { get; set; }
        /// <summary>
        ///  产线编码
        ///</summary>
        [SugarColumn(ColumnName = "ProcessCode", IsNullable = true)]
        public string ProcessCode { get; set; }
        /// <summary>
        ///  设备编码
        ///</summary>
        [SugarColumn(ColumnName = "LineCode", IsNullable = true)]
        public string LineCode { get; set; }

        /// <summary>
        ///  在制品编号
        ///</summary>
        [SugarColumn(ColumnName = "WipNo", IsNullable = true)]
        public DateTime WipNo { get; set; }

        /// <summary>
        /// 工单编号
        /// </summary>
        [SugarColumn(ColumnName = "OrderNo", IsNullable = true)]
        public string OrderNo { get; set; }

        /// <summary>
        /// 测试名称
        /// </summary>
        [SugarColumn(ColumnName = "ItemName", IsNullable = true)]
        public string ItemName { get; set; }
        /// <summary>
        ///  测试参数名称
        ///</summary>
        [SugarColumn(ColumnName = "ItemParamName", IsNullable = true)]
        public string ItemParamName { get; set; }
        /// <summary>
        /// 测试参数值
        /// </summary>
        [SugarColumn(ColumnName = "ItemParamValue", IsNullable = true)]
        public string ItemParamValue { get; set; }

        /// <summary>
        /// 测试参数值单位
        /// </summary>
        [SugarColumn(ColumnName = "ItemParamUnit", IsNullable = true)]
        public string ItemParamUnit { get; set; }
        /// <summary>
        ///  测试参数阈值
        ///</summary>
        [SugarColumn(ColumnName = "ItemParamLimt", IsNullable = true)]
        public string ItemParamLimt { get; set; }
        /// <summary>
        /// 测试时间
        /// </summary>
        [SugarColumn(ColumnName = "ItemParamTime", IsNullable = true)]
        public DateTime ItemParamTime { get; set; }

        /// <summary>
        /// 测试条件
        /// </summary>
        [SugarColumn(ColumnName = "ItemParamCond", IsNullable = true)]
        public string ItemParamCond { get; set; }
        /// <summary>
        ///  测试程序
        ///</summary>
        [SugarColumn(ColumnName = "ItemAppName", IsNullable = true)]
        public string ItemAppName { get; set; }
        /// <summary>
        /// 测试参数结果判定
        /// </summary>
        [SugarColumn(ColumnName = "ItemParamResult", IsNullable = true)]
        public DateTime ItemParamResult { get; set; }

        /// <summary>
        ///  结果描述
        ///</summary>
        [SugarColumn(ColumnName = "ItemParamResultDesc", IsNullable = true)]
        public string ItemParamResultDesc { get; set; }
        /// <summary>
        /// 测试参数阈值下限（数值类型）
        /// </summary>
        [SugarColumn(ColumnName = "ItemParamLimtDown", IsNullable = true)]
        public DateTime ItemParamLimtDown { get; set; }

        /// <summary>
        /// 测试参数阈值上限（数值类型）
        /// </summary>
        [SugarColumn(ColumnName = "ItemParamLimtUp", IsNullable = true)]
        public string ItemParamLimtUp { get; set; }
        /// <summary>
        ///  关联半成品编号
        ///</summary>
        [SugarColumn(ColumnName = "ChildWipNo", IsNullable = true)]
        public string ChildWipNo { get; set; }
    }
}
