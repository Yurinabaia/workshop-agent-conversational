using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Workshop.Application.Services.Catalog;
using Workshop.Domain.Entities.AgentSettings;
using Workshop.Domain.Entities.Skills;
using Workshop.Domain.Entities.Tools;
using Workshop.Domain.ValueObjects;

namespace Workshop.Infrastructure.Data
{
  /// <summary>Cria o banco SQLite (se necessário) e grava os dados iniciais da demonstração.</summary>
  public static class DbInitializer
  {
    public static void Initialize(ApplicationDbContext db)
    {
      db.Database.EnsureCreated();

      if (!db.AgentSettings.Any())
        db.AgentSettings.Add(new AgentSettingsEntity
        {
          Id = 1,
          Name = DefaultPrompts.AgentName,
          SystemPrompt = DefaultPrompts.SystemPrompt,
          UpdatedAt = DateTime.UtcNow
        });

      // Cadastra as funções do catálogo que ainda não existem no banco. Isso também acrescenta
      // funções novas (ex.: as de gráficos) a bancos criados por versões anteriores, sem tocar
      // nas ferramentas que você já ajustou.
      var existing = db.Tools.Select(t => t.FunctionKey).ToHashSet(StringComparer.OrdinalIgnoreCase);
      foreach (var f in FunctionCatalog.All.Where(f => !existing.Contains(f.Key)))
        db.Tools.Add(new ToolEntity
        {
          FunctionKey = f.Key,
          Description = f.DefaultDescription,
          StatusText = f.DefaultStatusText,
          Active = f.EnabledByDefault
        });

      if (!db.Skills.Any())
      {
        db.Skills.Add(new SkillEntity
        {
          Name = "Apresentar o workshop",
          Description = "Apresenta e resume os tópicos da palestra do workshop. Use quando o usuário pedir um resumo, uma visão geral ou os tópicos da apresentação.",
          Instructions = """
            Siga estes passos para apresentar o workshop:
            1. Leia o recurso `topicos-workshop.md` com read_skill_resource.
            2. Execute o script `resumir-topicos` com run_skill_script para obter o resumo pronto.
            3. Responda com uma lista numerada curta (um item por tópico) e termine convidando o público a fazer perguntas.
            """,
          Active = true,
          Resources = JsonSerializer.Serialize(new[] { "topicos-workshop.md" }),
          Scripts = JsonSerializer.Serialize(new[] { "resumir-topicos" })
        });
      }

      db.SaveChanges();
    }
  }
}
