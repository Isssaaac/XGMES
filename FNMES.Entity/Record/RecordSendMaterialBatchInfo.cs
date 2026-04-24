using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 上传最新批次物料信息
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_SendMaterialBatchInfo_{year}{month}{day}")]
    //[SugarIndex("index_RecordWipOut_taskId", nameof(RecordAgvTask.TaskId), OrderByType.Asc)]
    public class RecordSendMaterialBatchInfo : RecordBase
    {
        /// <summary>
        ///  产线编码
        ///</summary>
        [SugarColumn(ColumnName = "LineCode", IsNullable = true)]
        public string LineCode { get; set; }

        /// <summary>
        ///  工位编码
        ///</summary>
        [SugarColumn(ColumnName = "StationCode", IsNullable = true)]
        public string StationCode { get; set; }

        /// <summary>
        ///  物料名称
        ///</summary>
        [SugarColumn(ColumnName = "MMaterialName", IsNullable = true)]
        public string MMaterialName { get; set; }

        /// <summary>
        ///  物料SN码
        ///</summary>
        [SugarColumn(ColumnName = "MMaterialSn", IsNullable = true)]
        public string MMaterialSn { get; set; }

        /// <summary>
        ///  物料编码
        ///</summary>
        [SugarColumn(ColumnName = "MMaterialCode", IsNullable = true)]
        public string MMaterialCode { get; set; }

        /// <summary>
        ///  工序编码
        ///</summary>
        [SugarColumn(ColumnName = "ProcessCode", IsNullable = true)]
        public string ProcessCode { get; set; }

        /// <summary>
        ///  物料单位
        ///</summary>
        [SugarColumn(ColumnName = "MMaterialUnit", IsNullable = true)]
        public string MMaterialUnit { get; set; }

        /// <summary>
        ///   物料追溯类型(固定值为1)
        ///</summary>
        [SugarColumn(ColumnName = "MMaterialTraceType", IsNullable = true)]
        public string MMaterialTraceType { get; set; }






    }
}
