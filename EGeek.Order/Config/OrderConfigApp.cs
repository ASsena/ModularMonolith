using EGeek.Order.PurchaseOrders;
using Microsoft.AspNetCore.Builder;
using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Order.Config
{
    public class OrderConfigApp
    {
        public static void Apply(WebApplication app)
        {
            app.MapGet("/v1/orders", GetAllOrdersUseCase.Action);
       
        }
    }
}
