using System;
using FoodDelivery.Data;
using FoodDelivery.Interfaces;

namespace FoodDelivery.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this WebApplication app)
    {
        app.MapGet("/restaurants", (ICustomerService customerService) =>
        {
            return Results.Ok(customerService.GetAllCustomers());
        }).WithName("GetRestaurants");

        app.MapGet("/restaurants/{id}", (int id) =>
        {
            var restaurant = RestaurantSeed.Restaurants.FirstOrDefault(r => r.Id == id);
            return restaurant is not null ? Results.Ok(restaurant) : Results.NotFound();
        }).WithName("GetRestaurantById");
    }
}
