using SqlSugar;
using System;
using FNMES.WebUI.Logic.Base;
using FNMES.Entity.Param;
using System.Drawing.Printing;
using System.Collections.Generic;
using System.Linq.Expressions;
using FNMES.Utility.Core;

namespace FNMES.WebUI.Logic.Param
{
    public class ParamRouteLogic : BaseLogic
    {

        /// <summary>
        /// 更新PLC参数
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Update(ParamRoute route)
        {
            try
            {
                var db = GetInstance();
                return db.Updateable<ParamRoute>(route).ExecuteCommand();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("更新信息出错", e);
                return 0;
            }
        }

        /// <summary>
        /// 更新PLC参数
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Delete(string primaryKey)
        {
            try
            {
                var db = GetInstance();
                db.Deleteable<ParamRoute>().Where(it => it.Id == long.Parse(primaryKey)).ExecuteCommand();
                return 1;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("删除出错", e);
                return 0;
            }
        }

        /// <summary>
        /// 通过ID获取
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public ParamRoute GetByID(string primaryKey)
        {
            try
            {
                var db = GetInstance();
                return db.Queryable<ParamRoute>().Where(it => it.Id == long.Parse(primaryKey)).First();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询异常", e);
                return null; 
            }
        }

        public bool GetPlcCodeByProcessCode(string processCode,out int plcCode)
        {
            try
            {
                var db = GetInstance();
                plcCode = db.Queryable<ParamRoute>().Where(it => it.ProcessCode == processCode).First().ProcessPlcCode;
                return true;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询异常", e);
                plcCode = -1;
                return false;
            }
        }

        public List<ParamRoute> GetList(int pageIndex, int pageSize, string keyWord, ref int totalCount, string index,string recipeName)
        {
            try
            {
                var db = GetInstance();
                ISugarQueryable<ParamRoute> queryable = db.MasterQueryable<ParamRoute>();
                queryable.Where(it=>it.RecipeName.Contains(recipeName));
                if (!keyWord.IsNullOrEmpty())
                {
                    queryable = queryable.Where(it => it.RecipeName.Contains(keyWord) || it.StationName.Contains(keyWord));
                }
                if (index == "1")//正序   
                {
                    queryable = queryable.OrderBy(it => it.Step);
                }
                else if (index == "2")//倒序   
                {
                    queryable = queryable.OrderByDescending(it => it.Step);
                }
                return queryable.ToPageList(pageIndex, pageSize, ref totalCount);
            }
            catch (Exception E)
            {
                Logger.ErrorInfo(E.Message);
                return null;
            }
        }
    }
}
