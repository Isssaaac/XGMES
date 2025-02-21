using FNMES.Entity.Param;
using FNMES.Utility.Core;
using FNMES.Utility.Logs;
using FNMES.Utility.PLC;
using FNMES.Utility.ResponseModels;
using FNMES.WebUI.Controllers;
using FNMES.WebUI.Filters;
using FNMES.WebUI.Logic;
using FNMES.WebUI.Logic.Param;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FNMES.WebUI.Areas.Param.Controllers
{
    [HiddenApi]
    [Area("Param")]
    public class PLCController : BaseController
    {
        private readonly ParamPLCLogic paramPLCLogic;

        public PLCController()
        {
            paramPLCLogic = new ParamPLCLogic();
        }

        [Route("/param/plc/index")]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [Route("/param/plc/add")]
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [Route("/param/plc/add")]
        [HttpPost]
        public ActionResult Add(ParamPLC plc)
        {
            var exist = paramPLCLogic.GetByName(plc.Name);
            if (!exist.IsNullOrEmpty())
            {
                Logger.ErrorInfo($"已存在同名<{plc.Name}>PLC");
                return Error($"已存在同名<{plc.Name}>PLC");
            }

            OmronFinsTCPPara para = new OmronFinsTCPPara(plc.Name,plc.IP, Convert.ToInt16(plc.Port), 2000);
            OmronFinsTCPPLC newPlc = new OmronFinsTCPPLC();
            newPlc.Para = para;
            PLCManager.AddPLC(newPlc);

            plc.Status = "1";
            plc.Enable = "1";
            var ret = paramPLCLogic.Insert(plc);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/plc/modify")]
        [HttpGet]
        public IActionResult Modify()
        {
            return View();
        }

        [Route("/param/plc/modify")]
        [HttpPost]
        public ActionResult Modify(ParamPLC plc)
        {
            //var newPLC = paramPLCLogic.GetByName(plc.Name);
            if (int.TryParse(plc.Port, out int port))
            {
                PLCManager.UpdatePLC(plc.Name, plc.IP, port);
                var ret = paramPLCLogic.Update(plc);
                return ret == 1 ? Success() : Error();
            }
            return Error();
        }

        [Route("/param/plc/delete")]
        [HttpPost]
        public ActionResult Delete(string primaryKey)
        {
            var plc = paramPLCLogic.GetByID(primaryKey);
            PLCManager.RemovePLC(plc.Name);
            var ret = paramPLCLogic.Delete(primaryKey);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/plc/getForm")]
        [HttpPost]
        public ActionResult GetForm(string primaryKey)
        {
            var ret = paramPLCLogic.GetByID(primaryKey);
            return Content(ret.ToJson());
        }

        [Route("/param/plc/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize)
        {
            try
            {
                int totalCount = 0;
                List<ParamPLC> pageData = paramPLCLogic.GetList(pageIndex, pageSize, ref totalCount);
                
                var result = new LayPadding<ParamPLC>()
                {
                    result = true,
                    msg = "success",
                    list = pageData,
                    count = totalCount
                };

                return Content(result.ToJson());
            }
            catch(Exception E)
            {
                return Content(new LayPadding<ParamPLC>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<ParamPLC>(),
                    count = 0
                }.ToJson());
            }
        }

        [Route("/param/plc/refresh")]
        [HttpGet]
        public ActionResult refresh()
        {
            List<ParamPLC> newList = paramPLCLogic.Get();
            List<ParamPLC> oldList = new List<ParamPLC>();
            foreach (var plc in PLCManager.PLCs)
            {
                ParamPLC param = new ParamPLC();
                param.CopyMatchingProperties(plc.Value.Para);
                oldList.Add(param);
            }
            var diff = newList.Except(oldList).ToList();
            return Success();
        }

        [Route("/param/plc/status")]
        [HttpGet]
        public IActionResult Status()
        {
            return View();
        }

        [Route("/param/plc/status")]
        [HttpPost]
        public ActionResult getStatus(int pageIndex, int pageSize)
        {
            try
            {
                int totalCount = 0;
                var pageData = paramPLCLogic.GetList(pageIndex, pageSize, ref totalCount);
                foreach (var e in pageData) {
                    e.Status = PLCManager.Get<PLCBase>(e.Name).IsOpen.ToString();
                }

                var result = new LayPadding<ParamPLC>()
                {
                    result = true,
                    msg = "success",
                    list = pageData,
                    count = totalCount
                };

                return Content(result.ToJson());
            }
            catch (Exception E)
            {
                return Content(new LayPadding<ParamPLC>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<ParamPLC>(),
                    count = 0
                }.ToJson());
            }
        }
    }
}
