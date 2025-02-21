using FNMES.Entity.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using FNMES.Entity.DTO.ApiData;
using FNMES.WebUI.Logic.Base;

namespace FNMES.WebUI.Logic.Param
{
    public class ParamRecipeLogic : BaseLogic
    {
        public bool GetPlcCodeByRecipeName(string recipeName , out int plcCode)
        {
            try
            {
                var db = GetInstance();
                plcCode = db.Queryable<ParamRecipe>().Where(it => it.Name == recipeName).First().PlcCode;
                return true;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询异常", e);
                plcCode = -1;
                return false;
            }
        }
    }
}
