using Microsoft.AspNetCore.Mvc;
using System;
using FNMES.WebUI.Logic.Param;
using FNMES.WebUI.Logic.Record;
using FNMES.Utility.ResponseModels;
using FNMES.Entity.Param;
using FNMES.Entity.Record;
using FNMES.Utility.Core;
using System.Collections.Generic;
using FNMES.Service.WebService;
using FNMES.WebUI.Controllers;
using FNMES.Entity.DTO.ApiData;
using FNMES.WebUI.API.agv;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.ServiceModel.Channels;
using MySqlX.XDevAPI.Relational;
using System.Linq.Expressions;
using FNMES.Utility.Network;
using System.Linq;

namespace FNMES.WebUI.Areas.Param.Controllers
{
    [Area("Param")]
    public class StationTaskController : BaseController
    {
        RecordStationTaskLogic recordStationTaskLogic = new RecordStationTaskLogic();
        ParamRouteLogic paramRouteLogic = new ParamRouteLogic();
        ParamRecipeLogic paramRecipeLogic = new ParamRecipeLogic();

        [Route("/param/stationtask/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("/param/stationtask/task")]
        [HttpGet]
        public IActionResult task()
        {
            return View();
        }

        [Route("/param/stationtask/task")]
        [HttpPost]
        public ActionResult task(StationTaskParam data)
        {
            WebServiceContract webServiceContract = new WebServiceContract();
            var ret = webServiceContract.StationAgvTaskDeliver(data);
            return ret.messageType == RetCode.Success ? Success($"操作成功，工位任务ID为{ret.data.DataEx}") : Error();
        }

        [Route("/param/stationtask/modify")]
        [HttpGet]
        public IActionResult Modify()
        {
            return View();
        }

        [Route("/param/stationtask/modify")]
        [HttpPost]
        public IActionResult Modify(RecordStationTask data)
        {
            var ret = recordStationTaskLogic.UpdateSplitTable(data);
            if (ret >= 0)
            {
                return Success();
            }
            else
                return Error();
        }

        [Route("param/stationtask/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord, string index, string flag)
        {
            try
            {
                int totalCount = 0;

                var pageData = recordStationTaskLogic.GetSList(pageIndex, pageSize, ref totalCount, index, keyWord, flag);
                var result = new LayPadding<RecordStationTask>()
                {
                    result = true,
                    msg = "success",
                    list = pageData,
                    count = totalCount//pageData.Count
                };
                return Content(result.ToJson());
            }
            catch (Exception E)
            {
                return Content(new LayPadding<RecordStationTask>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordStationTask>(),
                    count = 0
                }.ToJson());
            }
        }

        [Route("/param/stationtask/getModifyForm")]
        [HttpPost]
        public ActionResult GetModifyForm(string primaryKey)
        {
            var ret = recordStationTaskLogic.GetSplitTableRowByID<RecordStationTask>(primaryKey);
            return Content(ret.ToJson());
        }

        [Route("/param/stationtask/delete")]
        [HttpPost]
        public ActionResult Delete(string primaryKey)
        {
            var ret = recordStationTaskLogic.DeleteSplitTableRowByID<RecordStationTask>(primaryKey);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/stationtask/getListTreeSelect")]
        [HttpPost]
        public ActionResult GetListTreeSelect(int IsStation)
        {
            if (IsStation == 1)
            {
                List<string> list = paramRouteLogic.GetTableList<ParamRoute>().Select(it => it.RegisterName).Distinct().ToList();
                var listTree = new List<TreeSelect>() {
                 new TreeSelect{
                      id = "0",
                      text = "----请先选择工位----"
                 }
            };
                foreach (var item in list)
                {
                    TreeSelect model = new()
                    {
                        id = item,
                        text = item
                    };
                    listTree.Add(model);
                }
                return Content(listTree.ToJson());
            }
            else if (IsStation == 2)
            {
                List<string> list = paramRouteLogic.GetTableList<ParamRoute>().Select(it => it.ProcessCode).Distinct().ToList();
                var listTree = new List<TreeSelect>() {
                 new TreeSelect{
                      id = "0",
                      text = "----请先选择工序----"
                    }
                };
                foreach (var item in list)
                {
                    TreeSelect model = new()
                    {
                        id = item,
                        text = item
                    };
                    listTree.Add(model);
                }
                return Content(listTree.ToJson());
            }
            else
                return Error();
        }

        [Route("/param/stationtask/getListTypeSelect")]
        [HttpPost]
        public ActionResult GetListTypeSelect()
        {
            List<string> list = paramRecipeLogic.GetTableList<ParamRecipe>().Select(it => it.Name).Distinct().ToList();
            var listTree = new List<TreeSelect>() {
                new TreeSelect{
                    id = "0",
                    text = "----请先选择类型----"
                }
            };
            foreach (var item in list)
            {
                TreeSelect model = new()
                {
                    id = item,
                    text = item
                };
                listTree.Add(model);
            }
            return Content(listTree.ToJson());
        }

        [Route("/param/stationtask/getPointTypeList")]
        [HttpPost]
        public ActionResult GetPointTypeList()
        {
            List<string> list = new List<string>() { "1","2"};
            var listTree = new List<TreeSelect>() {
                new TreeSelect{
                    id = "0",
                    text = "----请先选择类型----"
                }
            };
            foreach (var item in list)
            {
                TreeSelect model = new()
                {
                    id = item,
                    text = item
                };
                listTree.Add(model);
            }
            return Content(listTree.ToJson());
        }
    }
}
