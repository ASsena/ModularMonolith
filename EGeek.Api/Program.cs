using EGeek.Api;
using EGeek.Catalog.config;
using EGeek.Id.Config;
using EGeek.Order.Config;
using EGeek.Purchase.Config;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalException>();
builder.Services.AddProblemDetails();
builder.Services.AddHttpClient();

List<Assembly> mediatrAssembly = [typeof(Program).Assembly];

IdModularExtension.Apply(builder.Services, builder.Configuration, mediatrAssembly);
CatalogModularExtension.Apply(builder.Services, builder.Configuration, mediatrAssembly);
PurchaseModularExtension.Apply(builder.Services, builder.Configuration, mediatrAssembly);
OrderModularExtension.Apply(builder.Services, builder.Configuration, mediatrAssembly);

builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssemblies(mediatrAssembly.ToArray()));

builder.Services.AddAuthentication(x => {   
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

IdConfigApp.Apply(app);
CatalogConfigApp.Apply(app);
PurchaseConfigApp.Apply(app);
OrderConfigApp.Apply(app);

app.UseExceptionHandler();

app.Run();