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
    [SugarTable("Record_WipOut_TestItem_{year}{month}{day}")]
    
    public class RecordWipOutTestItem:RecordBase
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
        ///  测试参数名称
        ///</summary>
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
        ///</summary>
        [SugarColumn(ColumnName = "ItemParamUnit", IsNullable = true)]
        public string ItemParamUnit { get; set; }

        /// <summary>
        /// 测试参数阈值
        /// </summary>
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
        /// 测试程序
        /// </summary>
        [SugarColumn(ColumnName = "ItemAppName", IsNullable = true)]
        public string ItemAppName { get; set; }

        /// <summary>
        ///  测试参数结果判定（OK,NG,Pass）
        ///</summary>
        [SugarColumn(ColumnName = "ItemParamResult", IsNullable = true)]
        public string ItemParamResult { get; set; }

        /// <summary>
        /// 结果描述（如：NG代码）
        /// </summary>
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
        /// 关联半成品编号
        /// </summary>
        [SugarColumn(ColumnName = "ChildWipNo", IsNullable = true)]
        public string ChildWipNo { get; set; }
    }
}
