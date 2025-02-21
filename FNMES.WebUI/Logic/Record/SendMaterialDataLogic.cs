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
    public class SendMaterialDataLogic : BaseLogic
    {
        public List<RecordMaterialData> GetList(int pageIndex, int pageSize, string keyWord, ref int totalCount, string index)
        {
            Expression<Func<RecordMaterialData, bool>>? epress = !keyWord.IsNullOrEmpty()? (it => it.StationCode.Contains(keyWord)) : null;
            var ret = this.GetSplitTableList<RecordMaterialData>(pageIndex, pageSize, ref totalCount, index, epress);
            return ret;
        }
    }
}
