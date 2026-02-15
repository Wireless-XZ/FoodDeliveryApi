using System;
using FoodDelivery.Enums;
using FoodDelivery.Models;

namespace FoodDelivery.Data;

public static class OrderSeed
{
    public static List<Order> Orders { get; set; } = new()
    {
        new Order
        {
            Id = 1,
            UserId = 2,
            RestaurantId = 1,
            MenuItemIds = new List<int> { 1, 2 },
            TotalPrice = 21.98m,
            OrderDate = DateTime.Now.AddDays(-1),
            Status = OrderStatus.Placed.ToString()
        },
        new Order
        {
            Id = 2,
            UserId = 2,
            RestaurantId = 2,
            MenuItemIds = new List<int> { 3 },
            TotalPrice = 8.99m,
            OrderDate = DateTime.Now.AddHours(-5),
            Status = OrderStatus.Preparing.ToString()
        }
    };
}
