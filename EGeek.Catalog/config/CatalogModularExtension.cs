using EGeek.Catalog.Infra.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace EGeek.Catalog.config
{
    public static class CatalogModularExtension
    {

        public static void Apply(
            IServiceCollection services,
            ConfigurationManager configuration,
            List<Assembly> mediatrAssembly)
        {
            services.AddDbContext<CatalogDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("CatalogConnection"),
                config => config.MigrationsHistoryTable("__EFMigrationsHistory", "catalog"));
            });


            mediatrAssembly.Add(typeof(CatalogModularExtension).Assembly);

            services.AddScoped<ICatalogRepository, CatalogRepository>();
            services.AddScoped<RoleValidator>();

        }
    }
}
