namespace EGeek.Order.PurchaseOrders
{
    internal record GetOrderResponse(int Id, DateTime CreatedAt, string Status, string PurchaseEmail, string ZipCodeShipping);
}
