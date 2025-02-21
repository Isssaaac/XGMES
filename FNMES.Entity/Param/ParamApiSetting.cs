
using SqlSugar;
namespace FNMES.Entity.Param
{
    /// <summary>
    /// 接口设置
    ///</summary>
    [SugarTable("Param_ApiSetting")]
    public class ParamApiSetting:ParamBase
    {
        /// <summary>
        ///  厂级mes启用
        ///</summary>
        [SugarColumn(ColumnName = "FactoryEnable", IsNullable = true)]
        public int FactoryEnable { get; set; }
        /// <summary>
        ///  Agv启用
        ///</summary>
        [SugarColumn(ColumnName= "AgvEnable", IsNullable = true )]
         public int AgvEnable { get; set; }
    }
}
