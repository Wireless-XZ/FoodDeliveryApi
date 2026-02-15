using System;
using FoodDelivery.Models;

namespace FoodDelivery.Data;

public static class RoleSeed
{
    public static List<Role> Roles { get; set; } = new()
    {
        new Role
        {
            Id = 1,
            Name = "Admin"
        },
        new Role
        {
            Id = 2,
            Name = "Customer"
        },
        new Role
        {
            Id = 3,
            Name = "Driver"
        },
    };
}
