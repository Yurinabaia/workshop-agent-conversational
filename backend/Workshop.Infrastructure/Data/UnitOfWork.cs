using System.Collections.Concurrent;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Workshop.Application.Common.Interfaces.Persistence;
using Workshop.Infrastructure.Repository.Persistence;

namespace Workshop.Infrastructure.Data
{
  public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
  {
    private readonly ApplicationDbContext _context = context;
    private readonly ConcurrentDictionary<Type, object> _repositories = new();

    public IRepository<T> Repository<T>() where T : class
    {
      return (IRepository<T>)_repositories.GetOrAdd(
        typeof(T),
        _ => new Repository<T>(_context)
      );
    }

    public async Task<int> CommitAsync()
    {
      try
      {
        return await _context.SaveChangesAsync();
      }
      catch (DbUpdateException ex) when (ex.InnerException is SqliteException sqlite)
      {
        throw Translate(ex, sqlite);
      }
    }

    public int Commit()
    {
      try
      {
        return _context.SaveChanges();
      }
      catch (DbUpdateException ex) when (ex.InnerException is SqliteException sqlite)
      {
        throw Translate(ex, sqlite);
      }
    }

    // As camadas superiores propagam apenas ex.Message; por isso o detalhe do banco
    // precisa estar na mensagem. O sufixo numérico vira o status HTTP (ver ErrosException).
    private static Exception Translate(DbUpdateException ex, SqliteException sqlite)
    {
      // 19 = SQLITE_CONSTRAINT
      var message = sqlite.SqliteErrorCode == 19
        ? $"Registro duplicado ou em uso ({sqlite.Message}). 409"
        : $"Erro ao salvar no banco de dados: {sqlite.Message}";
      return new Exception(message, ex);
    }
  }
}
