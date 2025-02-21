using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FNMES.Entity.Sys
{
    [SugarTable("Sys_PLC")]
    public class SysPLC 
    {
        [Newtonsoft.Json.JsonConverter(typeof(ValueToStringConverter))]
        [SugarColumn(ColumnName = "id", IsPrimaryKey = true)]
        public long Id { get; set; }

        [SugarColumn(ColumnName = "Name")]
        public string Name { get; set; }

        [SugarColumn(ColumnName = "Code")]
        public string Code { get; set; }

        [SugarColumn(ColumnName = "Type")]
        public string Type { get; set; }

        [SugarColumn(ColumnName = "Para")]
        public string Para { get; set; }

        [SugarColumn(ColumnName = "Status")]
        public string Status { get; set; }
    }
}