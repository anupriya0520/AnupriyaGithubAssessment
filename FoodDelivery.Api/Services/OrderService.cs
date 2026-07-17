using FoodDelivery.Api.DTOs;
using FoodDelivery.Api.Models;
using FoodDelivery.Api.Repositories;

namespace FoodDelivery.Api.Services;

public class OrderService : IOrderService
{
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Placed",
        "Preparing",
        "OutForDelivery",
        "Delivered",
        "Cancelled"
    };

    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OrderDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var orders = await _repository.GetAllAsync(cancellationToken);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(id, cancellationToken);
        return order is null ? null : MapToDto(order);
    }

    public async Task<List<OrderDto>> SearchAsync(string? customerName, string? status, CancellationToken cancellationToken)
    {
        var orders = await _repository.SearchAsync(customerName, status, cancellationToken);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var order = new Order
        {
            CustomerName = request.CustomerName,
            CustomerPhone = request.CustomerPhone,
            FoodItem = request.FoodItem,
            Quantity = request.Quantity,
            Price = request.Price,
            DeliveryAddress = request.DeliveryAddress,
            Status = string.IsNullOrWhiteSpace(request.Status) ? "Placed" : request.Status,
            OrderDate = DateTime.UtcNow
        };

        var createdOrder = await _repository.AddAsync(order, cancellationToken);
        return MapToDto(createdOrder);
    }

    public async Task<OrderDto?> UpdateAsync(int id, UpdateOrderRequest request, CancellationToken cancellationToken)
    {
        var existingOrder = await _repository.GetByIdAsync(id, cancellationToken);
        if (existingOrder is null)
        {
            return null;
        }

        existingOrder.CustomerName = request.CustomerName;
        existingOrder.CustomerPhone = request.CustomerPhone;
        existingOrder.FoodItem = request.FoodItem;
        existingOrder.Quantity = request.Quantity;
        existingOrder.Price = request.Price;
        existingOrder.DeliveryAddress = request.DeliveryAddress;
        existingOrder.Status = request.Status;

        var updatedOrder = await _repository.UpdateAsync(existingOrder, cancellationToken);
        return updatedOrder is null ? null : MapToDto(updatedOrder);
    }

    public async Task<OrderDto?> UpdateStatusAsync(int id, UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        var existingOrder = await _repository.GetByIdAsync(id, cancellationToken);
        if (existingOrder is null)
        {
            return null;
        }

        if (!AllowedStatuses.Contains(request.Status))
        {
            throw new ArgumentException("Status is invalid.", nameof(request.Status));
        }

        existingOrder.Status = request.Status;
        var updatedOrder = await _repository.UpdateAsync(existingOrder, cancellationToken);
        return updatedOrder is null ? null : MapToDto(updatedOrder);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        return await _repository.DeleteAsync(id, cancellationToken);
    }

    public async Task<OrderSummaryDto> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var summary = await _repository.GetSummaryAsync(cancellationToken);
        return new OrderSummaryDto
        {
            TotalOrders = summary.TotalOrders,
            PlacedOrders = summary.PlacedOrders,
            PreparingOrders = summary.PreparingOrders,
            OutForDeliveryOrders = summary.OutForDeliveryOrders,
            DeliveredOrders = summary.DeliveredOrders,
            CancelledOrders = summary.CancelledOrders,
            TotalRevenue = summary.TotalRevenue
        };
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            FoodItem = order.FoodItem,
            Quantity = order.Quantity,
            Price = order.Price,
            DeliveryAddress = order.DeliveryAddress,
            Status = order.Status,
            OrderDate = order.OrderDate
        };
    }
}
