using Microsoft.EntityFrameworkCore;
using Workshop.Domain.Entities.AgentSettings;
using Workshop.Domain.Entities.McpServers;
using Workshop.Domain.Entities.Skills;
using Workshop.Domain.Entities.Tools;

namespace Workshop.Infrastructure.Data
{
  public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
  {
    public DbSet<AgentSettingsEntity> AgentSettings => Set<AgentSettingsEntity>();
    public DbSet<ToolEntity> Tools => Set<ToolEntity>();
    public DbSet<SkillEntity> Skills => Set<SkillEntity>();
    public DbSet<McpServerEntity> McpServers => Set<McpServerEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<ToolEntity>().HasIndex(t => t.FunctionKey).IsUnique();
      modelBuilder.Entity<SkillEntity>().HasIndex(s => s.Name).IsUnique();
    }
  }
}
