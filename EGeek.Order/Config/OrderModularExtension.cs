using EGeek.Order.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace EGeek.Order.Config
{
    public static class OrderModularExtension
    {

        public static void Apply(
          IServiceCollection services,
          IConfigurationManager configuration,
          List<Assembly> mediatrAssembly)
        {
            services.AddDbContext<OrderDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("OrderConnection"),
                config => config.MigrationsHistoryTable("__EFMigrationsHistory", "order"));
            });


            mediatrAssembly.Add(typeof(OrderModularExtension).Assembly);
            services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();

        }
    }
}
