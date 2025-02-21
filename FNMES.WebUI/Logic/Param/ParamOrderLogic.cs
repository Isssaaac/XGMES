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
    public class ParamOrderLogic : BaseLogic
    {
        //工单相关全部走主库
        public int Insert(ParamOrder model)
        {
            try
            {
                var db = GetInstance();
                model.Id = SnowFlakeSingle.Instance.NextId();
                return db.Insertable<ParamOrder>(model).ExecuteCommand();
            }
            catch (Exception E)
            {
                Logger.ErrorInfo(E.Message);
                return 0;
            }
        }

        public ParamOrder Get(long primaryKey, string configId)
        {
            try
            {
                var db = GetInstance(configId);
               // db.CodeFirst.InitTables(typeof(ParamAlternativePartItem));
                ParamOrder order = db.MasterQueryable<ParamOrder>().Where(it => it.Id == primaryKey).First();
                return order;
            }
            catch (Exception E)
            {
                Logger.ErrorInfo(E.Message);
                return null;
            }

        }

        public ParamOrder GetSelected()
        {
            try
            {
                var db = GetInstance();
                ParamOrder order = db.MasterQueryable<ParamOrder>().Where(it => it.OrderState == "1").First();
                return order;
            }
            catch (Exception E)
            {
                Logger.ErrorInfo(E.Message);
                return new ParamOrder();
            }

        }

        /// <summary>
        /// 获得列表分页
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="keyWord"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public List<ParamOrder> GetList(int pageIndex, int pageSize, string keyWord, ref int totalCount, string index)
        {
            try
            {
                var db = GetInstance();
                ISugarQueryable<ParamOrder> queryable = db.MasterQueryable<ParamOrder>();

                if (!keyWord.IsNullOrEmpty())
                {
                    queryable = queryable.Where(it => it.OrderNo.Contains(keyWord) || it.PlanNo.Contains(keyWord));
                }
                if (index == "1")//正序   
                {
                    queryable = queryable.OrderBy(it => it.Id);
                }
                else if (index == "2")//倒序   
                {
                    queryable = queryable.OrderByDescending(it => it.Id);
                }
                else if (index == "3")//只看未完成   
                {
                    queryable = queryable.Where(it => it.OrderState == "0" || it.OrderState == "1" || it.OrderState == "2" || it.OrderState == "3" || it.OrderState == "5");
                }
                return queryable.ToPageList(pageIndex, pageSize, ref totalCount);
            }
            catch (Exception E)
            {
                Logger.ErrorInfo(E.Message);
                return null;
            }
        }



        /// <summary>
        /// 删除用户信息
        /// </summary>
        /// <param name="primaryKeys"></param>
        /// <returns></returns>
        public int Delete(long primaryKey, string configId)
        {
            try
            {
                var db = GetInstance(configId);
                return db.Deleteable<ParamOrder>().Where(it => primaryKey == it.Id).ExecuteCommand();
            }
            catch (Exception E)
            {
                Logger.ErrorInfo(E.Message);
                return 0;
            }
        }

        /// <summary>
        /// 更新用户基础信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Update(ParamOrder model, string configId)
        {
            try
            {
                var db = GetInstance(configId);

                return db.Updateable<ParamOrder>(model).ExecuteCommand();
            }
            catch (Exception E)
            {
                Logger.ErrorInfo(E.Message);
                return 0;
            }
        }

        public List<ParamOrder> GetList(string configId)
        {
            try
            {
                var db = GetInstance(configId);

                List<ParamOrder> paramProducts = db.MasterQueryable<ParamOrder>().ToList();
                return paramProducts;
            }
            catch (Exception E)
            {
                Logger.ErrorInfo(E.Message);
                return null;
            }
        }

        public List<ParamOrder> GetNew(string configId)
        {
            try
            {
                var db = GetInstance(configId);
                //获取新的，意思是获取Flag等于0的
                List<ParamOrder> paramProducts = db.MasterQueryable<ParamOrder>().Where(it => it.OrderState == "0").ToList();
                return paramProducts;
            }
            catch (Exception E)
            {
                Logger.ErrorInfo(E.Message);
                return null;
            }
        }
    }
}
