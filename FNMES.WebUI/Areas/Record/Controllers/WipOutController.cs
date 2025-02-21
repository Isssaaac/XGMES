using FNMES.Entity.Record;
using FNMES.Utility.ResponseModels;
using FNMES.WebUI.Logic.Record;
using Microsoft.AspNetCore.Mvc;
using System;
using FNMES.Utility.Core;
using System.Collections.Generic;

namespace FNMES.WebUI.Areas.Record.Controllers
{
    [Area("Record")]
    public class WipOutController : Controller
    {
        SendWipOutLogic wipOutLogic = new SendWipOutLogic();
        [Route("record/wipout/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("record/wipout/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord, string configId, string index, string startDate)
        {
            try
            {
                int totalCount = 0;
                var pageData = wipOutLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index);
                
                var result = new LayPadding<RecordWipOut>()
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
                return Content(new LayPadding<RecordWipOut>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordWipOut>(),
                    count = 0
                }.ToJson());
            }
        }

    }
}
