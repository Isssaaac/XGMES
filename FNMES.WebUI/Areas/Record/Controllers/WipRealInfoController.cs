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
    public class WipRealInfoController : Controller
    {
        GetWipRealInfoLogic getWipRealInfoLogic = new GetWipRealInfoLogic();
        [Route("record/wiprealinfo/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("record/wiprealinfo/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord, string configId, string index, string startDate)
        {
            try
            {
                int totalCount = 0;
                var pageData = getWipRealInfoLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index);
                
                var result = new LayPadding<RecordWipRealInfo>()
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
                return Content(new LayPadding<RecordWipRealInfo>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordWipRealInfo>(),
                    count = 0
                }.ToJson());
            }
        }
    }
}
