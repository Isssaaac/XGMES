using FNMES.Entity.Record;
using FNMES.Utility.ResponseModels;
using FNMES.WebUI.Logic.Record;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using FNMES.Utility.Core;
using System;

namespace FNMES.WebUI.Areas.Record.Controllers
{
    [Area("Record")]
    public class EqptStateInfoController : Controller
    {
        SendEqptStateInfoLogic  sendEqptStateInfoLogic = new SendEqptStateInfoLogic();
        [Route("record/eqptstateinfo/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("record/eqptstateinfo/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord, string configId, string index, string startDate)
        {
            try
            {
                int totalCount = 0;

                var pageData = sendEqptStateInfoLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index);
                
                var result = new LayPadding<RecordEqptStateInfo>()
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
                return Content(new LayPadding<RecordEqptStateInfo>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordEqptStateInfo>(),
                    count = 0
                }.ToJson());
            }
        }

    }
}
