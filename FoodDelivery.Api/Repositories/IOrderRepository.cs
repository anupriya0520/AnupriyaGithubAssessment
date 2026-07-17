using FoodDelivery.Api.DTOs;
using FoodDelivery.Api.Models;

namespace FoodDelivery.Api.Repositories;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync(CancellationToken cancellationToken);
    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<List<Order>> SearchAsync(string? customerName, string? status, CancellationToken cancellationToken);
    Task<Order> AddAsync(Order order, CancellationToken cancellationToken);
    Task<Order?> UpdateAsync(Order order, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<OrderSummaryDto> GetSummaryAsync(CancellationToken cancellationToken);
}
