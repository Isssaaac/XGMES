using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace FNMES.Entity.Record
{
    /// <summary>
    /// 
    ///</summary>
    [SugarTable("AGVRaster_cache")]
    public class RecordAGVraster_cache
    {
        

        /// <summary>
        ///  光栅AGV集合
        ///</summary>
        [SugarColumn(ColumnName = "光栅AGV名称集合", ColumnDataType = "varchar(MAX)", IsNullable = true)]
        public string 光栅AGV名称集合 { get; set; }

        
        [SugarColumn(ColumnName = "CreateTime", IsNullable = true)]
        public DateTime CreateTime { get; set; }
    }
}
