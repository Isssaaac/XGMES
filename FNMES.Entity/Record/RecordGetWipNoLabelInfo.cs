using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FNMES.Entity.Record
{
    /// <summary>
    /// 获取包体标签信息
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_GetWipNoLabelInfo_{year}{month}{day}")]
    //[SugarIndex("index_RecordWipOut_taskId", nameof(RecordAgvTask.TaskId), OrderByType.Asc)]
    public class RecordGetWipNoLabelInfo : RecordBase
    {
        /// <summary>
        ///  工单号
        ///</summary>
        [SugarColumn(ColumnName = "IdOrderNo", IsNullable = true)]
        public string Id { get; set; }

        /// <summary>
        ///  产线编码
        ///</summary>
        [SugarColumn(ColumnName = "LineCode", IsNullable = true)]
        public string LineCode { get; set; }

        /// <summary>
        ///  MES序列号
        ///</summary>
        [SugarColumn(ColumnName = "meswipno", IsNullable = true)]
        public string meswipno { get; set; }

        /// <summary>
        ///  sap序列号
        ///</summary>
        [SugarColumn(ColumnName = "sapwipno", IsNullable = true)]
        public string sapwipno { get; set; }

        /// <summary>
        ///  订单号
        ///</summary>
        [SugarColumn(ColumnName = "OrderNo", IsNullable = true)]
        public string OrderNo { get; set; }

        /// <summary>
        ///  工序编码
        ///</summary>
        [SugarColumn(ColumnName = "ProcessCode", IsNullable = true)]
        public string ProcessCode { get; set; }

        /// <summary>
        ///  产品编号
        ///</summary>
        [SugarColumn(ColumnName = "productcode", IsNullable = true)]
        public string productcode { get; set; }

        /// <summary>
        ///   装配物料号
        ///</summary>
        [SugarColumn(ColumnName = "materialcode", IsNullable = true)]
        public decimal materialcode { get; set; }

        /// <summary>
        ///   物料描述
        ///</summary>
        [SugarColumn(ColumnName = "materialname", IsNullable = true)]
        public decimal materialname { get; set; }

        /// <summary>
        ///   图号
        ///</summary>
        [SugarColumn(ColumnName = "DrawNo", IsNullable = true)]
        public decimal DrawNo { get; set; }

        /// <summary>
        ///   创建人
        ///</summary>
        [SugarColumn(ColumnName = "Creator", IsNullable = true)]
        public string Creator { get; set; }

        /// <summary>
        ///   创建时间
        ///</summary>
        [SugarColumn(ColumnName = "CreateDate", IsNullable = true)]
        public DateTime CreateDate { get; set; }

        /// <summary>
        ///   修改人
        ///</summary>
        [SugarColumn(ColumnName = "Modifier", IsNullable = true)]
        public string Modifier { get; set; }

        /// <summary>
        ///   修改时间
        ///</summary>
        [SugarColumn(ColumnName = "ModifyDate", IsNullable = true)]
        public DateTime ModifyDate { get; set; }






    }
}
