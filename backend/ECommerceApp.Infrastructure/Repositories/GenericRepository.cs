using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : EntityBase
{
    protected readonly ApplicationDbContext _context;
    internal DbSet<T> _dbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public Task<IReadOnlyList<T>> GetAllAsync(Func<T, bool> value)
    {
        return Task.FromResult(_dbSet.Where(value).ToList() as IReadOnlyList<T>);
    }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        return entity;
    }

    public Task UpdateAsync(T entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public Task<T> GetFirstOrDefaultAsync(Func<T, bool> value)
    {
        return Task.FromResult(_dbSet.FirstOrDefault(value));
    }

}