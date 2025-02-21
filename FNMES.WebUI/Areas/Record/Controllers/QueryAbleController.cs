using FNMES.WebUI.Controllers;
using FNMES.WebUI.Logic.Base;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using FNMES.Utility.ResponseModels;
using FNMES.Utility.Core;
using FNMES.Entity.Record;
using MySqlX.XDevAPI.Relational;
using System.Linq.Expressions;
using System;

namespace FNMES.WebUI.Areas.Record.Controllers
{
    [Area("Record")]
    public class QueryAbleController : BaseController
    {
        public BaseLogic baseLogic  = new BaseLogic();

        [Route("/record/queryable/Index")]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [Route("/record/queryable/getTableList")]
        [HttpPost]
        public ActionResult GetTableList()
        {
            var list = new List<string>() { 
                "接口记录"
            };
            var listTree = new List<TreeSelect>() {
                 new TreeSelect{
                      id = "0",
                      text = "----请先选择工位名称----"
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

        [Route("record/queryable/getrecordapilist")]
        [HttpGet]
        public ActionResult GetRecordApiList(int page, int limit, string keyWord, string start, string end)
        {
            try
            {
                int totalCount = 0;

                Expression<Func<RecordApi, bool>>? express = keyWord.IsNullOrEmpty()? null: (it=>it.Url.Contains(keyWord));
                DateTime startDate = start.IsNullOrEmpty()?  DateTime.Parse(start): DateTime.Today;
                DateTime endDate = end.IsNullOrEmpty()? DateTime.Parse(end) : DateTime.Today.AddDays(1);
                var pageData = baseLogic.GetSplitTableList<RecordApi>(page, limit, ref totalCount, startDate, endDate, express);

                var result = new LayPadding<RecordApi>()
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
                return Content(new LayPadding<RecordApi>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<RecordApi>(),
                    count = 0
                }.ToJson());
            }
        }
    }
}
