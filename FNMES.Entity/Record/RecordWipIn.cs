using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 进站
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_WipIn_{year}{month}{day}")]
    public class RecordWipIn : RecordBase
    {
        /// <summary>
        ///  工位编码
        ///</summary>
        [SugarColumn(ColumnName = "stationCode", IsNullable = true)]
        public string StationCode { get; set; }
        /// <summary>
        ///  产线编码
        ///</summary>
        [SugarColumn(ColumnName = "lineCode", IsNullable = true)]
        public string LineCode { get; set; }
        /// <summary>
        ///  工序编码
        ///</summary>
        [SugarColumn(ColumnName = "ProcessCode", IsNullable = true)]
        public string ProcessCode { get; set; }
        /// <summary>
        ///  在制品编号
        ///</summary>
        [SugarColumn(ColumnName = "WipNo", IsNullable = true)]
        public string WipNo { get; set; }
        /// <summary>
        ///  载具编码
        ///</summary>
        [SugarColumn(ColumnName = "TrayNo", IsNullable = true)]
        public string TrayNo { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [SugarColumn(ColumnName = "eqptNo", IsNullable = true)]
        public string EqptNo { get; set; }
        /// <summary>
        /// 进站时间
        /// </summary>
        [SugarColumn(ColumnName = "StartTime", IsNullable = true)]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 用户编号
        /// </summary>
        [SugarColumn(ColumnName = "UserId", IsNullable = true)]
        public string UserId { get; set; }

        /// <summary>
        /// 工单号
        /// </summary>
        [SugarColumn(ColumnName = "OrderNo", IsNullable = true)]
        public string OrderNo { get; set; }

        /// <summary>
        /// 载具上装载数量
        /// </summary>
        [SugarColumn(ColumnName = "OnTrayQty", IsNullable = true)]
        public string OnTrayQty { get; set; }

        /// <summary>
        /// 调试标识(可重复进站)
        /// </summary>
        [SugarColumn(ColumnName = "IsDebug", IsNullable = true)]
        public string IsDebug { get; set; }

        /// <summary>
        /// 调试标识(可重复进站)
        /// </summary>
        [SugarColumn(ColumnName = "ProductSpec", IsNullable = true)]
        public string ProductSpec { get; set; }

        /// <summary>
        /// 状态 
        /// </summary>
        [SugarColumn(ColumnName = "OrderState", IsNullable = true)]
        public string OrderState { get; set; }

        /// <summary>
        /// 工单类型 0 增补单，1 试验单
        /// </summary>
        [SugarColumn(ColumnName = "OrderType", IsNullable = true)]
        public string OrderType { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        [SugarColumn(ColumnName = "ProductName", IsNullable = true)]
        public string ProductName { get; set; }

        /// <summary>
        /// 在制品编号
        /// </summary>
        [SugarColumn(ColumnName = "WipNoEx", IsNullable = true)]
        public string WipNoEx { get; set; }

        /// <summary>
        /// 载具绑定的在制品编号列表
        /// </summary>
        [SugarColumn(ColumnName = "OnTrayWips", IsNullable = true)]
        public string OnTrayWips { get; set; }

        /// <summary>
        /// 上位机操作码
        /// </summary>
        [SugarColumn(ColumnName = "OpActionCode", IsNullable = true)]
        public string OpActionCode { get; set; }

        /// <summary>
        /// 项目交互特殊标志
        /// </summary>
        [SugarColumn(ColumnName = "OpMark", IsNullable = true)]
        public string OpMark { get; set; }

        /// <summary>
        /// pack包类型
        /// </summary>
        [SugarColumn(ColumnName = "WipNoType", IsNullable = true)]
        public string WipNoType { get; set; }
    }
}
