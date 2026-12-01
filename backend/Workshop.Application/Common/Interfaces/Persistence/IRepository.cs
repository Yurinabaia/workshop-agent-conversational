using System.Linq.Expressions;

namespace Workshop.Application.Common.Interfaces.Persistence
{
  public interface IRepository<TEntity> where TEntity : class
  {
    Task<TEntity?> GetFirstAsync(Expression<Func<TEntity, bool>> predicate, bool asNoTracking = false,
                                params Expression<Func<TEntity, object>>[] includes);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<IEnumerable<TEntity>> WhereAsync(
      Expression<Func<TEntity, bool>> predicate,
      Expression<Func<TEntity, object>>? orderBy = null,
      bool orderByDescending = false,
      int? skip = null,
      int? take = null,
      bool asNoTracking = false,
      params Expression<Func<TEntity, object>>[] includes);
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);
    void Add(TEntity entity);
    Task AddAsync(TEntity entity);
    void Update(TEntity entity, bool setState = false);
    void Remove(TEntity entity);
    void RemoveRange(IEnumerable<TEntity> entities);
  }
}
