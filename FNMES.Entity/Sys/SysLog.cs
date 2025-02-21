using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Sys
{
    /// <summary>
    /// 
    ///</summary>
    [SplitTable(SplitType.Month)]
    [SugarTable("Sys_Log_{year}{month}{day}")]
    [SugarIndex("index_SysLog_CreateTime", nameof(SysLog.CreateTime), OrderByType.Asc)]
    public class SysLog
    {
        /// <summary>
        ///  
        ///</summary>
        [Newtonsoft.Json.JsonConverter(typeof(ValueToStringConverter))]
        [SugarColumn(ColumnName= "Id", IsPrimaryKey = true   )]
         public long Id { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName= "Type")]
         public string Type { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName= "ThreadId")]
         public int? ThreadId { get; set; }

        /// <summary>
        ///  
        ///</summary>
        [SugarColumn(ColumnName = "Message", ColumnDataType = StaticConfig.CodeFirst_BigString, IsNullable = true)]
         public string Message { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [SplitField]
        [SugarColumn(ColumnName= "CreateTime")]
         public DateTime? CreateTime { get; set; }
    }
}
