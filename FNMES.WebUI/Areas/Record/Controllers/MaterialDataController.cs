using FNMES.Entity.Record;
using FNMES.Utility.ResponseModels;
using FNMES.WebUI.Logic.Record;
using Microsoft.AspNetCore.Mvc;
using FNMES.Utility.Core;
using System;
using System.Collections.Generic;


namespace FNMES.WebUI.Areas.Record.Controllers
{
    [Area("Record")]
    public class MaterialDataController : Controller
    {
        SendMaterialDataLogic sendMaterialDataLogic = new SendMaterialDataLogic();
        [Route("record/materialdata/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("record/materialdata/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord, string configId, string index, string startDate)
        {
            try
            {
                int totalCount = 0;
                var pageData = sendMaterialDataLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index);
                var result = new LayPadding<RecordMaterialData>()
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
                return Content(new LayPadding<RecordMaterialData>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordMaterialData>(),
                    count = 0
                }.ToJson());
            }
        }
    }
}
