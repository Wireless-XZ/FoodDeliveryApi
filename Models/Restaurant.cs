using System;
using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Models;

public class Restaurant
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Cuisine { get; set; } = null!;

    [Range(1, 5)]
    public int Rating { get; set; }
}
