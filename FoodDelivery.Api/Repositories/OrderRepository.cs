using FoodDelivery.Api.Data;
using FoodDelivery.Api.DTOs;
using FoodDelivery.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly FoodDeliveryDbContext _context;

    public OrderRepository(FoodDeliveryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<List<Order>> SearchAsync(string? customerName, string? status, CancellationToken cancellationToken)
    {
        var query = _context.Orders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            query = query.Where(o => o.CustomerName.Contains(customerName));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(o => o.Status == status);
        }

        return await query.OrderByDescending(o => o.OrderDate).ToListAsync(cancellationToken);
    }

    public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken)
    {
        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return order;
    }

    public async Task<Order?> UpdateAsync(Order order, CancellationToken cancellationToken)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync(cancellationToken);
        return order;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        if (order is null)
        {
            return false;
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<OrderSummaryDto> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var orders = await _context.Orders.AsNoTracking().ToListAsync(cancellationToken);

        return new OrderSummaryDto
        {
            TotalOrders = orders.Count,
            PlacedOrders = orders.Count(o => o.Status == "Placed"),
            PreparingOrders = orders.Count(o => o.Status == "Preparing"),
            OutForDeliveryOrders = orders.Count(o => o.Status == "OutForDelivery"),
            DeliveredOrders = orders.Count(o => o.Status == "Delivered"),
            CancelledOrders = orders.Count(o => o.Status == "Cancelled"),
            TotalRevenue = orders.Sum(o => o.Price * o.Quantity)
        };
    }
}
