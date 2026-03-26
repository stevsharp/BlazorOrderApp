using BlazorOrderApp.Application.Interfaces;
using BlazorOrderApp.Domain.Entities;
using BlazorOrderApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorOrderApp.Infrastructure.Repositories;

public class OrderRepository(AppDbContext context) : Repository<Order>(context), IOrderRepository
{
    public async Task<string> GenerateOrderNumberAsync()
    {
        var lastOrder = await _context.Orders
            .OrderByDescending(o => o.Id)
            .FirstOrDefaultAsync();

        int nextId = (lastOrder?.Id ?? 0) + 1;

        return $"ORD-{nextId:D4}";
    }
}
