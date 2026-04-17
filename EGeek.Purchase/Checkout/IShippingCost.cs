using EGeek.Catalog.Contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Purchase.Checkout
{
    internal interface IShippingCost
    {

        Task<decimal> GetCost(List<GetProductResponse> products, string zipCode);
    }
}
