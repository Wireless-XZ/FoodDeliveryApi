using System;
using FoodDelivery.Enums;

namespace FoodDelivery.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RestaurantId { get; set; }
    public List<int> MenuItemIds { get; set; } = new List<int>();
    public decimal TotalPrice { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = null!;
    public int PaymentId { get; set; }
}
