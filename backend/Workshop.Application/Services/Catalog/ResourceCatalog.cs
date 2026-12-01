namespace Workshop.Application.Services.Catalog
{
  /// <summary>
  /// Recursos aprovados: arquivos Markdown em Content/resources (na pasta do Workshop.Api).
  /// A interface só pode escolher dentre os arquivos que existem ali (nenhum caminho livre é aceito).
  /// </summary>
  public static class ResourceCatalog
  {
    private static string Dir => Path.Combine(AppContext.BaseDirectory, "Content", "resources");

    public static IReadOnlyList<string> Keys() =>
      Directory.Exists(Dir)
        ? Directory.GetFiles(Dir, "*.md").Select(f => Path.GetFileName(f)).OrderBy(n => n).ToList()
        : [];

    /// <summary>Retorna o conteúdo do recurso, ou null se a chave não for um arquivo aprovado.</summary>
    public static string? Read(string key)
    {
      if (!Keys().Contains(key, StringComparer.Ordinal)) return null;
      return File.ReadAllText(Path.Combine(Dir, key));
    }
  }
}
