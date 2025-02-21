using FNMES.Entity.Param;
using FNMES.Utility.ResponseModels;
using FNMES.WebUI.Logic.Record;
using Microsoft.AspNetCore.Mvc;
using System;
using FNMES.Utility.Core;
using System.Collections.Generic;

namespace FNMES.WebUI.Areas.Record.Controllers
{
    [Area("Record")]
    public class WipCodesController : Controller
    {
        GetWipCodesLogic wipCodesLogic = new GetWipCodesLogic();
        [Route("record/wipcodes/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("record/wipcodes/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord, string configId, string index, string startDate)
        {
            try
            {
                int totalCount = 0;
                var pageData = wipCodesLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index);
                
                var result = new LayPadding<RecordWipCodes>()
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
                return Content(new LayPadding<RecordWipCodes>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordWipCodes>(),
                    count = 0
                }.ToJson());
            }
        }
    }
}
