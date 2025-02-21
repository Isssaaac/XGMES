using System;
using System.Collections.Generic;
using System.Linq;
using FNMES.Entity.DTO.ApiData;
using SqlSugar;

namespace FNMES.Entity.Param
{
    /// <summary>
    /// 工艺路线，AGV专用
    ///</summary>
    [SugarTable("Param_Route")]
    public class ParamRoute : ParamBase
    {
        /// <summary>
        /// 配方名称
        /// </summary>
        [SugarColumn(ColumnName = "RecipeName")]
        public string RecipeName { get; set; }

        /// <summary>
        /// 位置顺序号   从1开始   1为首工位
        /// </summary>
        [SugarColumn(ColumnName = "Step", IsNullable = true)]
        public int Step { get; set; }

        /// <summary>
        /// 工序名称
        /// </summary>
        [SugarColumn(ColumnName = "ProcessName", IsNullable = true)]
        public string ProcessName { get; set; }

        /// <summary>
        /// 工序编码
        /// </summary>
        [SugarColumn(ColumnName = "ProcessCode", IsNullable = true)]
        public string ProcessCode { get; set; }

        /// <summary>
        /// PLC工序编号
        /// </summary>
        [SugarColumn(ColumnName = "ProcessPlcCode", IsNullable = true)]
        public int ProcessPlcCode { get; set; }

        /// <summary>
        /// 工位名称，算工位，agv应该只关心工位
        /// </summary>
        [SugarColumn(ColumnName = "StationName", IsNullable = true)]
        public string StationName { get; set; }

        /// <summary>
        /// 工位编码，算工位
        /// </summary>
        [SugarColumn(ColumnName = "StationCode", IsNullable = true)]
        public string StationCode { get; set; }

        /// <summary>
        /// 区域或者是站点，Region：区域，EndPoint：终点
        /// </summary>
        [SugarColumn(ColumnName = "StationType", IsNullable = true)]
        public string StationType { get; set; }

        /// <summary>
        /// 物理位置唯一码
        /// </summary>
        [SugarColumn(ColumnName = "PositionCode", IsNullable = true)]
        public string PositionCode { get; set; }

        /// <summary>
        /// 寄存器起始名称
        /// </summary>
        [SugarColumn(ColumnName = "RegisterName", IsNullable = true)]
        public string RegisterName { get; set; }

        /// <summary>
        /// 光栅编号(入口和出口名字规则要进行区分),可以用_in和_out
        /// </summary>
        [SugarColumn(ColumnName = "CurtainCode", IsNullable = true)]
        public string CurtainCode { get; set; }

        /// <summary>
        /// 光栅超时退出查询
        /// </summary>
        [SugarColumn(ColumnName = "CurtainTimeOut", IsNullable = true)]
        public string CurtainTimeOut { get; set; }

        /// <summary>
        /// NG工位编码
        /// </summary>
        [SugarColumn(ColumnName = "NgStationCode", IsNullable = true)]
        public string NgStationCode { get; set; }
        /// <summary>
        /// 后续可能用来屏蔽
        /// </summary>
        [SugarColumn(ColumnName = "Status", IsNullable = true)]
        public string Status { get; set; }

        #region
        ///// <summary>
        ///// PLC请求上料握手
        ///// </summary>
        //[SugarColumn(ColumnName = "PLCAskWipInHand", IsNullable = true)]
        //public string PLCAskWipHand { get; set; }

        ///// <summary>
        ///// PLC请求上料BUSY
        ///// </summary>
        //[SugarColumn(ColumnName = "PLCAskWipInBusy", IsNullable = true)]
        //public string PLCAskWipBusy { get; set; }

        ///// <summary>
        ///// PLC请求岀料握手
        ///// </summary>
        //[SugarColumn(ColumnName = "PLCAskWipOutHand", IsNullable = true)]
        //public string PLCAskWipOutHand { get; set; }

        ///// <summary>
        ///// PLC请求出料BUSY
        ///// </summary>
        //[SugarColumn(ColumnName = "PLCAskWipOutBusy", IsNullable = true)]
        //public string PLCAskWipOutBusy { get; set; }

        ///// <summary>
        ///// PLC允许进入
        ///// </summary>
        //[SugarColumn(ColumnName = "PLCAllowEnter", IsNullable = true)]
        //public string PLCAllowEnter { get; set; }

        ///// <summary>
        ///// PLC允许出去
        ///// </summary>
        //[SugarColumn(ColumnName = "PLCAllowLeave", IsNullable = true)]
        //public string PLCAllowLeave { get; set; }

        ///// <summary>
        ///// Agv请求进入(光栅)
        ///// </summary>
        //[SugarColumn(ColumnName = "AgvAskEnter", IsNullable = true)]
        //public string AgvAskEnter { get; set; }

        ///// <summary>
        ///// Agv请求出去(光栅)
        ///// </summary>
        //[SugarColumn(ColumnName = "AgvAskLeave", IsNullable = true)]
        //public string AgvAskLeave { get; set; }

        ///// <summary>
        ///// Agv已进入(光栅)
        ///// </summary>
        //[SugarColumn(ColumnName = "AgvIsEntered", IsNullable = true)]
        //public string AgvEntered { get; set; }

        ///// <summary>
        ///// Agv已出去(光栅)
        ///// </summary>
        //[SugarColumn(ColumnName = "AgvIsLeft", IsNullable = true)]
        //public string AgvIsLeft { get; set; }

        ///// <summary>
        ///// Agv上料完成
        ///// </summary>
        //[SugarColumn(ColumnName = "AgvWipInDone", IsNullable = true)]
        //public string AgvWipInDone { get; set; }

        ///// <summary>
        ///// Agv出料完成
        ///// </summary>
        //[SugarColumn(ColumnName = "AgvWipOutDone", IsNullable = true)]
        //public string AgvWipOutDone { get; set; }
        #endregion
    }
}
