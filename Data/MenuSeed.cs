using System;
using FoodDelivery.Models;

namespace FoodDelivery.Data;

public static class MenuSeed
{
    public static List<Menu> Menus { get; set; } = new()
    {
        new Menu
        {
            Id = 1,
            RestaurantId = "1",
            Name = "Margherita Pizza",
            Description = "Classic pizza with tomato sauce, mozzarella, and basil.",
            Price = 9.99m
        },
        new Menu
        {
            Id = 2,
            RestaurantId = "1",
            Name = "Pepperoni Pizza",
            Description = "Pizza topped with pepperoni slices.",
            Price = 11.99m
        },
        new Menu
        {
            Id = 3,
            RestaurantId = "2",
            Name = "California Roll",
            Description = "Sushi roll with crab, avocado, and cucumber.",
            Price = 8.99m
        },
        new Menu
        {
            Id = 4,
            RestaurantId = "2",
            Name = "Spicy Tuna Roll",
            Description = "Sushi roll with spicy tuna and cucumber.",
            Price = 9.99m
        }
    };
}
