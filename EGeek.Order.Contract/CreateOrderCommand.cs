using MediatR;
using System.Net;

namespace EGeek.Order.Contract
{
    public record CreateOrderCommand(string PurchaserEmail, string ZipCodeShipping, List<OrderProduct> Products)
        : IRequest;
}
