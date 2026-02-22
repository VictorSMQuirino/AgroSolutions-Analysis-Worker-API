using System.Linq.Expressions;
using AgroSolutions_AnalysisWorker.Domain.Entities;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;
using AgroSolutions_AnalysisWorker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AgroSolutions_AnalysisWorker.Infrastructure.Repositories;

public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
{
    private readonly AgroSolutionsAnalysisWorkerDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public BaseRepository(AgroSolutionsAnalysisWorkerDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }
    
    public async Task CreateAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<T?> GetByIdAsync(Guid id)
        => await _dbSet.FindAsync(id);

    public async Task<T?> GetByIdAsync(Guid id, params Expression<Func<T, object>>[] includes)
    {
        var query = _dbSet.AsQueryable();

        foreach (var include in includes)
            query = query.Include(include);

        return await query.SingleOrDefaultAsync(e => e.Id == id);
    }

    public async Task<ICollection<T>> GetAllAsync()
        => await _dbSet.ToListAsync();

    public async Task<ICollection<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
    {
        var query = _dbSet.AsQueryable();

        foreach (var include in includes)
            query = query.Include(include);

        return await query.ToListAsync();
    }

    public async Task<ICollection<T>> GetListBy(Expression<Func<T, bool>> predicate)
        => await _dbSet.Where(predicate).ToListAsync();

    public async Task<ICollection<T>> GetListBy(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        var query = _dbSet.AsQueryable();

        foreach (var include in includes)
            query = query.Include(include);

        return await query.Where(predicate).ToListAsync();
    }

    public async Task<T?> GetBy(Expression<Func<T, bool>> predicate)
        => await _dbSet.Where(predicate).FirstOrDefaultAsync();

    public async Task CreateManyAsync(IEnumerable<T> entities)
    {
        await _context.AddRangeAsync(entities);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsBy(Expression<Func<T, bool>> predicate)
        => await _dbSet.AnyAsync(predicate);

    public async Task<IDbContextTransaction> BeginTransaction()
        => await _context.Database.BeginTransactionAsync();
}