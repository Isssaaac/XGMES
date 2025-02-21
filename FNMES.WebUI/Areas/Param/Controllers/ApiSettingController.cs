using FNMES.Entity.Param;
using FNMES.WebUI.Logic.Param;
using Microsoft.AspNetCore.Mvc;
using FNMES.Utility.Core;
using FNMES.WebUI.Controllers;
using FNMES.Utility.ResponseModels;
using System;
using System.Collections.Generic;

namespace FNMES.WebUI.Areas.Param.Controllers
{
    [Area("Param")]
    public class ApiSettingController : BaseController
    {
        ApiSettingLogic apiSettingLogic = new ApiSettingLogic();

        [Route("param/apisetting/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("/param/apisetting/getForm")]
        [HttpPost]
        public ActionResult GetForm(string primaryKey)
        {
            var ret = apiSettingLogic.GetTableRowByID<ParamApiSetting>(primaryKey);
            return Content(ret.ToJson());
        }

        [Route("/param/apisetting/modify")]
        [HttpGet]
        public IActionResult Modify()
        {
            return View();
        }

        [Route("/param/apisetting/modify")]
        [HttpPost]
        public ActionResult Modify(ParamApiSetting apiSetting)
        {
            var ret = apiSettingLogic.UpdateTable(apiSetting);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/apisetting/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize)
        {
            try
            {
                int totalCount = 0;
                var pageData = apiSettingLogic.GetTableList<ParamApiSetting>(pageIndex, pageSize, ref totalCount);

                var result = new LayPadding<ParamApiSetting>()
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
                return Content(new LayPadding<ParamApiSetting>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<ParamApiSetting>(),
                    count = 0
                }.ToJson());
            }
        }
    }
}
