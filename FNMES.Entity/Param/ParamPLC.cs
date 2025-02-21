using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Param
{
    /// <summary>
    /// 
    ///</summary>
    [SugarTable("Param_PLC")]
    public class ParamPLC :ParamBase
    {
        
        /// <summary>
        ///  名称
        ///</summary>
        [SugarColumn(ColumnName = "Name", IsNullable = true)]
        public string Name { get; set; }
        /// <summary>
        ///  IP地址
        ///</summary>
        [SugarColumn(ColumnName = "IP", IsNullable = true)]
        public string IP { get; set; }
        /// <summary>
        ///  端口
        ///</summary>
        [SugarColumn(ColumnName = "Port", IsNullable = true)]
        public string Port { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        [SugarColumn(ColumnName = "Status", IsNullable = true)]
        public string Status { get; set; }
        /// <summary>
        /// 使能
        /// </summary>
        [SugarColumn(ColumnName = "Enable", IsNullable = true)]
        public string Enable { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is ParamPLC paramPLC)
            {
                return paramPLC.IP == IP && paramPLC.Port == Port && paramPLC.Name == Name;
            }
            return false;
        }
    }
}
