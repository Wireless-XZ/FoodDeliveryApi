using System;
using FoodDelivery.Interfaces;
using FoodDelivery.Services;

namespace FoodDelivery.Extensions;

public static class ServiceCollectionExtension
{
    public static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
    }
}
