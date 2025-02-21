using FNMES.Entity.Record;
using FNMES.Utility.ResponseModels;
using FNMES.WebUI.Logic.Record;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using FNMES.Utility.Core;

namespace FNMES.WebUI.Areas.Record.Controllers
{
    [Area("Record")]
    public class RecordApiController : Controller
    {
        RecordApiLogic recordApiLogic = new RecordApiLogic();

        [Route("record/api/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("record/api/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord, string configId, string index)
        {
            try
            {
                int totalCount = 0;

                var pageData = recordApiLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index);

                var result = new LayPadding<RecordApi>()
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
                return Content(new LayPadding<RecordApi>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordApi>(),
                    count = 0
                }.ToJson());
            }
        }
    }
}
