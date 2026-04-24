using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FNMES.Utility.Extension.DataCache;
using FNMES.Utility.Extension.SqlSugar;
using System.Data;
using JinianNet.JNTemplate;
using FNMES.Utility.Extension;
using FNMES.Entity.Base;
using FNMES.Utility.Core;
using CCS.WebUI;
using FNMES.Utility;
using Microsoft.Extensions.Hosting;
using System.Xml.Linq;
using FNMES.Entity.Enum;
using OfficeOpenXml.Drawing.Slicer.Style;
using System.Data.Entity.ModelConfiguration.Configuration;
using FNMES.Entity.Param;
using FNMES.Entity.Sys;
using System.IO;
using System.ServiceModel.Channels;
using FNMES.Entity.Record;
using System.Linq.Expressions;
using System.Diagnostics;

namespace FNMES.WebUI.Logic.Base
{
    public class BaseLogic
    {
        private static SqlSugar.DbType DbType { get {
                switch (AppSetting.sysConnection.DBType.ToUpper())
                {
                    case "MYSQL": return SqlSugar.DbType.MySql;
                    case "SQLITE": return SqlSugar.DbType.Sqlite; 
                    case "SQLSERVER": return SqlSugar.DbType.SqlServer; 
                    case "MSSQL": return SqlSugar.DbType.SqlServer;
                    case "ORACLE": return SqlSugar.DbType.Oracle;
                    default: throw new Exception("配置写的TM是个什么东西？");
                }
            } }

