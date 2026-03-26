using BlazorOrderApp.Application.DTOs;
using BlazorOrderApp.Application.Interfaces;
using BlazorOrderApp.Domain.Entities;
using BlazorOrderApp.Domain.Specifications;
using BlazorOrderApp.Infrastructure.Data;

namespace BlazorOrderApp.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly AppDbContext _db;

    public OrderService(IOrderRepository orderRepo, AppDbContext db)
    {
        _orderRepo = orderRepo;
        _db = db;
    }

    public async Task<PagedResult<OrderDto>> GetOrdersAsync(OrderFilterParams filter)
    {
        var spec = new OrdersFilteredSpecification(filter);
        var countSpec = new OrdersCountSpecification(filter);

        var orders = await _orderRepo.GetAsync(spec);
        var total = await _orderRepo.CountAsync(countSpec);

        return new PagedResult<OrderDto>
        {
            Items = orders.Select(MapToDto).ToList(),
            TotalCount = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id)
    {
        var spec = new OrderByIdWithItemsSpecification(id);
        var orders = await _orderRepo.GetAsync(spec);
        return orders.FirstOrDefault() is { } order ? MapToDto(order) : null;
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto)
    {
        var orderNumber = await _orderRepo.GenerateOrderNumberAsync();

        var order = new Order
        {
            OrderNumber = orderNumber,
            CustomerName = dto.CustomerName,
            CustomerEmail = dto.CustomerEmail,
            Notes = dto.Notes,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            Items = dto.Items.Select(i => new OrderItem
            {
                ProductName = i.ProductName,
                ProductCode = i.ProductCode,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Discount = i.Discount
            }).ToList()
        };

        await _orderRepo.AddAsync(order);
        return MapToDto(order);
    }

    public async Task<OrderDto> UpdateOrderAsync(int id, CreateOrderDto dto)
    {
        var spec = new OrderByIdWithItemsSpecification(id);
        var orders = await _orderRepo.GetAsync(spec);
        var order = orders.FirstOrDefault() ?? throw new KeyNotFoundException($"Order {id} not found.");

        order.CustomerName = dto.CustomerName;
        order.CustomerEmail = dto.CustomerEmail;
        order.Notes = dto.Notes;

        // Explicitly remove old items so EF generates DELETE statements
        _db.OrderItems.RemoveRange(order.Items);
        order.Items.Clear();

        foreach (var item in dto.Items)
        {
            order.Items.Add(new OrderItem
            {
                OrderId = id,
                ProductName = item.ProductName,
                ProductCode = item.ProductCode,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Discount = item.Discount
            });
        }

        await _db.SaveChangesAsync();
        return MapToDto(order);
    }

    public async Task UpdateOrderStatusAsync(int id, OrderStatus status)
    {
        var order = await _orderRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Order {id} not found.");
        order.Status = status;
        await _orderRepo.UpdateAsync(order);
    }

    public async Task DeleteOrderAsync(int id)
    {
        var order = await _orderRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Order {id} not found.");
        await _orderRepo.DeleteAsync(order);
    }

    public async Task<OrderItemDto> AddOrderItemAsync(int orderId, CreateOrderItemDto dto)
    {
        var spec = new OrderByIdWithItemsSpecification(orderId);
        var orders = await _orderRepo.GetAsync(spec);
        var order = orders.FirstOrDefault() ?? throw new KeyNotFoundException($"Order {orderId} not found.");

        var item = new OrderItem
        {
            OrderId = orderId,
            ProductName = dto.ProductName,
            ProductCode = dto.ProductCode,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            Discount = dto.Discount
        };

        order.Items.Add(item);
        await _db.SaveChangesAsync();
        return MapItemToDto(item);
    }

    public async Task UpdateOrderItemAsync(int orderId, int itemId, CreateOrderItemDto dto)
    {
        var spec = new OrderByIdWithItemsSpecification(orderId);
        var orders = await _orderRepo.GetAsync(spec);
        var order = orders.FirstOrDefault() ?? throw new KeyNotFoundException($"Order {orderId} not found.");
        var item = order.Items.FirstOrDefault(i => i.Id == itemId) ?? throw new KeyNotFoundException($"Item {itemId} not found.");

        item.ProductName = dto.ProductName;
        item.ProductCode = dto.ProductCode;
        item.Quantity = dto.Quantity;
        item.UnitPrice = dto.UnitPrice;
        item.Discount = dto.Discount;

        await _db.SaveChangesAsync();
    }

    public async Task DeleteOrderItemAsync(int orderId, int itemId)
    {
        var spec = new OrderByIdWithItemsSpecification(orderId);
        var orders = await _orderRepo.GetAsync(spec);
        var order = orders.FirstOrDefault() ?? throw new KeyNotFoundException($"Order {orderId} not found.");
        var item = order.Items.FirstOrDefault(i => i.Id == itemId) ?? throw new KeyNotFoundException($"Item {itemId} not found.");

        _db.OrderItems.Remove(item);
        await _db.SaveChangesAsync();
    }

    private static OrderDto MapToDto(Order o) => new()
    {
        Id = o.Id,
        OrderNumber = o.OrderNumber,
        CustomerName = o.CustomerName,
        CustomerEmail = o.CustomerEmail,
        OrderDate = o.OrderDate,
        Status = o.Status,
        Notes = o.Notes,
        TotalAmount = o.TotalAmount,
        Items = o.Items.Select(MapItemToDto).ToList()
    };

    private static OrderItemDto MapItemToDto(OrderItem i) => new()
    {
        Id = i.Id,
        OrderId = i.OrderId,
        ProductName = i.ProductName,
        ProductCode = i.ProductCode,
        Quantity = i.Quantity,
        UnitPrice = i.UnitPrice,
        Discount = i.Discount,
        TotalPrice = i.TotalPrice
    };
}
