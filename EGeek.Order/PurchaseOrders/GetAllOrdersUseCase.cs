using EGeek.Order.Database;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Order.PurchaseOrders
{
    internal class GetAllOrdersUseCase
    {
        public static async Task<Ok<IEnumerable<GetOrderResponse>>> Action(IPurchaseOrderRepository repository)
        {
            Console.WriteLine("Bateu no get all");
            var orders = await repository.GetAll();

            orders.ForEach(e => Console.WriteLine($"Order ID: {e.Id}"));

            var response = orders.Select(
                o => new GetOrderResponse(
                    o.Id, 
                    o.CreatedAt, 
                    o.Status.ToString(), 
                    o.PurchaserEmail, 
                    o.ZipCodeShipping));

            return TypedResults.Ok(response);

        }
    }
}
