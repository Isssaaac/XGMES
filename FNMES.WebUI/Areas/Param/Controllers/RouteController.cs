using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using FNMES.WebUI.Filters;
using FNMES.Entity.Sys;
using FNMES.Utility.ResponseModels;
using FNMES.Utility.Core;
using FNMES.Utility.Operator;
using FNMES.WebUI.Controllers;
using System.Collections.Generic;
using FNMES.WebUI.Logic.Param;
using FNMES.WebUI.Logic;
using FNMES.Entity.Param;
using FNMES.WebUI.Logic.Sys;
using System.Drawing.Drawing2D;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;
using System.Drawing.Printing;
using MySqlX.XDevAPI.Relational;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;
using FNMES.Utility.Files;
using System.IO;

namespace MES.WebUI.Areas.Param.Controllers
{
    [Area("Param")]
    [HiddenApi]
    public class RouteController : BaseController
    {
        private readonly ParamRouteLogic paramRouteLogic = new ParamRouteLogic();
        private readonly ParamRecipeLogic paramRecipeLogic = new ParamRecipeLogic();
        

        [Route("param/route/index")]
        [HttpGet, AuthorizeChecked]
        public ActionResult Index()
        {
            return View();
        }

        [Route("/param/route/add")]
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [Route("/param/route/add")]
        [HttpPost]
        public ActionResult Add(ParamRoute data)
        {
            var ret = paramRecipeLogic.InsertTableRow(data);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/route/modify")]
        [HttpGet]
        public IActionResult Modify()
        {
            return View();
        }

        [Route("/param/route/getPositionTypeEnum")]
        [HttpPost]
        public ActionResult GetPostionTypeEnum()
        {
            List<string> list = new List<string>() { "EndPoint", "Region" };
            var listTree = new List<TreeSelect>() {
                 new TreeSelect{
                      id = "0",
                      text = "----请先选择位置类型----"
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

        [Route("/param/route/modify")]
        [HttpPost]
        public ActionResult Modify(ParamRoute model)
        {
            var ret = paramRecipeLogic.UpdateTable(model);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/route/delete")]
        [HttpPost]
        public ActionResult Delete(string primaryKey)
        {
            var ret = paramRecipeLogic.DeleteTableRowByID<ParamRoute>(primaryKey);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/route/getForm")]
        [HttpPost]
        public ActionResult GetForm(string primaryKey)
        {
            var ret = paramRecipeLogic.GetTableRowByID<ParamRoute>(primaryKey);
            return Content(ret.ToJson());
        }

        [Route("/param/route/getlist")]
        [HttpPost]
        public ActionResult GetList(string recipe, int pageIndex,string keyWord, int pageSize, string index)
        {
            try
            {
                int totalCount = 0;
                var pageData = paramRouteLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index, recipe);

                var result = new LayPadding<ParamRoute>()
                {
                    result = true,
                    msg = "success",
                    list = pageData,
                    count = totalCount
                };

                return Content(result.ToJson());
            }
            catch (Exception E)
            {
                return Content(new LayPadding<ParamRoute>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<ParamRoute>(),
                    count = 0
                }.ToJson());
            }
        }

        [Route("/param/route/getListTreeSelect")]
        [HttpPost]
        public ActionResult GetListTreeSelect()
        {
            List<string> list = paramRecipeLogic.GetTableList<ParamRecipe>().Select(it => it.Name).ToList();
            var listTree = new List<TreeSelect>() {
                 new TreeSelect{
                      id = "0",
                      text = "----请先选择配方----"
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

        [Route("/param/route/import")]
        [HttpGet]
        public ActionResult Import()
        {
            return View();
        }

        [Route("param/route/uploadFile")]
        [HttpPost]
        public ActionResult UploadFile(IFormFile file, string configId)
        {
            if (file != null && file.Length > 0)
            {
                using var stream = file.OpenReadStream();
                Dictionary<string, string> keyValuePairs = new Dictionary<string, string>() {
                    {"Id","Id" },
                    {"配方名称","RecipeName" },
                    {"顺序号","Step" },
                    {"工序名称","ProcessName" },
                    {"工序编码","ProcessCode" },
                    {"PLC工序编号","ProcessPlcCode" },
                    {"工位名称","StationName" },
                    {"工位编码","StationCode" },
                    {"工位类型","StationType" },
                    {"位置编码","PositionCode" },
                    {"寄存器名称","RegisterName" },
                    {"光栅编号","CurtainCode" },
                    {"光栅超时","CurtainTimeOut" },
                    {"NG工位编码","NgStationCode" },
                };
                List<ParamRoute> routeList = ExcelUtils.ImportExcel<ParamRoute>(stream, keyValuePairs);
                ParamRouteLogic logic = new ParamRouteLogic();  
                int v = logic.UpdateTable<ParamRoute>(routeList);
                if (v == 0)
                {
                    return Error("初始化数据失败");
                }
                return Success("初始化数据成功");
            }

            // 文件为空或上传失败的处理文件
            return Error();
        }

        [Route("param/route/export")]
        [HttpGet]
        public ActionResult Export(string recipe)
        {
            ParamRouteLogic logic = new ParamRouteLogic();
            List<ParamRoute> routes = logic.GetTableList<ParamRoute>();
            routes = routes.Where(it=>it.RecipeName == recipe).ToList();

            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>() {
                    {"Id","Id" },
                    {"RecipeName","配方名称" },
                    {"Step","顺序号" },
                    {"ProcessName","工序名称" },
                    {"ProcessCode","工序编码" },
                    {"ProcessPlcCode","PLC工序编号" },
                    {"StationName","工位名称" },
                    {"StationCode","工位编码" },
                    {"StationType","工位类型" },
                    {"PositionCode","位置编码" },
                    {"RegisterName","寄存器名称" },
                    {"CurtainCode","光栅编号" },
                    {"CurtainTimeOut","光栅超时" },
                    {"NgStationCode","NG工位编码" },
                };
            // 将 ExcelPackage 转换为字节数组
            var bytes = ExcelUtils.ExportExcel(routes, keyValuePairs, "工艺流程", true);

            // 创建文件流
            var stream = new MemoryStream(bytes);

            // 设置响应头，指定响应的内容类型和文件名
            Response.Headers.Add("Content-Disposition", "attachment; filename=exported-file.xlsx");
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }
    }
}
