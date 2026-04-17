using EGeek.Purchase.Infra.Migrations;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace EGeek.Purchase.ShoppingCarts
{
    internal class GetShoppingCartResponse
    {
        public decimal Total { get; }
        public List<GetItemResponse> Items { get; set; } = [];

        public GetShoppingCartResponse(ShoopingCart shoppingCart)
        {
            Total = shoppingCart.Total;

            foreach (var item in shoppingCart.Items)
            {
                var itemResponse = new GetItemResponse(
                    item.ProductId, item.ProductName, item.Quantity, item.Price, item.PriceTotal);
                Items.Add(itemResponse);
            }
        }
    }

    internal record GetItemResponse(
        string ProductId, string ProductName, int Quantity, decimal Price, decimal TotalPrice);
}
