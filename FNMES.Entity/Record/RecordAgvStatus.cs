using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;
namespace FNMES.Entity.Record
{
    [Table("AGV任务状态表")]  // 映射到数据库中的AGV状态表
    public class RecordAgvStatus
    {
        public string 任务号 { get; set; }
        public string 托盘码 { get; set; }
        public string PACK码1 { get; set; }
        public string PACK码2 { get; set; }
        public string 起点位置编码 { get; set; }
        public string 起点位置名称 { get; set; }
        public string 起点工序 { get; set; }
        public string 终点位置编码 { get; set; }
        public string 终点位置名称 { get; set; }
        public string 终点工序 { get; set; }
        public string 任务状态0 { get; set; }
        public string 任务状态1 { get; set; }
        public string 任务状态3 { get; set; }
        public string 任务状态9 { get; set; }
        public string 备用1 { get; set; }
        public string 备用2 { get; set; }
        public string 备用3 { get; set; }
        public string 备用4 { get; set; }
        public string 备用5 { get; set; }
        public string 备用6 { get; set; }
        public string 备用7 { get; set; }
        public string 备用8 { get; set; }
        public DateTime 任务发起时间 { get; set; }
    }
}
