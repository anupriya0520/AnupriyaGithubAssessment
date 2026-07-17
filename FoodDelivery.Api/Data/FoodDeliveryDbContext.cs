using FoodDelivery.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Data;

public class FoodDeliveryDbContext : DbContext
{
    public FoodDeliveryDbContext(DbContextOptions<FoodDeliveryDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>().HasData(
            new Order
            {
                Id = 1,
                CustomerName = "Ava Patel",
                CustomerPhone = "555-0101",
                FoodItem = "Margherita Pizza",
                Quantity = 2,
                Price = 18.50m,
                DeliveryAddress = "123 Main Street",
                Status = "Placed",
                OrderDate = new DateTime(2026, 7, 15, 18, 30, 0)
            },
            new Order
            {
                Id = 2,
                CustomerName = "Liam Chen",
                CustomerPhone = "555-0102",
                FoodItem = "Chicken Burrito",
                Quantity = 1,
                Price = 12.75m,
                DeliveryAddress = "456 Oak Avenue",
                Status = "Preparing",
                OrderDate = new DateTime(2026, 7, 16, 19, 15, 0)
            });
    }
}
