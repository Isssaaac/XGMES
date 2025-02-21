using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FNMES.Entity.Record
{
    [SplitTable(SplitType.Month)]
    [SugarTable("Record_Api_{year}{month}{day}")]
    public class RecordApi : RecordBase
    {
        /// <summary>
        /// Url
        ///</summary>
        [SugarColumn(ColumnName = "url", ColumnDataType = "varchar(100)", IsNullable = true)]
        public string Url { get; set; }
        /// <summary>
        /// 请求体
        /// </summary>
      
        [SugarColumn(ColumnName = "requestBody", ColumnDataType = StaticConfig.CodeFirst_BigString, IsNullable = true)]
        public string RequestBody { get; set; }
        /// <summary>
        /// 响应体
        /// </summary>

        [SugarColumn(ColumnName = "responseBody", ColumnDataType = StaticConfig.CodeFirst_BigString, IsNullable = true)]
        public string ResponseBody { get; set; }
        /// <summary>
        /// 耗时
        /// </summary>
        [SugarColumn(ColumnName = "elapsed")]
        public int Elapsed { get; set; }
    }
}
