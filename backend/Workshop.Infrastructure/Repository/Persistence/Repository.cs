using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Workshop.Application.Common.Interfaces.Persistence;
using Workshop.Infrastructure.Data;

namespace Workshop.Infrastructure.Repository.Persistence
{
  public class Repository<TEntity>(ApplicationDbContext context) : IRepository<TEntity> where TEntity : class
  {
    private readonly ApplicationDbContext _context = context;
    private DbSet<TEntity> Set => _context.Set<TEntity>();

    public async Task<TEntity?> GetFirstAsync(Expression<Func<TEntity, bool>> predicate, bool asNoTracking = false,
                                              params Expression<Func<TEntity, object>>[] includes)
    {
      var query = Apply(Set.AsQueryable(), asNoTracking, includes);
      return await query.FirstOrDefaultAsync(predicate);
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync() => await Set.ToListAsync();

    public async Task<IEnumerable<TEntity>> WhereAsync(
      Expression<Func<TEntity, bool>> predicate,
      Expression<Func<TEntity, object>>? orderBy = null,
      bool orderByDescending = false,
      int? skip = null,
      int? take = null,
      bool asNoTracking = false,
      params Expression<Func<TEntity, object>>[] includes)
    {
      var query = Apply(Set.AsQueryable(), asNoTracking, includes).Where(predicate);
      if (orderBy is not null)
        query = orderByDescending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);
      if (skip.HasValue) query = query.Skip(skip.Value);
      if (take.HasValue) query = query.Take(take.Value);
      return await query.ToListAsync();
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate) => await Set.AnyAsync(predicate);

    public void Add(TEntity entity) => Set.Add(entity);

    public async Task AddAsync(TEntity entity) => await Set.AddAsync(entity);

    public void Update(TEntity entity, bool setState = false)
    {
      if (setState) _context.Entry(entity).State = EntityState.Modified;
      else Set.Update(entity);
    }

    public void Remove(TEntity entity) => Set.Remove(entity);

    public void RemoveRange(IEnumerable<TEntity> entities) => Set.RemoveRange(entities);

    private static IQueryable<TEntity> Apply(IQueryable<TEntity> query, bool asNoTracking,
                                             Expression<Func<TEntity, object>>[] includes)
    {
      if (asNoTracking) query = query.AsNoTracking();
      foreach (var include in includes) query = query.Include(include);
      return query;
    }
  }
}
