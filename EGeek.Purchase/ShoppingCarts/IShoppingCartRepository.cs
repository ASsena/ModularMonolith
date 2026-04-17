using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Purchase.ShoppingCarts
{
    internal interface IShoppingCartRepository
    {

        public Task Save(ShoopingCart shoppingCart);
        public Task<ShoopingCart?> GetBy(string email, Status status);
        public Task Commit();
    }
}
