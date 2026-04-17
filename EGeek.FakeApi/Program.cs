var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/process-payment", (PaymentData request) =>
{
    var (approved, message) = ProcessPayment(request);
    return Results.Json(new { approved, message });

    (bool approved, string message) ProcessPayment(PaymentData request)
    {
        if (request.Amount <= 0)
        {
            return (false, "Invalid amount");
        }
        if (request.CardNumber.Length != 16)
        {
            return (false, "Invalid card number");
        }
        if (request.ExpirationDate < DateTime.Now)
        {
            return (false, "Invalid expiration date");
        }

        return (true, "Payment approved");
    }
});

app.MapPost("/calculate-shipping", (ShippingData request) =>
{
    var random = new Random();
    var totalCost = 0;
    foreach(var item in request.Products)
    {
        totalCost += random.Next(5, 20);
    }
    return Results.Json(new { cost = totalCost });

});




app.Run();

public class PaymentData
{
    public decimal Amount { get; set; }
    public string CardNumber { get; set; }
    public string CardHolderName { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string Cvv { get; set; }
}

public class ShippingData
{
    public string ZipCode { get; set; }
    public List<ProductData> Products { get; set; }

}
public class ProductData
{
    public int WeightInGrams { get; set; }
    public int HeightInCentimeters { get; set; }
    public int WidthInCentimeters { get; set; }
    public int LengthInCentimeters { get; set; }

}