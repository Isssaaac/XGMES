using FNMES.Entity.DTO.ApiData;
using FNMES.Entity.Param;
using FNMES.Utility.Core;
using FNMES.Utility.Logs;
using FNMES.Utility.PLC;
using FNMES.Utility.ResponseModels;
using FNMES.WebUI.Controllers;
using FNMES.WebUI.Filters;
using FNMES.WebUI.Logic.Param;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FNMES.WebUI.Areas.Param.Controllers
{
    [HiddenApi]
    [Area("Param")]
    public class PLCRegisterController : BaseController
    {
        private readonly ParamPLCRegisterLogic paramPLCRegisterLogic;
        private readonly ParamPLCLogic paramPLCLogic;
        private readonly ParamRouteLogic paramRouteLogic;

        public PLCRegisterController()
        {
            paramPLCRegisterLogic = new ParamPLCRegisterLogic();
            paramPLCLogic = new ParamPLCLogic();
            paramRouteLogic = new ParamRouteLogic();
        }

        [Route("/param/plcregister/index")]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [Route("/param/plcregister/add")]
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [Route("/param/plcregister/PositionAdd")]
        [HttpGet]
        public IActionResult PositionAdd()
        {
            return View();
        }

        [Route("/param/plcregister/PositionAdd")]
        [HttpPost]
        public ActionResult PositionAdd(string PLCName, string PositionName)
        {
            //PLC请求上料握手
            //PLC请求上料BUSY
            //PLC请求上料类型
            //PLC请求上料工序
            //PLC请求出料握手
            //PLC请求出料BUSY
            //Agv请求进入
            //Agv已进入
            //Agv请求出去
            //Agv已出去
            List<ParamPLCRegister> list = new List<ParamPLCRegister>();
            List<string> regName = new List<string>() {
                "_PLC请求上料握手",
                "_PLC请求上料BUSY",
                "_PLC请求上料类型",
                "_PLC请求上料工序",
                "_PLC请求岀料握手",
                "_PLC请求出料BUSY",
                "_Agv请求进入",
                "_Agv请求出去",
                "_Agv已进入",
                "_Agv已出去",
            };
            foreach (var e in regName)
            {
                ParamPLCRegister reg = new ParamPLCRegister();
                reg.Name = PositionName + e;
                reg.Length = "1";
                reg.Register = "";
                reg.PLCName = PLCName;
                list.Add(reg);
            }
            var ret = paramPLCRegisterLogic.InsertUnique(list);
            return ret >=0 ? Success():Error();
        }

        [Route("/param/plcregister/add")]
        [HttpPost]
        public ActionResult Add(ParamPLCRegister plc)
        {
            List<ParamPLCRegister> plcs = new List<ParamPLCRegister>();
            plcs.Add(plc); 
            var ret = paramPLCRegisterLogic.InsertUnique(plcs);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/plcregister/modify")]
        [HttpGet]
        public IActionResult Modify()
        {
            return View();
        }

        [Route("/param/plcregister/modify")]
        [HttpPost]
        public ActionResult Modify(ParamPLCRegister plc)
        {
            var ret = paramPLCRegisterLogic.Update(plc);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/plcregister/getPositionNameEnum")]
        [HttpPost]
        public ActionResult GetPositionNameEnum()
        {
            var list = paramRouteLogic.GetTableList<ParamRoute>().Select(x => x.RegisterName).ToList();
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

        [Route("/param/plcregister/read")]
        [HttpGet]
        public ActionResult Read(string register, string plcName, string length)
        {
            short[] value;
            var ret = new AjaxResult(ResultType.Success, "恭喜你，操作成功", "");
            if (int.TryParse(length, out int len))
            {
                PLCManager.Get<OmronFinsTCPPLC>(plcName).ReadRegister(register, len, out value);
                ret = new AjaxResult(ResultType.Success, "恭喜你，操作成功", JsonConvert.SerializeObject(value));
            }
            else
                ret = new AjaxResult(ResultType.Error, "失败", "");


            return Content(ret.ToJson());
        }

        [Route("/param/plcregister/refresh")]
        [HttpGet]
        public ActionResult refresh(string plcname)
        {
            foreach (var plc in PLCManager.PLCs)
            {
                var plcRegisterList = paramPLCRegisterLogic.GetList(plc.Value.Para.Name);
                foreach (var register in plcRegisterList)
                {
                    plc.Value.Para.AddMemory(register.Name, register.Register,RegisterType.Int16,int.Parse(register.Length), string.Empty);
                }
            }
            var names = PLCManager.Get<PLCBase>(plcname).Para.GetMemoryName();
            var ret = new AjaxResult(ResultType.Success, "恭喜你，操作成功", JsonConvert.SerializeObject(names));

            return Content(ret.ToJson());
        }

        [Route("/param/plcregister/delete")]
        [HttpPost]
        public ActionResult Delete(string primaryKey,string plcname)
        {
            var register = paramPLCRegisterLogic.GetTableList<ParamPLCRegister>().Where(it=>it.Id == long.Parse(primaryKey)).First();
            PLCManager.Get<PLCBase>(plcname).Para.RemoveMemory(register.Register);
            var ret = paramPLCRegisterLogic.Delete(primaryKey);
            return ret == 1 ? Success() : Error();
        }

        [Route("/param/plcregister/getForm")]
        [HttpPost]
        public ActionResult GetForm(string primaryKey)
        {
            ParamPLCRegister ret = paramPLCRegisterLogic.GetByID(primaryKey);
            return Content(ret.ToJson());
        }

        [Route("/param/plcregister/getlist")]
        [HttpPost]
        public ActionResult GetList(string plcName, int pageIndex, int pageSize)
        {
            try
            {
                int totalCount = 0;
                var pageData = paramPLCRegisterLogic.GetList(plcName, pageIndex, pageSize, ref totalCount);

                var result = new LayPadding<ParamPLCRegister>()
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
                return Content(new LayPadding<ParamPLCRegister>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<ParamPLCRegister>(),
                    count = 0
                }.ToJson());
            }
        }

        [Route("/param/plcregister/getListTreeSelect")]
        [HttpPost]
        public ActionResult GetListTreeSelect()
        {
            List<string> list = paramPLCLogic.Get().Select(it=>it.Name).ToList();
            var listTree = new List<TreeSelect>() {
                 new TreeSelect{
                      id = "0",
                      text = "----请先选择plc----"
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


        [Route("/param/plcregister/write")]
        [HttpGet]
        public ActionResult Write(string primaryKey,string register)
        {
            return View();
        }

        public class PlcWrite
        {
            public string PLCName { get; set; }
            public string Register { get; set; }
            public string Value { get; set; }
        }

        [Route("/param/plcregister/write")]
        [HttpPost]
        public ActionResult Write(PlcWrite plcWrite)
        {
            short value = short.Parse(plcWrite.Value); // 单个 short 变量  
            short[] array = new short[] { value }; // 转换为数组  .;
            PLCManager.Get<OmronFinsTCPPLC>(plcWrite.PLCName).WriteRegister(plcWrite.Register, 1, array);
            return Success();
        }

        [Route("/param/plcregister/batch")]
        [HttpGet]
        public IActionResult Batch()
        {
            return View();
        }

        public class BatchRead
        {
            public string Name { get; set; }
            public string Register { get; set; }
            public string Value { get; set; }
            public bool Result { get; set; }
        }

        [Route("/param/plcregister/batch")]
        [HttpPost]
        public ActionResult Batch(string PLCName, int pageIndex, int pageSize)
        {
            try
            {
                int totalCount = 0;
                bool readResult = PLCManager.readValues(PLCName, out Dictionary<string, List<short>> values);

                List<BatchRead> batchReads = new List<BatchRead>(); 

                foreach (var e in values)
                { 
                    BatchRead batchRead = new BatchRead();
                    batchRead.Name = e.Key;
                    PLCManager.regNameToReg(PLCName, batchRead.Name, out string reg);
                    batchRead.Register = reg;
                    batchRead.Result = readResult;
                    batchRead.Value = JsonConvert.SerializeObject(e.Value);
                    batchReads.Add(batchRead);
                }

                var result = new LayPadding<BatchRead>()
                {
                    result = true,
                    msg = "success",
                    list = batchReads,
                    count = totalCount
                };

                return Content(result.ToJson());
            }
            catch (Exception E)
            {
                return Content(new LayPadding<BatchRead>()
                {
                    result = false,
                    msg = E.Message,
                    list = new List<BatchRead>(),
                    count = 0
                }.ToJson());
            }
        }
    }
}
