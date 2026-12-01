using System.ComponentModel;
using System.Text;

namespace Workshop.Application.Services.Catalog
{
  public record CatalogScript(string Key, string Description, Delegate Handler);

  /// <summary>
  /// Scripts aprovados: métodos C# do backend. A interface apenas associa um script a uma skill;
  /// nenhum código digitado pelo usuário é executado.
  /// </summary>
  public static class ScriptCatalog
  {
    public static readonly IReadOnlyList<CatalogScript> All =
    [
      new("resumir-topicos",
        "Prepara um resumo (um tópico por linha) a partir do recurso topicos-workshop.md.",
        ResumirTopicos),
      new("gerar-checklist",
        "Gera um checklist de preparação para o público assistir ao workshop.",
        GerarChecklist),
    ];

    public static CatalogScript? Find(string key) =>
      All.FirstOrDefault(s => string.Equals(s.Key, key, StringComparison.OrdinalIgnoreCase));

    private static string ResumirTopicos(
      [Description("Máximo de tópicos no resumo.")] int maximo = 6)
    {
      var md = ResourceCatalog.Read("topicos-workshop.md") ?? "";
      var sb = new StringBuilder();
      string? titulo = null;
      var n = 0;
      foreach (var linha in md.Split('\n').Select(l => l.Trim()))
      {
        if (linha.StartsWith("## ")) titulo = linha[3..];
        else if (titulo is not null && linha.Length > 0)
        {
          if (++n > maximo) break;
          var primeira = linha.Split(". ", 2)[0].TrimEnd('.');
          sb.AppendLine($"- {titulo}: {primeira}.");
          titulo = null;
        }
      }
      return sb.ToString();
    }

    private static string GerarChecklist() =>
      "- Ter um navegador atualizado\n- Levar uma dúvida real sobre agentes\n- Anotar quais ferramentas fariam sentido no seu dia a dia";
  }
}
