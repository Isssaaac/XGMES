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
    [SugarTable("AGVRaster")]

    //[SplitTable(SplitType.Month)]
    //[SugarTable("AGVRaster_{year}{month}{day}")]
    //[SugarIndex("index_AGVRaster_TaskId", nameof(RecordAGVraster.任务ID), OrderByType.Asc)]
    public class RecordAGVraster
    {
        /// <summary>
        ///  任务ID
        ///</summary>
        [SugarColumn(ColumnName = "任务ID", IsNullable = true)]
        public string 任务ID { get; set; }
        /// <summary>
        ///  光栅PLC名称
        ///</summary>
        [SugarColumn(ColumnName = "光栅PLC名称", IsNullable = true)]
        public string 光栅PLC名称 { get; set; }

        /// <summary>
        ///  光栅AGV名称
        ///</summary>
        [SugarColumn(ColumnName = "光栅AGV名称", IsNullable = true)]
        public string 光栅AGV名称 { get; set; }
        /// <summary>
        ///  有效
        ///</summary>
        [SugarColumn(ColumnName = "有效", IsNullable = true)]
        public string 有效 { get; set; }

        //[SplitField]
        [SugarColumn(ColumnName = "CreateTime", IsNullable = true)]
        public DateTime CreateTime { get; set; }
    }
}
