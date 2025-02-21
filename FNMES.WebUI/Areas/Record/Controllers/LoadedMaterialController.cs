using FNMES.WebUI.Filters;
using FNMES.WebUI.Logic.Record;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using FNMES.Utility.ResponseModels;
using FNMES.Entity.DTO.ApiData;
using FNMES.Entity.Record;
using FNMES.Utility.Core;

namespace FNMES.WebUI.Areas.Record.Controllers
{
    [Area("Record")]
    public class LoadedMaterialController : Controller
    {
        CheckLoadedMaterialLogic checkLoadedMaterialLogic = new CheckLoadedMaterialLogic();

        [Route("record/loadedmaterial/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("record/loadedmaterial/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord, string configId, string index, string startDate)
        {
            try
            {
                int totalCount = 0;
                var pageData = checkLoadedMaterialLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index);
                var result = new LayPadding<RecordLoadedMaterial>()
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
                return Content(new LayPadding<RecordLoadedMaterial>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordLoadedMaterial>(),
                    count = 0
                }.ToJson());
            }
        }
    }
}
