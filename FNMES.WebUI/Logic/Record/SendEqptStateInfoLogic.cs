using FNMES.Entity.DTO.ApiData;
using FNMES.Entity.Record;
using FNMES.Utility.Core;
using FNMES.WebUI.Logic.Base;
using JinianNet.JNTemplate.Nodes;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace FNMES.WebUI.Logic.Record
{
    public class SendEqptStateInfoLogic : BaseLogic
    {
        public List<RecordEqptStateInfo> GetList(int pageIndex, int pageSize, string keyWord, ref int totalCount, string index)
        {
            Expression<Func<RecordEqptStateInfo, bool>>? epress = !keyWord.IsNullOrEmpty() ? (it => it.EqptReason.Contains(keyWord)) : null;
            var ret = this.GetSplitTableList<RecordEqptStateInfo>(pageIndex, pageSize,ref totalCount, index, epress);
            return ret;
        }
        public int InsertSplitTableList(List<RecordEqptStateInfo> models)
        {
            try
            {
                var db = GetInstance();
                //是否能生效
                foreach (var model in models)
                {
                    model.Id = SnowFlakeSingle.Instance.NextId();
                    model.CreateTime = DateTime.Now;
                }
                var ret = db.Insertable(models).SplitTable().ExecuteCommand();
                return ret;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo($"上传批量数据失败", e);
                return -1;
            }
        }
    }
}
