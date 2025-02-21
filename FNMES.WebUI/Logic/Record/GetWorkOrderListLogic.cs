using SqlSugar;
using System;
using FNMES.WebUI.Logic.Base;
using FNMES.Entity.Param;
using System.Drawing.Printing;
using System.Collections.Generic;

namespace FNMES.WebUI.Logic.Record
{
    public class GetWorkOrderListLogic : BaseLogic
    {
        public bool insertOrders(List<ParamOrder> models)
        {
            try
            {
                var db = GetInstance();
                //现有的工单号
                var orderNoList = db.Queryable<ParamOrder>().Select(it => it.OrderNo).ToList();
                List<ParamOrder> orders = new List<ParamOrder>();
                foreach (var model in models)
                {
                    if (!orderNoList.Contains(model.OrderNo))
                        orders.Add(model);
                }
                db.Insertable(orders).ExecuteCommand();
                return true;
            }
            catch (Exception ex)
            {
                Logger.ErrorInfo("插入工单失败:", ex);
                return false;
            }
        }
    }
}
