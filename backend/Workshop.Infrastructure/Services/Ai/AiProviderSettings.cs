namespace Workshop.Infrastructure.Services.Ai
{
  /// <summary>Configuração do provedor de IA (seção "Ai"). A chave fica SEMPRE no backend.</summary>
  public class AiProviderSettings
  {
    public const string SectionName = "Ai";

    /// <summary>"OpenAI" (padrão; compatível com Azure OpenAI v1, Ollama, GitHub Models via Endpoint) ou "Fake" (simulado, apenas para testes sem chave).</summary>
    public string Provider { get; set; } = "OpenAI";
    public string? ApiKey { get; set; }
    public string Model { get; set; } = "gpt-4o-mini";
    /// <summary>Opcional. Ex.: https://meu-recurso.openai.azure.com/openai/v1/</summary>
    public string? Endpoint { get; set; }
  }
}
