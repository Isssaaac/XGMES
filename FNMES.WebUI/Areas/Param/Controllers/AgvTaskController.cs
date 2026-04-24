using Microsoft.AspNetCore.Mvc;
using System;
using FNMES.WebUI.Logic.Param;
using FNMES.WebUI.Logic.Record;
using FNMES.Utility.ResponseModels;
using FNMES.Entity.Param;
using FNMES.Entity.Record;
using FNMES.Utility.Core;
using System.Collections.Generic;
using FNMES.Service.WebService;
using FNMES.WebUI.Controllers;
using FNMES.Entity.DTO.ApiData;
using FNMES.WebUI.API.agv;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.ServiceModel.Channels;
using MySqlX.XDevAPI.Relational;
using System.Linq.Expressions;
using FNMES.Utility.Network;
using System.Linq;
using System.Threading.Tasks;

namespace FNMES.WebUI.Areas.Param.Controllers
{
    [Area("Param")]
    public class AgvTaskController : BaseController
    {
        AgvTaskLogic agvTaskLogic = new AgvTaskLogic();
        ParamRouteLogic paramRouteLogic = new ParamRouteLogic();
        ParamRecipeLogic paramRecipeLogic = new ParamRecipeLogic();

        [Route("/param/agvtask/index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("/param/agvtask/asktarget")]
        [HttpGet]
        public IActionResult AskTarget()
        {
            return View();
        }

        [Route("/param/agvtask/asktarget")]
        [HttpPost]
        public ActionResult AskTarget(AskTargetParam data)
        {
            AgvController agvController = new AgvController();
            string json =Newtonsoft.Json.JsonConvert.SerializeObject(data);
            var ret = agvController.AskTarget(json);
            if (ret.Result == "0")
            {
                return Success();
            }
            else
                return Error( $"失败,错误信息:{ret.Msg}") ;
        }

        [Route("/param/agvtask/task")]
        [HttpGet]
        public IActionResult task()
        {
            return View();
        }

        [Route("/param/agvtask/task")]
        [HttpPost]
        public ActionResult task(AgvTaskDeliverParamEx data)
        {
            WebServiceContract webServiceContract = new WebServiceContract();
            data.region = data.region == "0" ? "" : data.region;
            data.target = data.target == "0" ? "" : data.target;
            data.ng = data.ng.IsNullOrEmpty()? "0" : "1";
            var ret = webServiceContract.AgvTaskDeliver(data);
            return ret.data.Result == "0" ? Success($"操作成功，任务号为{ret.data.DataEx}") : Error();
        }

        [Route("/param/agvtask/modify")]
        [HttpGet]
        public IActionResult Modify()
        {
            return View();
        }

        [Route("/param/agvtask/modify")]
        [HttpPost]
        public IActionResult Modify(RecordAgvTask data)
        {
            var ret = agvTaskLogic.UpdateSplitTable(data);
            if (ret >= 0)
            {
                return Success();
            }
            else
                return Error();
        }

        [Route("/param/agvtask/taskstaticlib")]
        [HttpGet]
        public ActionResult taskStaticLib()
        {
            return View();
        }

        [Route("/param/agvtask/taskstaticlib")]
        [HttpPost]
        public async Task<ActionResult> taskStaticLib(AgvStaticLibTaskDeliverParam data)
        {
            switch (data.callType)
            {
                case "下料":
                    data.callType = "1";
                    break;
                case "上料":
                    data.callType = "2";
                    break;
                default:
                    return Error("下发类型错误");
            }
            WebServiceContract web = new WebServiceContract();
            var ret = await web.AgvStaticLibTaskDeliver(data);
            return ret.messageType == "S"? Success() : Error();
        }

        [Route("/param/agvtask/getAccessTypeList")]
        [HttpPost]
        public ActionResult GetAccessTypeList()
        {
            List<string> list = new List<string>() { "请求进入_I", "已进入_I1","请求离开_O","已离开_O1" };
            var listTree = new List<TreeSelect>() {
                 new TreeSelect{
                      id = "0",
                      text = "----请先选择位置类型----"
                 }
            };
            foreach (var item in list)
            {
                TreeSelect model = new()
                {
                    id = item,
                    text = item
                };
                listTree.Add(model);
            }
            return Content(listTree.ToJson());
        }

        //[Route("/param/agvtask/getAgvCurtainCode")]
        //[HttpPost]
        //public ActionResult GetAgvCurtainCode()
        //{
        //    List<string> list = new List<string>() { "请求进入", "已离开" };
        //    var listTree = new List<TreeSelect>() {
        //         new TreeSelect{
        //              id = "0",
        //              text = "----请先选择位置类型----"
        //         }
        //    };
        //    foreach (var item in list)
        //    {
        //        TreeSelect model = new()
        //        {
        //            id = item,
        //            text = item
        //        };
        //        listTree.Add(model);
        //    }
        //    return Content(listTree.ToJson());
        //}

        [Route("/param/agvtask/askcurtain")]
        [HttpGet]
        public ActionResult askCurtain()
        {
            return View();
        }

        [Route("/param/agvtask/askcurtain")]
        [HttpPost]
        public ActionResult askCurtain(string gratingNo, string passType,string accessType)
        {
            AskCurtainParam data = new AskCurtainParam();
            data.accessType = accessType;
            //data.gratingNo = gratingNo + passType;
            AgvController agvController = new AgvController();
            switch (data.accessType)
            {
                case "请求进入_I":
                    data.accessType = "1";
                    data.gratingNo = gratingNo + "_I";
                    break;
                case "已进入_I1":
                    data.accessType = "2";
                    data.gratingNo = gratingNo + "_I1";
                    break;
                case "请求离开_O":
                    data.accessType = "1";
                    data.gratingNo = gratingNo + "_O";
                    break;
                case "已离开_O1":
                    data.accessType = "2";
                    data.gratingNo = gratingNo + "_O1";
                    break;
                default:
                    return Error($"失败,请求类型:{data.accessType}错误");
            }
            
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            var ret = agvController.AskCurtain (json);
            if (ret.Result == "0")
            {
                return Success();
            }
            else
                return Error($"失败,错误信息:{ret.Msg}");
        }

        [Route("/param/agvtask/getstaticlibstatus")]
        [HttpPost]
        public ActionResult getStaticLibStatus()
        {
            AgvController agvController = new AgvController();
            var ret = agvController.GetStaticLibStatus();
            if (ret.Result == "0")
            {
                return  Success( "读取完成", ret.Data);
            }
            else
                return Error($"失败,错误信息:{ret.Msg}");
        }

        [Route("param/agvtask/getlist")]
        [HttpPost]
        public ActionResult GetList(int pageIndex, int pageSize, string keyWord , string index,string flag)
        {
            try
            {
                int totalCount = 0;

                var pageData = agvTaskLogic.GetSList(pageIndex, pageSize, ref totalCount, index, keyWord,flag);
                var result = new LayPadding<RecordAgvTask>()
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
                return Content(new LayPadding<RecordAgvTask>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordAgvTask>(),
                    count = 0
                }.ToJson());
            }
        }

        [Route("/param/agvtask/getForm")]
        [HttpPost]
        public ActionResult GetForm(string primaryKey)
        {
            var ret = agvTaskLogic.GetSplitTableRowByID<RecordAgvTask>(primaryKey);
            AskTargetParam param = new AskTargetParam();
            param.CopyMatchingProperties(ret);
            return Content(param.ToJson());
        }

        [Route("/param/agvtask/getModifyForm")]
        [HttpPost]
        public ActionResult GetModifyForm(string primaryKey)
        {
            var ret = agvTaskLogic.GetSplitTableRowByID<RecordAgvTask>(primaryKey);
            return Content(ret.ToJson());
        }

        [Route("/param/agvtask/delete")]
        [HttpPost]
        public ActionResult Delete(string primaryKey)
        {
            var ret = agvTaskLogic.DeleteSplitTableRowByID<RecordAgvTask>(primaryKey);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/agvtask/getListTreeSelect")]
        [HttpPost]
        public ActionResult GetListTreeSelect(int IsStation)
        {
            if(IsStation == 1)
            { 
            List<string> list = paramRouteLogic.GetTableList<ParamRoute>().Select(it => it.RegisterName).Distinct().ToList();
            var listTree = new List<TreeSelect>() {
                 new TreeSelect{
                      id = "0",
                      text = "----请先选择工位----"
                 }
            };
            foreach (var item in list)
            {
                TreeSelect model = new()
                {
                    id = item,
                    text = item
                };
                listTree.Add(model);
            }
            return Content(listTree.ToJson());
            }
            else if (IsStation == 2)
            {
                List<string> list = paramRouteLogic.GetTableList<ParamRoute>().Select(it => it.ProcessCode).Distinct().ToList();
                var listTree = new List<TreeSelect>() {
                 new TreeSelect{
                      id = "0",
                      text = "----请先选择工序----"
                    }
                };
                foreach (var item in list)
                {
                    TreeSelect model = new()
                    {
                        id = item,
                        text = item
                    };
                    listTree.Add(model);
                }
                return Content(listTree.ToJson());
            }
            else
                return Error();
        }

        [Route("/param/agvtask/getListTypeSelect")]
        [HttpPost]
        public ActionResult GetListTypeSelect()
        {
            List<string> list = paramRecipeLogic.GetTableList<ParamRecipe>().Select(it => it.Name).Distinct().ToList();
            var listTree = new List<TreeSelect>() {
                new TreeSelect{
                    id = "0",
                    text = "----请先选择类型----"
                }
            };
            foreach (var item in list)
            {
                TreeSelect model = new()
                {
                    id = item,
                    text = item
                };
                listTree.Add(model);
            }
            return Content(listTree.ToJson());
        }

        [Route("/param/agvtask/getListCallSelect")]
        [HttpPost]
        public ActionResult GetListCallSelect()
        {
            //1.下料（线体-静置库）
            //2.上料（所有产品时间顺序）
            List<string> list =new List<string>() { "下料", "上料" };
            var listTree = new List<TreeSelect>() {
                 new TreeSelect{
                      id = "0",
                      text = "----请先选择类型----"
                 }
            };
            foreach (var item in list)
            {
                TreeSelect model = new()
                {
                    id = item,
                    text = item
                };
                listTree.Add(model);
            }
            return Content(listTree.ToJson());
        }
    }
}
