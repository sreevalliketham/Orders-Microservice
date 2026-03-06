using BusinessAccessLayer.Mappers;
using BusinessAccessLayer.ServiceContracts;
using BusinessAccessLayer.Validators;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessAccessLayer.Services;
using BusinessAccessLayer.ServiceContracts;
using BusinessAccessLayer.Mappers;
using BusinessAccessLayer.Validators;   
namespace BusinessAccessLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
        {
            //TO DO: Add business logic layer services into the IoC container

            services.AddValidatorsFromAssemblyContaining<OrderAddRequestValidator>();

            services.AddAutoMapper(typeof(OrderAddRequestToOrderMappingProfile).Assembly);

            services.AddScoped<IOrdersService, OrderServices>();
            return services;
        }
    }
}
