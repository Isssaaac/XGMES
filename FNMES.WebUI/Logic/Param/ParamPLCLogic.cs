using SqlSugar;
using System;
using FNMES.WebUI.Logic.Base;
using FNMES.Entity.Param;
using System.Drawing.Printing;
using System.Collections.Generic;

namespace FNMES.WebUI.Logic.Param
{
    public class ParamPLCLogic : BaseLogic
    {
        public int Insert(ParamPLC plc)
        {
            try
            {
                var db = GetInstance();
                return db.Insertable<ParamPLC>(plc).ExecuteCommand();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("添加PLC出错",e);
                return 0;
            }
        }

        /// <summary>
        /// 更新PLC参数
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Update(ParamPLC plc)
        {
            try
            {
                var db = GetInstance();
                return db.Updateable<ParamPLC>(plc).ExecuteCommand();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("更新PLC信息出错", e);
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
                db.Deleteable<ParamPLC>().Where(it => it.Id == long.Parse(primaryKey)).ExecuteCommand();
                return 1;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("删除PLC出错", e);
                return 0;
            }
        }

        /// <summary>
        /// 通过ID获取
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public ParamPLC GetByID(string primaryKey)
        {
            try
            {
                var db = GetInstance();
                return db.Queryable<ParamPLC>().Where(it => it.Id == long.Parse(primaryKey)).First();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询PLC出错", e);
                return new ParamPLC { Id = 0, Name = "查无此项" }; ;
            }
        }

        /// <summary>
        /// 通过Name获取
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public ParamPLC GetByName(string Name)
        {
            try
            {
                var db = GetInstance();
                return db.Queryable<ParamPLC>().Where(it => it.Name == Name).First();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询PLC出错", e);
                return new ParamPLC { Id = 0, Name = "查无此项" }; ;
            }
        }



        /// <summary>
        /// 获取ParamPLC表格数据
        /// </summary>
        /// <param name="configId"></param>
        /// <returns></returns>
        public List<ParamPLC> GetList(int pageIndex, int pageSize, ref int totalCount)
        {
            try
            {
                var db = GetInstance();
                //业务逻辑强制走主库
                var paramlist = db.MasterQueryable<ParamPLC>().OrderBy(it => it.Id, OrderByType.Desc).ToPageList(pageIndex, pageSize, ref totalCount); 
                return paramlist;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo(e.Message);
                return null;
            }
        }

        /// <summary>
        /// 获取ParamPLC表格数据
        /// </summary>
        /// <param name="configId"></param>
        /// <returns></returns>
        public List<ParamPLC> Get()
        {
            try
            {
                var db = GetInstance();
                //业务逻辑强制走主库
                var paramlist = db.MasterQueryable<ParamPLC>().OrderBy(it => it.Id, OrderByType.Desc).ToList();
                return paramlist;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询PLC信息出错",e);
                return null;
            }
        }
    }
}
