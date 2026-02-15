using System;
using FoodDelivery.Models;

namespace FoodDelivery.Data;

public static class DriverSeed
{
    public static List<Driver> Drivers { get; set; } = new()
    {
        new Driver
        {
            Id = 1,
            Name = "Mike Johnson",
            Email = "mike.johnson@example.com",
            VehicleDetails = "Honda Civic, Red",
            RoleId = 3
        },
        new Driver
        {
            Id = 2,
            Name = "Emily Davis",
            Email = "emily.davis@example.com",
            VehicleDetails = "Toyota Camry, Blue",
            RoleId = 3
        }
    };

}
