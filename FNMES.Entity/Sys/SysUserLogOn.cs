using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Sys
{
    /// <summary>
    /// 
    ///</summary>
    [SugarTable("Sys_UserLogOn")]
    public class SysUserLogOn
    {
        /// <summary>
        ///  
        ///</summary>
        [Newtonsoft.Json.JsonConverter(typeof(ValueToStringConverter))]
        [SugarColumn(ColumnName="id" ,IsPrimaryKey = true   )]
         public long Id { get; set; }
        /// <summary>
        ///  
        ///</summary>
        [Newtonsoft.Json.JsonConverter(typeof(ValueToStringConverter))]
        [SugarColumn(ColumnName="userId"    )]
         public long UserId { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName="password", IsNullable = true)]
         public string Password { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName="secretKey", IsNullable = true)]
         public string SecretKey { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName="prevVisitTime", IsNullable = true)]
         public DateTime? PrevVisitTime { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName="lastVisitTime", IsNullable = true)]
         public DateTime? LastVisitTime { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName="changePwdTime", IsNullable = true)]
         public DateTime? ChangePwdTime { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName="loginCount", IsNullable = true)]
         public int? LoginCount { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName="allowMultiUserOnline", IsNullable = true)]
         public string AllowMultiUserOnline { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName="isOnLine", IsNullable = true)]
         public string IsOnLine { get; set; }
        /// <summary>
        ///  
        ///</summary>
         [SugarColumn(ColumnName="theme", IsNullable = true)]
         public string Theme { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(ValueToStringConverter))]
        [SugarColumn(ColumnName = "modifyUser", IsNullable = true)]
        public long ModifyUserId { get; set; }
        /// <summary>
        /// 修改时间 
        ///</summary>
        [SugarColumn(ColumnName = "modifyTime", IsNullable = true)]
        public DateTime? ModifyTime { get; set; }
    }
}
