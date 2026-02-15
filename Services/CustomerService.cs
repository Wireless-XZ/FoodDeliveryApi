using System;
using FoodDelivery.Common;
using FoodDelivery.Data;
using FoodDelivery.Interfaces;
using FoodDelivery.Models;

namespace FoodDelivery.Services;

public class CustomerService : ICustomerService
{
    public ApiResponse<IEnumerable<Customer>> GetAllCustomers()
    {
        return new ApiResponse<IEnumerable<Customer>>
        {
            Success = true,
            Data = CustomerSeed.Customers,
            Message = Constants.GetAllCustomerSuccessMessage
        };
    }
}
