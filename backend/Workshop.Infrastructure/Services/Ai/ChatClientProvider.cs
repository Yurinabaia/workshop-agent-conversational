using System.ClientModel;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenAI;
using Workshop.Application.Common.Interfaces.Services;
using Workshop.Contracts.Status;

namespace Workshop.Infrastructure.Services.Ai
{
  public class ChatClientProvider(IOptions<AiProviderSettings> options) : IChatClientProvider
  {
    private readonly AiProviderSettings _settings = options.Value;

    private bool IsFake => string.Equals(_settings.Provider, "Fake", StringComparison.OrdinalIgnoreCase);

    public IChatClient CreateChatClient()
    {
      if (IsFake) return new FakeChatClient();

      if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        throw new Exception("Chave do provedor de IA não configurada. Preencha Ai:ApiKey no appsettings.json do backend (ou Ai__ApiKey no .env) e reinicie. 400");

      var clientOptions = new OpenAIClientOptions();
      if (!string.IsNullOrWhiteSpace(_settings.Endpoint))
        clientOptions.Endpoint = new Uri(_settings.Endpoint);

      var openAi = new OpenAIClient(new ApiKeyCredential(_settings.ApiKey), clientOptions);
      return openAi.GetChatClient(_settings.Model).AsIChatClient();
    }

    public ProviderStatusContract GetStatus()
    {
      var configured = IsFake || !string.IsNullOrWhiteSpace(_settings.ApiKey);
      return new ProviderStatusContract
      {
        Provider = IsFake ? "Fake (simulado)" : "OpenAI",
        Model = IsFake ? "fake" : _settings.Model,
        Configured = configured,
        Message = configured
          ? (IsFake ? "Modo simulado: respostas geradas localmente, sem LLM. Use apenas para testar a integração." : null)
          : "Chave de IA não configurada. Preencha Ai:ApiKey em backend/Workshop.Api/appsettings.json (ou Ai__ApiKey no .env) e reinicie o backend."
      };
    }
  }
}
