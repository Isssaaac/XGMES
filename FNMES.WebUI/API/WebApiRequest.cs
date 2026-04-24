using FNMES.Utility.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace FNMES.Utility.Network
{
    /*<div class="layui-inline">
                <label class="layui-form-label label-required">产品类型</label>
                <div class="layui-input-inline">
                    <select lay-ignore name = "productType" class="select2" id="productType" style="width: 250px;height: 30px;" lay-verify="required"></select>
                </div>
            </div>
    */
    /// <summary>
    /// 本框架通信使用
    /// </summary>
    public class WebApiRequest
    {

        public static RetMessage<T> DoGet<T>(string url, Dictionary<string, string> parms, int? timeout = 15000) where T : new()
        {
            try
            {
                string ret = HttpUtils.DoGet(url, parms, timeout);
                if (ret.IsNullOrEmpty())
                    return null;
                return ret.ToObject<RetMessage<T>>();
            }
            catch
            {
                return null;
            }
        }

        public static RetMessage<T> DoPostForm<T>(string url, Dictionary<string, string> parms, int? timeout = 15000) where T : new()
        {
            try
            {
                string ret = HttpUtils.DoPost(url, parms, timeout);
                if (ret.IsNullOrEmpty())
                    return null;
                return ret.ToObject<RetMessage<T>>();
            }
            catch
            {
                return null;
            }
        }

        public static RetMessage<T> DoPostJson<T>(string url, object data, int? timeout = 15000) where T : new()
        {
            try
            {
                //此处需要增加接口访问记录 TODO
                string ret = HttpUtils.DoPostData(url, data.ToJson(), "application/json", timeout);
                if (ret.IsNullOrEmpty())
                    return null;
                return ret.ToObject<RetMessage<T>>();
            }
            catch
            {
                return null;
            }
        }
        public static string DoPostJson(string url, object data, int? timeout = 15000) 
        {
            string ret;
            try
            {
                ret = HttpUtils.DoPostData(url, data.ToJson(), "application/json", timeout);
                if (ret.IsNullOrEmpty())
                    return ""; 
                return ret;
            }
            catch (TimeoutException)
            {
                ret = "超时";
                return ret;
            }
            catch (WebException ex) when (ex.Status == WebExceptionStatus.Timeout)
            {
                ret = "异常";
                return ret;
            }
            catch (Exception ex)
            {
                return $"发生错误: {ex.Message}";
            }
            //catch
            //{
            //     return "";
            // }
        }

        public static string DoPostJsonData(string url, string jsonData, int? timeout = 15000)
        {
            try
            {
                string ret = HttpUtils.DoPostData(url, jsonData, "application/json", timeout);
                if (ret.IsNullOrEmpty())
                    return "";
                return ret;
            }
            catch
            {
                return "";
            }
        }

        //////////////////////////////////////////////异步方法///////////////////////////////////////////////
        public static async Task<string> DoPostJsonAsync(string url, object data, int? timeout = 15000)
        {
            string ret;
            try
            {
                var json_data = data.ToJson();
                ret = await HttpUtils.DoPostDataAsync(url, json_data, "application/json", timeout);
                if (ret.IsNullOrEmpty())
                    return "";
                return ret;
            }
            catch (TimeoutException)
            {
                ret = "超时";
                return ret;
            }
            catch (WebException ex) when (ex.Status == WebExceptionStatus.Timeout)
            {
                ret = "异常";
                return ret;
            }
            catch (Exception ex)
            {
                return $"发生错误: {ex.Message}";
            }
        }
    }


    [DataContract]
    public class RetMessage<T> 
    {
        
        [DataMember]
        public string messageType { get; set; }
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public T data { get; set; }
        public RetMessage()
        {
            data = default(T);
            messageType = "";
            message = "";
        }

        public RetMessage( T data,string messageType = "", string message = "")
        {
            this.messageType = messageType;
            this.message = message;
            this.data = data;
        }

        public RetMessage<T> ErrorMessage(string message)
        {
            this.messageType = RetCode.Error;
            this.message = message;
            return this;
        }
        //public RetMessage() 
        //{ 
        //    this.data = new T();
        //}
    }

    public class RetCode
    {
        public const string Success = "S"; //成功
        public const string Error = "E";  // 异常
        public const string Ng = "N";   //客户MES返回产品NG
        public const string Repair = "R";
    }
}
