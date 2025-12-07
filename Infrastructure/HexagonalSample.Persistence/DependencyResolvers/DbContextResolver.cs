using HexagonalSample.Persistence.EFData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace HexagonalSample.Persistence.DependencyResolvers
{
    public static class DbContextResolver
    {
        public static IServiceCollection AddDbContextServices(this IServiceCollection services)
        {
            services.AddDbContext<MyContext>((serviceProvider, opt) =>
            {
                var config = serviceProvider.GetRequiredService<IConfiguration>();
                opt.UseSqlServer(config.GetConnectionString("MyConnection"));
            });

            return services;
        }
    }
}
