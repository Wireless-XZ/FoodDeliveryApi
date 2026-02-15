using System;
using FoodDelivery.Common;
using FoodDelivery.Models;

namespace FoodDelivery.Interfaces;

public interface ICustomerService
{
    public ApiResponse<IEnumerable<Customer>> GetAllCustomers();
}
