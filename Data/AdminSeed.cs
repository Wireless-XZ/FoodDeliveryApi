using System;
using FoodDelivery.Models;

namespace FoodDelivery.Data;

public static class AdminSeed
{
    public static List<Admin> Admins { get; set; } = new()
    {
        new Admin
        {
            Id = 1,
            Name = "Admin User",
            Email = "admin@example.com",
            Password = "admin123",
            RoleId = 1,
            AdminCode = "ADMIN001"
        }
    };
}
