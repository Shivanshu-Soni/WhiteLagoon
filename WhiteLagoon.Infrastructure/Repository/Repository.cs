using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Infrastructure.Data;

namespace WhiteLagoon.Infrastructure.Repository;

public class Repository<T>(ApplicationDbContext dbContext) : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext DbContext = dbContext;
    protected readonly DbSet<T> DbSet = dbContext.Set<T>();

    public async Task<IReadOnlyList<T>> GetAllAsync(
        Expression<Func<T, bool>>? filter = null,
        string? includeProperties = null,
        bool tracked = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<T> query = BuildQuery(filter, includeProperties, tracked);
        return await query.ToListAsync(cancellationToken);
    }

    public async Task<T?> GetAsync(
        Expression<Func<T, bool>> filter,
        string? includeProperties = null,
        bool tracked = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<T> query = BuildQuery(filter, includeProperties, tracked);
        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => await DbSet.AddAsync(entity, cancellationToken);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> filter, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(filter, cancellationToken);

    public void Remove(T entity)
        => DbSet.Remove(entity);

    private IQueryable<T> BuildQuery(
        Expression<Func<T, bool>>? filter,
        string? includeProperties,
        bool tracked)
    {
        IQueryable<T> query = tracked ? DbSet : DbSet.AsNoTracking();

        if (filter is not null)
        {
            query = query.Where(filter);
        }

        if (!string.IsNullOrWhiteSpace(includeProperties))
        {
            foreach (var includeProp in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                query = query.Include(includeProp);
            }
        }

        return query;
    }
}
