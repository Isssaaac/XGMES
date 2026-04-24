using FNMES.Entity.Record;
using FNMES.Utility.ResponseModels;
using FNMES.WebUI.Logic.Record;
using Microsoft.AspNetCore.Mvc;
using System;
using FNMES.Utility.Core;
using System.Collections.Generic;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;
using System.Drawing.Printing;
using FNMES.Service.WebService;
using FNMES.Entity.DTO.ApiData;
using CCS.WebUI;
using FNMES.Utility.ResponseModels;
using FNMES.WebUI.Controllers;
using System.Threading.Tasks;

namespace FNMES.WebUI.Areas.Record.Controllers
{
    [Area("Record")]
    public class TranscodeCellCodeController : BaseController
    {
        TranscodeCellInfoLogic transcodeCellInfoLogic = new TranscodeCellInfoLogic();
        [Route("record/transcodecellcode/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("record/transcodecellcode/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord, string configId, string index, string startDate)
        {
            try
            {
                int totalCount = 0;
                var pageData = transcodeCellInfoLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index);
                var result = new LayPadding<RecordTranscodeCellCode>()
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
                return Content(new LayPadding<RecordTranscodeCellCode>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordTranscodeCellCode>(),
                    count = 0
                }.ToJson());
            }
        }

        [Route("record/transcodecellcode/transcode")]
        [HttpPost]
        public async Task<ActionResult> Transcode(string CellCodes)
        {
            try
            {
                WebServiceContract web = new WebServiceContract();
                TranscodeCellInfoParam param = new TranscodeCellInfoParam();
                param.LineCode = AppSetting.LineCode;
                param.CellCodes = new List<string>() { CellCodes };
                var ret = await web.TranscodeCellInfo(param);
                if (ret.messageType == "S")
                    if (!ret.data.TranscodeCellCodes[0].IsNullOrEmpty())
                        return Success(data: ret.data.TranscodeCellCodes[0].Transcode);
                    else
                        return Error("转码失败",string.Empty);
                else
                    return Error("转码失败", string.Empty);
            }
            catch (Exception E)
            {
                return Error("转码失败", string.Empty);
            }
        }
    }
}
