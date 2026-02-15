using System;

namespace FoodDelivery.Models;

public class Payment
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = null!;
    public int OrderId { get; set; }
    public string Status { get; set; } = null!;
}
