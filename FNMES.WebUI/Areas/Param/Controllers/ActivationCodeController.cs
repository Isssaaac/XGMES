using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using Newtonsoft.Json;

public class ActivationCodeController : Controller
{
    [Route("/param/activationcode/getlist")]
    [HttpPost]
    public IActionResult GetList(int pageIndex = 1, int pageSize = 10)
    {
        try
        {
            Console.WriteLine($"收到激活码查询请求: pageIndex={pageIndex}, pageSize={pageSize}");

            // 临时测试数据
            var testData = new List<dynamic>()
            {
                new {
                    Id = 1,
                    ActivationCode = "TEST-CODE-12345-ABCDE",
                    ExpireTime = "2026-12-31 23:59:59",
                    Status = "1"
                }
            };

            var result = new
            {
                result = true,
                msg = "success",
                list = testData,
                count = 1
            };

            Console.WriteLine("返回数据: " + JsonConvert.SerializeObject(result));
            return Content(JsonConvert.SerializeObject(result));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"激活码查询异常: {ex.Message}");
            var errorResult = new
            {
                result = false,
                msg = ex.Message,
                list = new List<dynamic>(),
                count = 0
            };
            return Content(JsonConvert.SerializeObject(errorResult));
        }
    }
}