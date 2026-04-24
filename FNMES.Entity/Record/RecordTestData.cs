using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FNMES.Entity.Record
{
    [SplitTable(SplitType.Season)]
    [SugarTable("Record_TestData_{year}{month}{day}")]
    public class RecordTestData : RecordBase
    {
        [SugarColumn(ColumnName = "productCode", ColumnDataType = "varchar(400)", IsNullable = true)]
        // 内控码
        public string ProductCode { get; set; }
        // 结果
        [SugarColumn(ColumnName = "result", ColumnDataType = "varchar(10)", IsNullable = true)]
        public string Result { get; set; }
        // 数据
        [SugarColumn(ColumnName = "testData", ColumnDataType = StaticConfig.CodeFirst_BigString, IsNullable = true)]
        public string Data { get; set; }
        // 工位号
        [SugarColumn(ColumnName = "StationCode",  IsNullable = true)]
        public string StationCode { get; set; }

    }
}
