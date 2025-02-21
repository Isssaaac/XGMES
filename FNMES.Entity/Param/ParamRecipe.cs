 using System;
using System.Collections.Generic;
using System.Linq;
using FNMES.Entity.DTO.ApiData;
using SqlSugar;
namespace FNMES.Entity.Param
{
    /// <summary>
    /// 配方
    ///</summary>
    [SugarTable("Param_Recipe")]
    public class ParamRecipe : ParamBase
    {
        /// <summary>
        /// 配方名称
        /// </summary>
        [SugarColumn(ColumnName = "Name")]
        public string Name { get; set; }

        /// <summary>
        /// 配方编码
        ///</summary>
        [SugarColumn(ColumnName = "Encode", IsNullable = true)]
        public string Encode { get; set; }

        /// <summary>
        /// PLC编号)
        ///</summary>
        [SugarColumn(ColumnName = "PlcCode", IsNullable = true)]
        public int PlcCode { get; set; }
    }
}
