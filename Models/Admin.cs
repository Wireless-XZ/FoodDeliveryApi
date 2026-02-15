using System;

namespace FoodDelivery.Models;

public class Admin : User 
{
    public string AdminCode { get; set; } = null!;
}
