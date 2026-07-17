using FoodDelivery.Api.DTOs;
using FoodDelivery.Api.Models;

namespace FoodDelivery.Api.Services;

public interface IOrderService
{
    Task<List<OrderDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<List<OrderDto>> SearchAsync(string? customerName, string? status, CancellationToken cancellationToken);
    Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken);
    Task<OrderDto?> UpdateAsync(int id, UpdateOrderRequest request, CancellationToken cancellationToken);
    Task<OrderDto?> UpdateStatusAsync(int id, UpdateOrderStatusRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<OrderSummaryDto> GetSummaryAsync(CancellationToken cancellationToken);
}
