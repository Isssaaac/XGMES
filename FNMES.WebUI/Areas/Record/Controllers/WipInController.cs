using Microsoft.AspNetCore.Mvc;
using FNMES.Utility.Core;
using System;
using FNMES.WebUI.Logic.Record;
using FNMES.Utility.ResponseModels;
using FNMES.Entity.Record;
using System.Collections.Generic;

namespace FNMES.WebUI.Areas.Record.Controllers
{
    [Area("Record")]
    public class WipInController : Controller
    {
        SendWipInLogic wipInLogic = new SendWipInLogic();
        [Route("record/wipin/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("record/wipin/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord, string configId, string index, string startDate)
        {
            try
            {
                int totalCount = 0;
                var pageData = wipInLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index);
                
                var result = new LayPadding<RecordWipIn>()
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
                return Content(new LayPadding<RecordWipIn>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordWipIn>(),
                    count = 0
                }.ToJson());
            }
        }
    }
}
