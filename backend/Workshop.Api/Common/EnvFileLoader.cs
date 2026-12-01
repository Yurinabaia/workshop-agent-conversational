namespace Workshop.Api.Common
{
  /// <summary>Carrega um arquivo .env simples (CHAVE=valor) para variáveis de ambiente, sem sobrescrever as já definidas.</summary>
  public static class EnvFileLoader
  {
    public static void Load(string fileName = ".env")
    {
      var path = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory }
        .Select(d => Path.Combine(d, fileName))
        .FirstOrDefault(File.Exists);
      if (path is null) return;

      foreach (var raw in File.ReadAllLines(path))
      {
        var line = raw.Trim();
        if (line.Length == 0 || line.StartsWith('#')) continue;
        var idx = line.IndexOf('=');
        if (idx <= 0) continue;

        var key = line[..idx].Trim();
        var value = line[(idx + 1)..].Trim().Trim('"');
        if (Environment.GetEnvironmentVariable(key) is null && value.Length > 0)
          Environment.SetEnvironmentVariable(key, value);
      }
    }
  }
}
