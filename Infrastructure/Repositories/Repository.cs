using BlazorOrderApp.Application.Interfaces;
using BlazorOrderApp.Domain.Specifications;
using BlazorOrderApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorOrderApp.Infrastructure.Repositories;

public class Repository<T>(AppDbContext context) : IRepository<T> where T : class
{
    protected readonly AppDbContext _context = context;

    public async Task<T?> GetByIdAsync(int id) => await _context.Set<T>().FindAsync(id);

    public async Task<IReadOnlyList<T>> GetAllAsync() => await _context.Set<T>().ToListAsync();

    public async Task<IReadOnlyList<T>> GetAsync(BaseSpecification<T> spec)
        => await SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec).ToListAsync();

    public async Task<int> CountAsync(BaseSpecification<T> spec)
        => await SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec).CountAsync();

    public async Task<T> AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _context.Set<T>().Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _context.Set<T>().Remove(entity);
        await _context.SaveChangesAsync();
    }
}
