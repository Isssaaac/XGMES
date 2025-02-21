using System;
using Microsoft.AspNetCore.Mvc;
using FNMES.WebUI.Filters;
using FNMES.Utility.ResponseModels;
using FNMES.Utility.Core;
using FNMES.Utility.Operator;
using FNMES.WebUI.Controllers;
using FNMES.WebUI.Logic.Param;
using FNMES.WebUI.Logic;
using FNMES.Entity.Param;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using CCS.WebUI;
using FNMES.Utility.Files;
using System.Linq.Expressions;
using FNMES.Utility.PLC;

namespace MES.WebUI.Areas.Param.Controllers
{
    [Area("Param")]
    [HiddenApi]
    public class RecipeController : BaseController
    {
        private readonly ParamRecipeLogic paramRecipeLogic;

        public RecipeController()
        {
            paramRecipeLogic = new ParamRecipeLogic();
        }

        [Route("/param/recipe/index")]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [Route("/param/recipe/add")]
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [Route("/param/recipe/add")]
        [HttpPost]
        public ActionResult Add(ParamRecipe model)
        {
            var ret = paramRecipeLogic.InsertTableRow(model);
            return ret >= 0 ? Success() : Error();
        }

        [Route("/param/recipe/modify")]
        [HttpGet]
        public IActionResult Modify()
        {
            return View();
        }

        [Route("/param/recipe/modify")]
        [HttpPost]
        public ActionResult Modify(ParamRecipe model)
        {
            var ret = paramRecipeLogic.UpdateTable(model);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/recipe/delete")]
        [HttpPost]
        public ActionResult Delete(string primaryKey)
        {
            var ret = paramRecipeLogic.DeleteTableRowByID<ParamRecipe>(primaryKey);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/recipe/getForm")]
        [HttpPost]
        public ActionResult GetForm(string primaryKey)
        {
            var ret = paramRecipeLogic.GetTableRowByID<ParamRecipe>(primaryKey);
            return Content(ret.ToJson());
        }

        [Route("/param/recipe/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize)
        {
            try
            {
                int totalCount = 0;
                Expression<Func<ParamRecipe, bool>>? expression = null;
                var pageData = paramRecipeLogic.GetTableList(pageIndex, pageSize, ref totalCount, expression);

                var result = new LayPadding<ParamRecipe>()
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
                return Content(new LayPadding<ParamRecipe>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<ParamRecipe>(),
                    count = 0
                }.ToJson());
            }
        }

        [Route("/param/recipe/refresh")]
        [HttpGet]
        public ActionResult Refresh(int pageIndex, int pageSize)
        {
            try
            {
                var types = paramRecipeLogic.GetTableList<ParamRecipe>();
                foreach (var type in types)
                {
                    PLCManager.AddTypes(type.Name, type.PlcCode);
                }
                return Success(); ;
            }
            catch (Exception E)
            {
                return Error();
            }
        }
    }
}
