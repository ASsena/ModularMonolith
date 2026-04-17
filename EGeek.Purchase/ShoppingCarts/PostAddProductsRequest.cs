using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Purchase.ShoppingCarts
{
    internal record PostAddProductsRequest(string ProductId, int Quantity);
}
