using System;
using FoodDelivery.Models;

namespace FoodDelivery.Data;

public static class CustomerSeed
{
    public static List<Customer> Customers { get; set; } = new()
    {
        new Customer
        {
            Id = 1,
            Name = "John Doe",
            Email = "john.doe@example.com",
            Address = "123 Main St, City, Country",
            RoleId = 2
        },
        new Customer
        {
            Id = 2,
            Name = "Jane Smith",
            Email = "jane.smith@example.com",
            Address = "456 Oak St, City, Country",
            RoleId = 2
        }
    };
}
