namespace EGeek.Catalog.Products
{
    internal record GetProductResponse(
        string Id, string Name,string Descritpion,
        decimal Price, int QuantityInStock, 
        int WeightInGrams, int HeightInCentimeters, int WeightInCentimeters);
}
