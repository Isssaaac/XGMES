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
    public class SendEqptErrorInfoLogic : BaseLogic
    {
        public List<RecordEqptErrorInfo> GetList(int pageIndex, int pageSize, string keyWord, ref int totalCount, string index)
        {
            Expression<Func<RecordEqptErrorInfo, bool>>? epress = !keyWord.IsNullOrEmpty()? (it => it.ErrorDesc.Contains(keyWord)) : null;
            var ret = this.GetSplitTableList<RecordEqptErrorInfo>(pageIndex, pageSize,  ref totalCount, index, epress);
            return ret;
        }
    }
}
