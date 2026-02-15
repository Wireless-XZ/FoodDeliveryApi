using System;
using FoodDelivery.Endpoints;
using FoodDelivery.Enums;
using FoodDelivery.Models;

namespace FoodDelivery.Data;

public static class PaymentSeed
{
    public static List<Payment> Payments { get; set; } = new()
    {
        new Payment
        {
            Id = 1,
            Amount = 21.98m,
            PaymentDate = DateTime.Now.AddDays(-1),
            PaymentMethod = "Credit Card",
            OrderId = 1,
            Status = PaymentStatus.Completed.ToString()
        },
        new Payment
        {
            Id = 2,
            Amount = 8.99m,
            PaymentDate = DateTime.Now.AddHours(-5),
            PaymentMethod = "PayPal",
            OrderId = 2,
            Status = PaymentStatus.Pending.ToString()
        }
    };
}