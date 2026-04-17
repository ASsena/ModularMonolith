namespace EGeek.Purchase.Infra.ShippingCost
{
    internal record BodyShippingCost(string zipCode, List<BodyItem> Products);
}
