namespace Workshop.Application.Common.Interfaces.Persistence
{
  public interface IUnitOfWork
  {
    IRepository<T> Repository<T>() where T : class;
    Task<int> CommitAsync();
    int Commit();
  }
}
