using MilkVendorManagement.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MilkVendorManagement.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<T> _set;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public IQueryable<T> Query() => _set.AsQueryable();

    public Task<List<T>> ListAsync(Expression<Func<T, bool>>? predicate = null)
    {
        return predicate is null ? _set.ToListAsync() : _set.Where(predicate).ToListAsync();
    }

    public async Task<T?> GetByIdAsync(params object[] keyValues) => await _set.FindAsync(keyValues);
    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public void Update(T entity) => _set.Update(entity);
    public void Delete(T entity) => _set.Remove(entity);
    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}
