using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Record
{
    /// <summary>
    /// 
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_TranscodeCellCode_{year}{month}{day}")]
    public class RecordTranscodeCellCode:RecordBase
    {
        /// <summary>
        ///  电芯条码
        ///</summary>
        [SugarColumn(ColumnName = "CellCode", ColumnDataType = "varchar(100)", IsNullable = true)]
        public string CellCode { get; set; }

        /// <summary>
        ///  国标码
        ///</summary>
        [SugarColumn(ColumnName = "Transcode", ColumnDataType = "varchar(100)", IsNullable = true)]
        public string Transcode { get; set; }
    }
}
