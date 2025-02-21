using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 在制品出站，由于有两列，要联表
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_WipOut_{year}{month}{day}")]
    //[SugarIndex("index_RecordWipOut_taskId", nameof(RecordAgvTask.TaskId), OrderByType.Asc)]
    public class RecordWipOut :RecordBase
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
        ///  工序编码
        ///</summary>
        [SugarColumn(ColumnName = "ProcessCode", IsNullable = true)]
        public string ProcessCode { get; set; }
        /// <summary>
        ///  工单编号
        ///</summary>
        [SugarColumn(ColumnName = "OrderNo", IsNullable = true)]
        public string OrderNo { get; set; }
        /// <summary>
        /// 在制品编号
        /// </summary>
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
        [SugarColumn(ColumnName = "EqptNo", IsNullable = true)]
        public string EqptNo { get; set; }

        /// <summary>
        /// 出站时间
        /// </summary>
        [SugarColumn(ColumnName = "EndTime", IsNullable = true)]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 有效工时(秒)
        /// </summary>
        [SugarColumn(ColumnName = "UsedTime", IsNullable = true)]
        public string UsedTime { get; set; }

        /// <summary>
        /// 用户编号
        /// </summary>
        [SugarColumn(ColumnName = "UserId", IsNullable = true)]
        public string UserId { get; set; }

        /// <summary>
        ///  质量状态（0:OK,1:NG,2:可疑）
        ///</summary>
        [SugarColumn(ColumnName = "QaStatus", IsNullable = true)]
        public string QaStatus { get; set; }
        /// <summary>
        /// 质量描述
        /// </summary>
        [SugarColumn(ColumnName = "QaRemark", IsNullable = true)]
        public string QaRemark { get; set; }
        /// <summary>
        /// 载具上装载数量（如：电芯数量）
        /// </summary>
        [SugarColumn(ColumnName = "OnTrayQty", IsNullable = true)]
        public DateTime OnTrayQty { get; set; }
        /// <summary>
        /// 班次人员 (逗号隔开)【员工计件】
        /// </summary>
        [SugarColumn(ColumnName = "ShiftUser", IsNullable = true)]
        public string ShiftUser { get; set; }

        /// <summary>
        /// 班次编码【员工计件】
        /// </summary>
        [SugarColumn(ColumnName = "ShiftCode", IsNullable = true)]
        public string ShiftCode { get; set; }

        /// <summary>
        /// 班次日期【员工计件】
        /// </summary>
        [SugarColumn(ColumnName = "ShiftDate", IsNullable = true)]
        public string ShiftDate { get; set; }

        /// <summary>
        /// 工位检测测试结果数据
        /// </summary>
        [Navigate(NavigateType.OneToMany, nameof(RecordWipOutTestItem.Pid))]//一对多
        public List<RecordWipOutTestItem> RecordWipOutTestItemList{ get; set; }

        /// <summary>
        /// 工位所使用的物料信息
        /// </summary>

        [Navigate(NavigateType.OneToMany, nameof(RecordWipOutUsedMaterial.Pid))]//一对多
        public List<RecordWipOutUsedMaterial> RecordWipOutUsedMaterialList { get; set; }
    }
}
