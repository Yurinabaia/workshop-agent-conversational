using Microsoft.Agents.AI;

namespace Workshop.Application.Services.ChatIA
{
  public interface IConversationAgentCache
  {
    /// <summary>
    /// Devolve o agente da conversa. Na primeira chamada de um conversationId o agente é montado
    /// com a configuração salva naquele momento; as chamadas seguintes reutilizam esse agente.
    /// Uma nova conversa (novo id) sempre lê a configuração atual.
    /// </summary>
    Task<AIAgent> GetOrCreateAsync(string? conversationId, CancellationToken cancellationToken = default);
  }
}
