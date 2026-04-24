using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FNMES.Entity.Param
{
    /// <summary>
    /// 工单表
    ///</summary>
    [SugarTable("Param_Key")]

    public class ParamKey : ParamBase
    {
        /// <summary>
        ///  激活码
        ///</summary>
        [SugarColumn(ColumnName = "Key", IsNullable = true)]
        public string Key { get; set; }
        
    }
}
