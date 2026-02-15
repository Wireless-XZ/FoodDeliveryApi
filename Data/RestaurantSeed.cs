using System;
using FoodDelivery.Models;

namespace FoodDelivery.Data;

public static class RestaurantSeed
{
    public static List<Restaurant> Restaurants { get; set; } = new()
    {
        new Restaurant
        {
            Id = 1,
            Name = "Pizza Place",
            Address = "123 Main St",
            Cuisine = "Italian",
            Rating = 4
        },
        new Restaurant
        {
            Id = 2,
            Name = "Sushi Spot",
            Address = "456 Elm St",
            Cuisine = "Japanese",
            Rating = 5
        }
    };
}