        public static SqlSugarScope Db
        {
            get
            {
                SqlSugarScope client = (SqlSugarScope)Utility.MiddleWare.AutofacContainerModule.GetService<ISqlSugarClient>();
                if (client != null)
                {
                    //正常都是通过注入的方式获取
                    return client;
                }
                //如果没有ioc注入就再创建
                var slavaConFig = new List<SlaveConnectionConfig>();

                foreach (var item in AppSetting.sysConnection.SlaveConnections)
                {
                    slavaConFig.Add(
                    new SlaveConnectionConfig()
                    {
                        HitRate = int.Parse(item.HitRate),
                        ConnectionString = item.ConnectionString
                    });
                }

                SqlSugarScope db = new SqlSugarScope(new ConnectionConfig()
                {
                    //准备添加分表分库
                    ConfigId = AppSetting.sysConnection.ConfigId,
                    ConnectionString = AppSetting.sysConnection.DbConnectionString,
                    IsAutoCloseConnection = true,
                    DbType = DbType,
                    MoreSettings = new ConnMoreSettings()
                    {
                        DisableNvarchar = true
                    },
                    SlaveConnectionConfigs = slavaConFig,
                    //设置codefirst非空值判断
                    ConfigureExternalServices = new ConfigureExternalServices
                    {
                        EntityService = (c, p) =>
                        {
                            //// int?  decimal?这种 isnullable=true
                            if (c.PropertyType.IsGenericType && c.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                            {
                                p.IsNullable = true;
                            }
                            //高版C#写法 支持string?和string  
                            //if (new NullabilityInfoContext().Create(c).WriteState is NullabilityState.Nullable)
                            //{
                            //    p.IsNullable = true;
                            //}
                        }
                    }
                }, db =>
                {
                    db.Aop.DataExecuting = (oldValue, entityInfo) =>
                    {
                        //var httpcontext = ServiceLocator.Instance.GetService<IHttpContextAccessor>().HttpContext;
                        switch (entityInfo.OperationType)
                        {
                            case DataFilterType.InsertByObject:
                                if (entityInfo.PropertyName == "CreateUser")
                                {
                                    //entityInfo.SetValue(new Guid(httpcontext.Request.Headers["Id"].ToString()));
                                }
                                else if (entityInfo.PropertyName == "CreateTime")
                                {
                                    //entityInfo.SetValue(new Guid(httpcontext.Request.Headers["TenantId"].ToString()));
                                }
                                else if (entityInfo.PropertyName == "ModifyUser")
                                {
                                    //entityInfo.SetValue(new Guid(httpcontext.Request.Headers["Id"].ToString()));
                                }
                                else if (entityInfo.PropertyName == "ModifyTime")
                                {
                                    //entityInfo.SetValue(new Guid(httpcontext.Request.Headers["TenantId"].ToString()));
                                }
                                break;
                            case DataFilterType.UpdateByObject:
                                if (entityInfo.PropertyName == "ModifyUser")
                                {
                                    //entityInfo.SetValue(new Guid(httpcontext.Request.Headers["Id"].ToString()));
                                }
                                else if (entityInfo.PropertyName == "ModifyTime")
                                {
                                    //entityInfo.SetValue(DateTime.Now);
                                }
                                break;
                        }

                    };
                    db.Aop.OnLogExecuting = (s, p) =>
                    {

                    };
                });
                return db;
            }
        }

        /// <summary>
        /// 根据名称获取数据库连接的实例
        /// </summary>
        /// <param name="dbName">默认、"1"-"5"</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static ISqlSugarClient GetInstance(string dbName = DatabaseName.Sys)
        {
            if(dbName == DatabaseName.Sys)
            {
                return Db.GetConnection(DatabaseName.Sys);
            }
            else
            {
                if (!Db.IsAnyConnection(dbName))
                {
                    MyConnectionConFig[] myConnectionConFigs = AppSetting.lineConnections;
                    int length = myConnectionConFigs.Length;
                    int index = -1;
                    int i = 0;
                    for (; i < length; i++)
                    {
                        if(dbName == myConnectionConFigs[i].ConfigId)
                        {
                            index = i;
                            break;
                        }
                    }
                    if(index == -1)
                    {
                        //在外侧输出
                       // Logger.ErrorInfo($"没有找到标识为{dbName}的数据库");
                        throw new Exception($"没有找到标识为{dbName}的数据库");
                    }
                    var slava = new List<SlaveConnectionConfig>();

                    foreach (var item in myConnectionConFigs[i].SlaveConnections)
                    {
                        slava.Add(
                        new SlaveConnectionConfig()
                        {
                            HitRate = int.Parse(item.HitRate),
                            ConnectionString = item.ConnectionString
                        });
                    }

                    Db.AddConnection(new ConnectionConfig()
                    {
                        //准备添加分表分库
                        ConfigId = myConnectionConFigs[i].ConfigId,
                        ConnectionString = myConnectionConFigs[i].DbConnectionString,
                        IsAutoCloseConnection = true,
                        DbType = DbType,
                        MoreSettings = new ConnMoreSettings()
                        {
                            DisableNvarchar = true
                        },
                        SlaveConnectionConfigs = slava,
                    }); ;
                }
                return Db.GetConnection(dbName);
            }
        }

        /// <summary>
        /// 初始化所有不需要分表的表
        /// </summary>
        public void InitAllTable()
        {
            //初始化系统库参数表
            MyConnectionConFig sysConnection = AppSetting.sysConnection;
            try
            {
                ISqlSugarClient db = GetInstance();
                Type[] types ={
                        typeof(RecordProcessData),
                        typeof(RecordStationTask),
                        typeof(ParamApiSetting),
                        typeof(RecordAgvTask),
                        typeof(RecordApi),
                        typeof(RecordEqptErrorInfo),
                        typeof(RecordEqptStateInfo),
                        typeof(RecordLoadedMaterial),
                        typeof(RecordMaterialData),
                        typeof(RecordResultData),
                        typeof(RecordTranscodeCellCode),
                        typeof(RecordWipIn),
                        typeof(RecordWipCodes),
                        typeof(RecordWipOut),
                        typeof(RecordWipOutTestItem),
                        typeof(RecordWipOutUsedMaterial),
                        typeof(RecordWipRealInfo),
                        typeof(RecordSendMaterialBatchInfo),
                        typeof(ParamPLC),
                        typeof(ParamPLCRegister),
                        typeof(ParamRoute),
                        typeof(ParamRecipe),
                        typeof(ParamOrder),
                        typeof(SysUser),
                        typeof(SysRole),
                        typeof(SysRoleAuthorize),
                        //typeof(SysUserLogOn),
                        typeof(SysPermission),
                        typeof(RecordGetWipNoLabelInfo),
                        typeof(RecordAGVraster),
                        typeof(RecordAGVraster_cache),
                        typeof(ParamKey)
                     };
                db.CodeFirst.SetStringDefaultLength(500).InitTables(types);
                if (!db.Queryable<ParamApiSetting>().Any())
                {
                    ParamApiSetting model = new ParamApiSetting() { FactoryEnable = 1, AgvEnable = 1 };
                    db.Insertable<ParamApiSetting>(model).ExecuteCommand();
                }
            }
            
            catch (Exception e)
            {
                Logger.ErrorInfo($"初始化主数据库表{e.Message}");
            }
        }
        /**************************通用操作*********************************/
        /// <summary>
        /// 带分表表格查询,带时间
        /// </summary>
        /// <typeparam name="TTable"></typeparam>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="keyWord"></param>
        /// <param name="totalCount"></param>
        /// <param name="index"></param>
        /// <param name="epress"></param>
        /// <returns></returns>
        public List<TTable> GetSplitTableList<TTable>(int pageIndex, int pageSize, ref int totalCount, string index , Expression<Func<TTable, bool>>? express = null) where TTable : RecordBase
        {
            try
            {
                DateTime today = DateTime.Today;
                DateTime startTime = today;
                DateTime endTime = today.AddDays(1);
                var db = GetInstance();
                ISugarQueryable<TTable> queryable = db.Queryable<TTable>();
                if (!express.IsNullOrEmpty())
                {
                    //keyword表达式
                    queryable = queryable.Where(express);
                }
                //查询当日
                if (index == "1")
                {

                }
                //近7天
                else if (index == "2")
                {
                    today = DateTime.Today;
                    startTime = today.AddDays(-6);
                    endTime = today.AddDays(1);
                }
                //近1月
                else if (index == "3")
                {
                    today = DateTime.Today;
                    startTime = today.AddDays(-29);
                    endTime = today.AddDays(1);
                }
                //近3月
                else if (index == "4")
                {
                    today = DateTime.Today;
                    startTime = today.AddDays(-91);
                    endTime = today.AddDays(1);
                }
                queryable = queryable.SplitTable(startTime, endTime).Where(it => it.CreateTime >= startTime && it.CreateTime < endTime);
                return queryable.OrderByDescending(it => it.Id).ToPageList(pageIndex, pageSize, ref totalCount);
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询记录失败", e);
                return new List<TTable>();
            }
        }

        //按照时间查询
        public List<TTable> GetSplitTableList<TTable>(int pageIndex, int pageSize, ref int totalCount, DateTime start,DateTime end, Expression<Func<TTable, bool>>? express = null) where TTable : RecordBase
        {
            try
            {
                DateTime today = DateTime.Today;
                DateTime startTime = start;
                DateTime endTime = end;
                var db = GetInstance();
                ISugarQueryable<TTable> queryable = db.Queryable<TTable>();
                if (!express.IsNullOrEmpty())
                {
                    //keyword表达式
                    queryable = queryable.Where(express);
                }
                queryable = queryable.SplitTable(startTime, endTime).Where(it => it.CreateTime >= startTime && it.CreateTime < endTime);
                return queryable.OrderByDescending(it => it.Id).ToPageList(pageIndex, pageSize, ref totalCount);
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询记录失败", e);
                return new List<TTable>();
            }
        }

        /// <summary>
        /// 按照时间分表的表格插入
        /// </summary>
        /// <typeparam name="TTable"></typeparam>
        /// <param name="models"></param>
        /// <returns></returns>
        //public int InsertSplitTableList<TTable>(List<TTable> models) where TTable : RecordBase
        //{
        //    try
        //    {
        //        var db = GetInstance();
                //是否能生效
        //        foreach (var model in models)
        //        {
       //             model.Id = SnowFlakeSingle.Instance.NextId();
       //             model.CreateTime = DateTime.Now;
       //         }
       //         var ret = db.Insertable(models).SplitTable().ExecuteCommand();
       //         return ret;
       //     }
       //     catch (Exception e)
       //     {
       //         Logger.ErrorInfo($"上传批量数据失败", e);
       //         return -1;
       //     }
       // }

        /// <summary>
        /// ID在这里面定
        /// </summary>
        /// <typeparam name="TTable"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public int InsertSplitTableRow<TTable>(TTable model) where TTable : RecordBase ,new()
        {
            try
            {
                var db = GetInstance();
                model.Id = SnowFlakeSingle.Instance.NextId();
                model.CreateTime = DateTime.Now;
                var ret = db.Insertable(model).SplitTable().ExecuteCommand();
                return ret;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo($"上传单条数据失败", e);
                return -1;
            }
        }

        public int InsertSplitTableRow<TTable>(TTable model,out long Id) where TTable : RecordBase, new()
        {
            try
            {
                var db = GetInstance();
                model.Id = SnowFlakeSingle.Instance.NextId();
                Id = model.Id;
                model.CreateTime = DateTime.Now;
                var ret = db.Insertable(model).SplitTable().ExecuteCommand();
                return ret;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo($"上传单条数据失败", e);
                Id = -1;
                return -1;
            }
        }

        public List<TTable> GetTableList<TTable>(int pageIndex, int pageSize, ref int totalCount, string index, Expression<Func<TTable, bool>>? express = null) where TTable : ParamBase
        {
            try
            {
                DateTime today = DateTime.Today;
                DateTime startTime = today;
                DateTime endTime = today.AddDays(1);
                var db = GetInstance();
                ISugarQueryable<TTable> queryable = db.Queryable<TTable>();
                if (!express.IsNullOrEmpty())
                {
                    //keyword表达式
                    queryable = queryable.Where(express);
                }
                //查询当日
                if (index == "1")
                {

                }
                //近7天
                else if (index == "2")
                {
                    today = DateTime.Today;
                    startTime = today.AddDays(-6);
                    endTime = today.AddDays(1);
                }
                //近1月
                else if (index == "3")
                {
                    today = DateTime.Today;
                    startTime = today.AddDays(-29);
                    endTime = today.AddDays(1);
                }
                //近3月
                else if (index == "4")
                {
                    today = DateTime.Today;
                    startTime = today.AddDays(-91);
                    endTime = today.AddDays(1);
                }
                queryable = queryable.Where(it => it.CreateTime >= startTime && it.CreateTime < endTime);
                return queryable.OrderByDescending(it => it.Id).ToPageList(pageIndex, pageSize, ref totalCount);
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询记录失败", e);
                return new List<TTable>();
            }
        }

        //无日期查找，用于显示参数表格显示在网页
        public List<TTable> GetTableList<TTable>(int pageIndex, int pageSize, ref int totalCount, Expression<Func<TTable, bool>>? express = null) where TTable : ParamBase
        {
            try
            {
                var db = GetInstance();
                ISugarQueryable<TTable> queryable = db.Queryable<TTable>();
                return queryable.OrderByDescending(it => it.Id).ToPageList(pageIndex, pageSize, ref totalCount);
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询记录失败", e);
                return new List<TTable>();
            }
        }

        /// <summary>
        /// 无分表的表格插入多个
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="models"></param>
        /// <returns></returns>
        public int InsertTableList<T>(List<T> models) where T : ParamBase , new()
        {
            try
            {
                var db = GetInstance();
                //是否能生效
                foreach (var model in models)
                {
                    model.CreateTime = DateTime.Now;
                }
                var ret = db.Insertable(models).ExecuteCommand();
                return ret;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo($"上传失败", e);
                return -1;
            }
        }

        /// <summary>
        /// 无分表的表格插入单个
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="models"></param>
        /// <returns></returns>
        public int InsertTableRow<T>(T model) where T : ParamBase ,new ()
        {
            try
            {
                var db = GetInstance();
                //model.Id = SnowFlakeSingle.Instance.NextId();
                model.CreateTime = DateTime.Now;
                var ret = db.Insertable(model).ExecuteCommand();
                return ret;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo($"上传单个数据失败", e);
                return -1;
            }
        }

        //插入光栅请求表格
        public int Insertraster(RecordAGVraster model)
        {
            try
            {
                var db = GetInstance();
                //model.Id = SnowFlakeSingle.Instance.NextId();
                
                model.CreateTime = DateTime.Now;
                Stopwatch stopwatch = Stopwatch.StartNew();
                var ret = db.Insertable(model).ExecuteCommand();
                stopwatch.Stop();
                Logger.RunningInfo($"插入光栅请求完成，耗费时间{stopwatch.ElapsedMilliseconds}");
                return ret;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo($"插入光栅请求失败", e);
                return -1;
            }
         }

        /// <summary>
        /// 无分表表格更新
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public int UpdateTable<T>(T model) where T : ParamBase, new()
        {
            try
            {
                var db = GetInstance();
                return db.Updateable(model).ExecuteCommand();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("更新出错", e);
                return -1;
            }
        }

        public int UpdateTable<T>(List<T> model) where T : ParamBase, new()
        {
            try
            {
                var db = GetInstance();
                return db.Updateable(model).ExecuteCommand();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("更新出错", e);
                return -1;
            }
        }

        /// <summary>
        /// 分表表格更新
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public int UpdateSplitTable<T>(T model) where T : RecordBase, new()
        {
            try
            {
                var db = GetInstance();
                return db.Updateable(model).SplitTable(tabs=>tabs.Take(3)).ExecuteCommand();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("更新出错", e);
                return -1;
            }
        }

        /// <summary>
        /// 无分表表格删除
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public int DeleteTableRowByID<T>(string primaryKey) where T : ParamBase, new()
        {
            try
            {
                var db = GetInstance();
                return db.Deleteable<T>(it=>it.Id == long.Parse(primaryKey)).ExecuteCommand();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("删除单行出错", e);
                return -1;
            }
        }

        /// <summary>
        /// 无分表表格删除
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public int DeleteSplitTableRowByID<T>(string primaryKey) where T : RecordBase, new()
        {
            try
            {
                var db = GetInstance();
                return db.Deleteable<T>(it => it.Id == long.Parse(primaryKey)).SplitTable(tabs => tabs.Take(3)).ExecuteCommand();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("删除单行出错", e);
                return -1;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public T GetTableRowByID<T>(string primaryKey) where T : ParamBase, new()
        {
            try
            {
                var db = GetInstance();
                return db.Queryable<T>().Where(it => it.Id == long.Parse(primaryKey)).First();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("删除单行出错", e);
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns></returns>
        public T GetSplitTableRowByID<T>(string primaryKey) where T : RecordBase, new()
        {
            try
            {
                var db = GetInstance();
                return db.Queryable<T>().SplitTable(tabs=>tabs.Take(3)).Where(it => it.Id == long.Parse(primaryKey)).First();
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("删除单行出错", e);
                return null;
            }
        }

        /// <summary>
        /// 获取ParamPLC表格数据
        /// </summary>
        /// <param name="configId"></param>
        /// <returns></returns>
        public List<T> GetTableList<T>() where T : ParamBase, new()
        {
            try
            {
                var db = GetInstance();
                //业务逻辑强制走主库
                var paramlist = db.MasterQueryable<T>().OrderBy(it => it.Id, OrderByType.Desc).ToList();
                return paramlist;
            }
            catch (Exception e)
            {
                Logger.ErrorInfo("查询P出错", e);
                return null;
            }
        }




    }
}
