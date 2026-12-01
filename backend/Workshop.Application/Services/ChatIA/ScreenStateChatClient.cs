using Microsoft.Extensions.AI;
using Workshop.Application.Common.Interfaces.Services;

namespace Workshop.Application.Services.ChatIA
{
  /// <summary>
  /// Antes de cada chamada ao modelo, acrescenta o ESTADO ATUAL DA TELA (o que está exibido e o que o
  /// usuário selecionou). Assim o agente "enxerga" o painel do Angular e pode referenciar, atualizar
  /// ou remover itens. A lista de mensagens do chamador não é alterada (copiamos).
  /// </summary>
  public class ScreenStateChatClient(IChatClient inner, IScreenStateAccessor accessor) : DelegatingChatClient(inner)
  {
    public const string Marker = "ESTADO ATUAL DA TELA";

    public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null,
                                                        CancellationToken cancellationToken = default) =>
      base.GetResponseAsync(WithScreenState(messages), options, cancellationToken);

    public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
      ChatOptions? options = null, CancellationToken cancellationToken = default) =>
      base.GetStreamingResponseAsync(WithScreenState(messages), options, cancellationToken);

    private IEnumerable<ChatMessage> WithScreenState(IEnumerable<ChatMessage> messages)
    {
      var state = accessor.Current;
      if (string.IsNullOrWhiteSpace(state)) return messages;

      var note = new ChatMessage(ChatRole.System,
        $"{Marker} (JSON enviado pelo navegador; é a fonte de verdade sobre o que o usuário está vendo). " +
        "'itensNaTela' lista o que está exibido fora do chat (gráficos, cartões, tabelas, checklists com os itens marcados, opções com a escolhida, linhas do tempo); 'selecao' é o ponto, linha ou etapa que o usuário clicou, se houver. " +
        "Use os ids ao atualizar ou remover itens. Não repita esse JSON na resposta.\n" + state);

      return [note, .. messages];
    }
  }
}
