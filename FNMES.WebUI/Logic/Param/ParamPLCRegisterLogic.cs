using SqlSugar;
using System;
using FNMES.WebUI.Logic.Base;
using FNMES.Entity.Param;
using System.Drawing.Printing;
using System.Collections.Generic;
using FNMES.Utility.PLC;
using FNMES.Utility.Core;

namespace FNMES.WebUI.Logic.Param
{
    public class ParamPLCRegisterLogic : BaseLogic
    {
        private readonly ParamPLCLogic plcLogic;

        public ParamPLCRegisterLogic()
        {
            plcLogic = new ParamPLCLogic();
        }

        public int InsertUnique(List<ParamPLCRegister> regs)
        {
            try
            {
                var db = GetInstance();
                var exists = db.Queryable<ParamPLCRegister>().Where(it=>it.PLCName == regs[0].PLCName).Select(it => it.Name).ToList();
                var models = new List<ParamPLCRegister>();
                foreach (var e in regs)
                {
                    if (exists.IsNullOrEmpty() || !exists.Contains(e.Name))
                        models.Add(e);
                }
                return db.Insertable<ParamPLCRegister>(models).ExecuteCommand();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("按工位添加PLC寄存器出错", e);
                return 0;
            }
        }

        /// <summary>
        /// 更新PLC参数
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Update(ParamPLCRegister plc)
        {
            try
            {
                var db = GetInstance();
                return db.Updateable<ParamPLCRegister>(plc).ExecuteCommand();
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
                db.Deleteable<ParamPLCRegister>().Where(it => it.Id == long.Parse(primaryKey)).ExecuteCommand();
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
        public ParamPLCRegister GetByID(string primaryKey)
        {
            try
            {
                var db = GetInstance();
                return db.Queryable<ParamPLCRegister>().Where(it => it.Id == long.Parse(primaryKey)).First();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("删除PLC出错", e);
                return new ParamPLCRegister { Id = 0, Name = "查无此项" }; ;
            }
        }

        /// <summary>
        /// 获取对应plc的寄存器列表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public List<ParamPLCRegister> GetList(string plcName)
        {
            try
            {
                var db = GetInstance();
                return db.Queryable<ParamPLCRegister>().Where(it => it.PLCName == plcName).ToList();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("获取PLC寄存器表格", e);
                return new List<ParamPLCRegister>();
            }
        }

        /// <summary>
        /// 获取ParamPLC表格数据
        /// </summary>
        /// <param name="configId"></param>
        /// <returns></returns>
        public List<ParamPLCRegister> GetList(string plcName, int pageIndex, int pageSize, ref int totalCount)
        {
            try
            {
                var db = GetInstance();
                //业务逻辑强制走主库
                var paramlist = db.MasterQueryable<ParamPLCRegister>().Where(it => it.PLCName == plcName).OrderBy(it => it.Id, OrderByType.Desc).ToPageList(pageIndex, pageSize, ref totalCount); 

                //var data = db.MasterQueryable<ParamPLCRegister>().Where(it => it.PLCName == plcName && (it.Enable == "1" || !string.IsNullOrEmpty( it.Enable))).OrderBy(it => it.Id, OrderByType.Desc).ToPageList(pageIndex, pageSize, ref totalCount); 
                return paramlist;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询PLC寄存器出错",e);
                return null;
            }
        }
    }
}
