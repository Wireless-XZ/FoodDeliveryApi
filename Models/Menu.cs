using System;

namespace FoodDelivery.Models;

public class Menu
{
    public int Id { get; set; }
    public string RestaurantId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
}
