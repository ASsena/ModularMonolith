using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Catalog.Contract
{
    public record RemoveProductFromStockCommand(string Id, int Quantity, int ShoppingCartId) : IRequest;
}
