using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Workshop.Application.Common.Interfaces.Persistence;
using Workshop.Application.Common.Interfaces.Services;
using Workshop.Infrastructure.Data;
using Workshop.Infrastructure.Services.Ai;

namespace Workshop.Infrastructure
{
  public static class DependencyInjection
  {
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, ConfigurationManager configuration)
    {
      var connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Data Source=workshop.db";

      services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
      services.AddScoped<IUnitOfWork, UnitOfWork>();

      services.Configure<AiProviderSettings>(configuration.GetSection(AiProviderSettings.SectionName));
      services.AddSingleton<IChatClientProvider, ChatClientProvider>();
      return services;
    }

    /// <summary>Cria o banco e grava os dados iniciais da demonstração.</summary>
    public static void InitializeDatabase(this IServiceProvider services)
    {
      using var scope = services.CreateScope();
      DbInitializer.Initialize(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }
  }
}
