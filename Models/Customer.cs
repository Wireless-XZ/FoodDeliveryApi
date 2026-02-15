using System;

namespace FoodDelivery.Models;

public class Customer : User
{
    public string Address { get; set; } = null!;
}
