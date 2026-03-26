using BlazorOrderApp.Application.DTOs;
using BlazorOrderApp.Domain.Entities;
using BlazorOrderApp.Domain.Specifications;

namespace BlazorOrderApp.Application.Interfaces;

public interface IOrderService
{
    Task<PagedResult<OrderDto>> GetOrdersAsync(OrderFilterParams filter);
    Task<OrderDto?> GetOrderByIdAsync(int id);
    Task<OrderDto> CreateOrderAsync(CreateOrderDto dto);
    Task<OrderDto> UpdateOrderAsync(int id, CreateOrderDto dto);
    Task UpdateOrderStatusAsync(int id, OrderStatus status);
    Task DeleteOrderAsync(int id);
    Task<OrderItemDto> AddOrderItemAsync(int orderId, CreateOrderItemDto dto);
    Task UpdateOrderItemAsync(int orderId, int itemId, CreateOrderItemDto dto);
    Task DeleteOrderItemAsync(int orderId, int itemId);
}
