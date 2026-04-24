using SqlSugar;
using System;
using System.Collections.Generic;
using FNMES.Utility.Core;
using FNMES.WebUI.Logic.Base;
using FNMES.Entity.Param;
using FNMES.Entity.Record;
using System.Linq;
using ServiceStack;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using FNMES.Entity.DTO.ApiData;
using FNMES.Utility.ResponseModels;
using FNMES.Utility.Network;
using FNMES.WebUI.API;



namespace FNMES.WebUI.Logic.Param
{
    public class ParamKeyLogic : BaseLogic
    {
        /// <summary>
        /// 获取最新的Key值
        /// </summary>
        public string GetLatestParamKeyOrDefault()
        {
            var db = GetInstance();
            try
            {
                
                var key = db.Queryable<ParamKey>()
                   .OrderBy(p => p.CreateTime, OrderByType.Desc)
                   .Select(p => p.Key)
                   .First();

                return key;
            }
            catch (Exception ex)
            {
                Logger.ErrorInfo($"获取Param_Key失败: {ex.Message}");
                return "";
            }
        }

    }
}
