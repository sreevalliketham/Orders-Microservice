using DataAccess_Layer.RepositoryContracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess_Layer.Repositories;
using DataAccess_Layer.Context;
using Microsoft.EntityFrameworkCore;
namespace DataAccess_Layer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
        {

            string connectionStringTemplate = configuration.GetConnectionString("DefaultConnection")!;
            string connectionString = connectionStringTemplate
                .Replace("$SQLSERVER_HOST", Environment.GetEnvironmentVariable("SQLSERVER_HOST") ?? "localhost")
                .Replace("$SQLSERVER_PORT", Environment.GetEnvironmentVariable("SQLSERVER_PORT") ?? "localhost")
                .Replace("$SQLSERVER_DB", Environment.GetEnvironmentVariable("SQLSERVER_DB") ?? "localhost")
                .Replace("$SQLSERVER_USER", Environment.GetEnvironmentVariable("SQLSERVER_USER") ?? "localhost")
                .Replace("$SQLSERVER_PASSWORD", Environment.GetEnvironmentVariable("SQLSERVER_PASSWORD") ?? "localhost") 
                 + "Encrypt=False;TrustServerCertificate=True;";


            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(connectionString, sql =>
                {
                    sql.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                });
            });
            services.AddScoped<IOrdersRepository, OrdersRepository>();

            return services;
        }
    }
}
