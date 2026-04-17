using EGeek.Purchase.Checkout;
using EGeek.Purchase.Infra.Database;
using EGeek.Purchase.Infra.Payment;
using EGeek.Purchase.Infra.ShippingCost;
using EGeek.Purchase.ShoppingCarts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace EGeek.Purchase.Config
{
    public class PurchaseModularExtension
    {
        public static void Apply(
            IServiceCollection services,
            ConfigurationManager configuration,
            List<Assembly> mediatrAssembly)
        {

            services.AddDbContext<PurchaseDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("PurchaseConnection"),
                config => config.MigrationsHistoryTable("__EFMigrationsHistory", "purchase")
            ));

            mediatrAssembly.Add(typeof(PurchaseModularExtension).Assembly);
           
            services.AddScoped<IShippingCost, ShippingCostApi>();
            services.AddScoped<IPayment, PaymentApi>();
            services.AddScoped<IShoppingCartRepository, ShoppingCartRepository>();
        }

    }   
}
