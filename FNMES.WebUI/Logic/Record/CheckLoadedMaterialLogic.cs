using FNMES.Entity.DTO.ApiData;
using FNMES.Entity.Record;
using FNMES.Utility.Core;
using FNMES.WebUI.Logic.Base;
using JinianNet.JNTemplate.Nodes;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Relational;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;


namespace FNMES.WebUI.Logic.Record
{
    public class CheckLoadedMaterialLogic : BaseLogic
    {
        public List<RecordLoadedMaterial> GetList(int pageIndex, int pageSize, string keyWord, ref int totalCount, string index)
        {
            Expression<Func<RecordLoadedMaterial, bool>>? epress = !keyWord.IsNullOrEmpty() ? (it => it.ProcessCode.Contains(keyWord)) : null;
            var ret = this.GetSplitTableList<RecordLoadedMaterial>(pageIndex, pageSize, ref totalCount, index, epress);
            return ret;
        }
    }
}
