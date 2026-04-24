using System;
using Microsoft.AspNetCore.Mvc;
using FNMES.WebUI.Filters;
using FNMES.Utility.ResponseModels;
using FNMES.Utility.Core;
using FNMES.Utility.Operator;
using FNMES.WebUI.Controllers;
using FNMES.WebUI.Logic.Param;
using FNMES.WebUI.Logic;
using FNMES.Entity.Param;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using FNMES.Utility.Network;
using FNMES.WebUI.API;
using FNMES.Entity.DTO.ApiParam;
using FNMES.WebUI.Logic.Sys;
using FNMES.Entity.Sys;
using FNMES.Entity.DTO.ApiData;
using System.Linq;
using SqlSugar;
using FNMES.Entity.Record;
using FNMES.Utility.ResponseModels;
using FNMES.Service.WebService;
using CCS.WebUI;
using System.Threading.Tasks;

namespace MES.WebUI.Areas.Param.Controllers
{
    [Area("Param")]
    [HiddenApi]
    public class OrderController : BaseController
    {
        private readonly ParamOrderLogic orderLogic;

        public OrderController()
        {
            orderLogic = new ParamOrderLogic();
        }


        [Route("param/order/index")]
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }


        [Route("param/order/index")]
        [HttpPost]
        public ActionResult Index(int pageIndex, int pageSize, string keyWord, string index)
        {
            try
            {
                int totalCount = 0;
                var pageData = orderLogic.GetList(pageIndex, pageSize, keyWord, ref totalCount, index);
                var result = new LayPadding<ParamOrder>()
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
                return Content(new LayPadding<ParamOrder>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<ParamOrder>(),
                    count = 0
                }.ToJson());
            }
        }


        [Route("param/order/detail")]
        [HttpGet, AuthorizeChecked]
        public ActionResult Detail()
        {
            return View();
        }

        [Route("param/order/data")]
        [HttpGet]
        public ActionResult Data()
        {
            return View();
        }


        [Route("param/order/getOrder")]
        [HttpPost]
        public async Task< ActionResult> GetOrder()
        {
            try
            {
                GetWorkOrderListParam param = new GetWorkOrderListParam();
                param.LineCode = AppSetting.LineCode;
                param.StationCode = "P12_Z150_1";
                param.States = new List<int>() { 3 };
                WebServiceContract web = new WebServiceContract();
                var ret = await web.GetWorkOrderList(param);
                if (ret.messageType == "S")
                    return Success();
                else
                    return Error();
            }
            catch (Exception E)
            {
                return Error();
            }
        }

    }
}
