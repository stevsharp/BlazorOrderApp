using BlazorOrderApp.Domain.Entities;

namespace BlazorOrderApp.Application.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<string> GenerateOrderNumberAsync();
}
