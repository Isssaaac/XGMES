using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Param
{
    /// <summary>
    /// 工单表
    ///</summary>
    [SugarTable("Param_Order")]

    public class ParamOrder: ParamBase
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
        [SugarColumn(ColumnName = "ProcessCode", IsNullable = true)]
        public string ProcessCode { get; set; }

        /// <summary>
        ///  工单号
        ///</summary>
        [SugarColumn(ColumnName = "OrderNo", IsNullable = true)]
        public string OrderNo { get; set; }

        /// <summary>
        /// 生产计划号
        /// </summary>
        [SugarColumn(ColumnName = "PlanNo", IsNullable = true)]
        public string PlanNo { get; set; }

        /// <summary>
        ///  计划顺序
        ///</summary>
        [SugarColumn(ColumnName = "ErrorCode", IsNullable = true)]
        public string OrderSort { get; set; }

        /// <summary>
        /// 状态 （已生成：0，已下发：1，已确认：2，已上线：3， 已暂停：4， 已完成：5 已终止：6）
        ///</summary>
        [SugarColumn(ColumnName = "OrderState", IsNullable = true)]
        public string OrderState { get; set; }

        /// <summary>
        /// 状态 （已生成：0，已下发：1，已确认：2，已上线：3， 已暂停：4， 已完成：5 已终止：6）
        ///</summary>
        [SugarColumn(ColumnName = "OrderType", IsNullable = true)]
        public string OrderType { get; set; }

        /// <summary>
        /// 计划数
        ///</summary>
        [SugarColumn(ColumnName = "PlanQty", IsNullable = true)]
        public string PlanQty { get; set; }

        /// <summary>
        /// 完成数
        ///</summary>
        [SugarColumn(ColumnName = "FinishQty", IsNullable = true)]
        public string FinishQty { get; set; }

        /// <summary>
        /// 上线数
        ///</summary>
        [SugarColumn(ColumnName = "OnLineQty", IsNullable = true)]
        public string OnLineQty { get; set; }

        /// <summary>
        /// 产品编号
        ///</summary>
        [SugarColumn(ColumnName = "ProductCode", IsNullable = true)]
        public string ProductCode { get; set; }

        /// <summary>
        /// 产品名称
        ///</summary>
        [SugarColumn(ColumnName = "ProductName", IsNullable = true)]
        public string ProductName { get; set; }

        /// <summary>
        /// 产品规格型号
        ///</summary>
        [SugarColumn(ColumnName = "ProductSpec", IsNullable = true)]
        public string ProductSpec { get; set; }

        /// <summary>
        /// 计划开始时间
        ///</summary>
        [SugarColumn(ColumnName = "PlanTime", IsNullable = true)]
        public DateTime PlanTime { get; set; }

        /// <summary>
        /// 备注
        ///</summary>
        [SugarColumn(ColumnName = "Remark", IsNullable = true)]
        public DateTime Remark { get; set; }


    }
}

