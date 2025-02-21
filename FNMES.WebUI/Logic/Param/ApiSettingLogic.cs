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
    public class ApiSettingLogic : BaseLogic
    {
        ParamApiSetting paramApiSetting = new ParamApiSetting();
        //是否启用Agv
        public int GetEnable(out bool agvEnable,out bool mesEnable)
        {
            try
            {
                //等于1的时候，说明启用，其余值都是不启用
                var apiSettingRow = GetTableList<ParamApiSetting>().FirstOrDefault();
                if (!apiSettingRow.IsNullOrEmpty())
                {
                    agvEnable = apiSettingRow.AgvEnable == 1;
                    mesEnable = apiSettingRow.FactoryEnable == 1;
                    return 1;
                }
                else
                {
                    agvEnable = false;
                    mesEnable = false;
                    return 0;
                }
            }
            catch (Exception E)
            {
                Logger.ErrorInfo(E.Message);
                agvEnable = false;
                mesEnable = false;
                return 0;
            }
        }
    }
}
