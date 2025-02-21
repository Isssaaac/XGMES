using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 实时信息
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_WipRealInfo_{year}{month}{day}")]

    public class RecordWipRealInfo:RecordBase
    {
        /// <summary>
        ///  在制品编号
        ///</summary>
        [SugarColumn(ColumnName = "WipNo", IsNullable = true)]
        public string WipNo { get; set; }
        /// <summary>
        ///  在制品编号【扩展码】
        ///</summary>
        [SugarColumn(ColumnName = "WipNoEx", IsNullable = true)]
        public string WipNoEx { get; set; }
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
        /// 产线编码
        /// </summary>
        [SugarColumn(ColumnName = "LineCode", IsNullable = true)]
        public string LineCode { get; set; }

        /// <summary>
        ///  工单号
        ///</summary>
        [SugarColumn(ColumnName = "OrderNo", IsNullable = true)]
        public string OrderNo { get; set; }

        /// <summary>
        /// 在制品等级
        /// </summary>
        [SugarColumn(ColumnName = "WipGrade", IsNullable = true)]
        public string WipGrade { get; set; }

        /// <summary>
        /// 在制品分档
        /// </summary>
        [SugarColumn(ColumnName = "WipClassify", IsNullable = true)]
        public string WipClassify { get; set; }

        /// <summary>
        /// 在制品质量状态（0:OK,1:NG,2:可疑）
        /// </summary>
        [SugarColumn(ColumnName = "WipQaStatus", IsNullable = true)]
        public int WipQaStatus { get; set; }

        /// <summary>
        /// 在制品所处载具编码
        /// </summary>
        [SugarColumn(ColumnName = "TrayNo", IsNullable = true)]
        public string TrayNo { get; set; }

        /// <summary>
        /// 保留
        /// </summary>
        [SugarColumn(ColumnName = "WipPtX", IsNullable = true)]
        public string WipPtX { get; set; }

        /// <summary>
        /// 在制品位于载具位置X
        /// </summary>
        [SugarColumn(ColumnName = "WipPtY", IsNullable = true)]
        public string WipPtY { get; set; }

        /// <summary>
        /// 在制品位于载具位置Y
        /// </summary>
        [SugarColumn(ColumnName = "WipPtZ", IsNullable = true)]
        public string WipPtZ { get; set; }
    }
}
