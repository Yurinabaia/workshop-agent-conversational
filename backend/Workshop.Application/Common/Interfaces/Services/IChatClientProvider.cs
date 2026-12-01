using Microsoft.Extensions.AI;
using Workshop.Contracts.Status;

namespace Workshop.Application.Common.Interfaces.Services
{
  /// <summary>Cria o IChatClient do provedor de IA configurado (implementado na Infrastructure).</summary>
  public interface IChatClientProvider
  {
    IChatClient CreateChatClient();
    ProviderStatusContract GetStatus();
  }
}
