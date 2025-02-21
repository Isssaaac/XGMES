using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace FNMES.Entity.Param
{
    /// <summary>
    /// 
    ///</summary>
    [SugarTable("Param_PLC_Register")]
    public class ParamPLCRegister : ParamBase
    {
        /// <summary>
        /// PLC名称
        /// </summary>

        [SugarColumn(ColumnName = "PLCName",IsNullable = true)]
        public string PLCName { get; set; }
        /// <summary>
        ///  名称
        ///</summary>
        [SugarColumn(ColumnName = "Name", IsNullable = true)]
        public string Name { get; set; }
        /// <summary>
        ///  寄存器
        ///</summary>
        [SugarColumn(ColumnName = "Register", IsNullable = true)]
        public string Register { get; set; }
        /// <summary>
        ///  长度
        ///</summary>
        [SugarColumn(ColumnName = "Length", IsNullable = true)]
        public string Length { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(ColumnName = "Description", IsNullable = true)]
        public string Description { get; set; }
        /// <summary>
        /// 使能
        /// </summary>
        [SugarColumn(ColumnName = "Enable", IsNullable = true)]
        public string Enable { get; set; }
    }
}
