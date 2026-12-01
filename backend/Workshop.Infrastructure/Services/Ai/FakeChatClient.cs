using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Workshop.Infrastructure.Services.Ai
{
  /// <summary>
  /// Cliente de chat SIMULADO (Ai__Provider=Fake), apenas para validar a integração AG-UI/ferramentas
  /// sem uma chave de LLM. Não é um modelo: decide por palavras-chave. As ferramentas chamadas
  /// são as reais; só a "decisão" de chamá-las é simulada.
  /// </summary>
  public sealed class FakeChatClient : IChatClient
  {
    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null,
                                               CancellationToken cancellationToken = default) =>
      GetStreamingResponseAsync(messages, options, cancellationToken).ToChatResponseAsync(cancellationToken);

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
      IEnumerable<ChatMessage> messages, ChatOptions? options = null,
      [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
      var list = messages.ToList();
      var last = list.LastOrDefault();
      var toolNames = (options?.Tools ?? []).Select(t => t.Name).ToHashSet();

      // 1) Voltou o resultado de uma ferramenta: resume.
      var results = last?.Contents.OfType<FunctionResultContent>().ToList() ?? [];
      if (results.Count > 0)
      {
        // Fluxo de aprovação: se a pessoa aprovou, "decide" executar a ação com efeito externo.
        var calledName = list.SelectMany(m => m.Contents).OfType<FunctionCallContent>()
          .FirstOrDefault(c => c.CallId == results[0].CallId)?.Name;
        var resultJson = JsonSerializer.Serialize(results[0].Result);
        if (calledName == "solicitarAprovacao" && resultJson.Contains("aprovado") && !resultJson.Contains("reprovado")
            && toolNames.Contains("enviarLembrete"))
        {
          yield return new ChatResponseUpdate(ChatRole.Assistant,
            [new FunctionCallContent(Guid.NewGuid().ToString("N"), "enviarLembrete", new Dictionary<string, object?>
            { ["email"] = "ana@exemplo.com", ["mensagem"] = "O workshop começa às 09:00. Até lá!" })])
          { FinishReason = ChatFinishReason.ToolCalls };
          yield break;
        }

        var json = JsonSerializer.Serialize(results[0].Result, new JsonSerializerOptions { WriteIndented = false });
        await foreach (var u in Stream($"(simulado) A ferramenta respondeu: {json}", cancellationToken)) yield return u;
        yield break;
      }

      var text = (last?.Text ?? "").ToLowerInvariant();

      // 1.5) Pedido de ação com efeito externo: pede aprovação humana primeiro.
      if ((text.Contains("lembrete") || text.Contains("aprova")) && toolNames.Contains("solicitarAprovacao"))
      {
        yield return new ChatResponseUpdate(ChatRole.Assistant,
          [new FunctionCallContent(Guid.NewGuid().ToString("N"), "solicitarAprovacao", new Dictionary<string, object?>
          {
            ["acao"] = "Enviar lembrete a ana@exemplo.com",
            ["detalhes"] = "E-mail: \"O workshop começa às 09:00. Até lá!\" (simulado)",
            ["risco"] = "envia e-mail externo"
          })])
        { FinishReason = ChatFinishReason.ToolCalls };
        yield break;
      }

      // 2.0) Widgets interativos: "decide" chamar a ferramenta real com dados de exemplo.
      var widgetCall = text switch
      {
        var t when t.Contains("tabela") && toolNames.Contains("exibirTabela") => ("exibirTabela", new Dictionary<string, object?>
        {
          ["id"] = "sessoes", ["titulo"] = "Sessões (simulado)",
          ["colunas"] = new[] { "Sessão", "Inscritos", "Nota" },
          ["linhas"] = new[] { new[] { "Agentes", "118", "9.1" }, new[] { "Ferramentas", "96", "9.3" }, new[] { "MCP", "74", "8.7" } }
        }),
        var t when t.Contains("checklist") && toolNames.Contains("exibirChecklist") => ("exibirChecklist", new Dictionary<string, object?>
        {
          ["id"] = "preparacao", ["titulo"] = "Preparação (simulado)",
          ["itens"] = new[] { "Instalar o .NET 10", "Configurar a chave", "Rodar o backend" }
        }),
        var t when (t.Contains("opções") || t.Contains("opcoes") || t.Contains("escolh")) && toolNames.Contains("exibirOpcoes") => ("exibirOpcoes", new Dictionary<string, object?>
        {
          ["id"] = "nivel", ["pergunta"] = "Qual é o seu nível com agentes? (simulado)",
          ["opcoes"] = new[] { "Iniciante", "Intermediário", "Avançado" }
        }),
        var t when (t.Contains("linha do tempo") || t.Contains("timeline")) && toolNames.Contains("exibirLinhaDoTempo") => ("exibirLinhaDoTempo", new Dictionary<string, object?>
        {
          ["id"] = "dia", ["titulo"] = "O dia (simulado)",
          ["titulos"] = new[] { "Abertura", "Agentes", "MCP" },
          ["detalhes"] = new[] { "Boas-vindas", "Conceitos básicos", "Conectando ferramentas" },
          ["horarios"] = new[] { "09:00", "09:30", "11:45" }
        }),
        _ => (null, null)
      };
      if (widgetCall.Item1 is not null)
      {
        yield return new ChatResponseUpdate(ChatRole.Assistant,
          [new FunctionCallContent(Guid.NewGuid().ToString("N"), widgetCall.Item1, widgetCall.Item2)])
        { FinishReason = ChatFinishReason.ToolCalls };
        yield break;
      }

      // 2a) Pedido de gráfico: "decide" chamar exibirGrafico com dados de exemplo (a ferramenta é a real).
      if (text.Contains("gráfico") && toolNames.Contains("exibirGrafico"))
      {
        var args = new Dictionary<string, object?>
        {
          ["id"] = "inscritos",
          ["titulo"] = "Inscritos por sessão (simulado)",
          ["tipo"] = "barras",
          ["rotulos"] = new[] { "Abertura", "Agentes", "Ferramentas", "MCP", "AG-UI" },
          ["valores"] = new[] { 120.0, 118.0, 96.0, 74.0, 61.0 },
          ["unidade"] = "inscritos"
        };
        yield return new ChatResponseUpdate(ChatRole.Assistant,
          [new FunctionCallContent(Guid.NewGuid().ToString("N"), "exibirGrafico", args)])
        { FinishReason = ChatFinishReason.ToolCalls };
        yield break;
      }

      // 2b) Pergunta sobre agenda: "decide" chamar a ferramenta real.
      if ((text.Contains("agenda") || text.Contains("programa") || text.Contains("horário") || text.Contains("horario"))
          && toolNames.Contains("consultarAgenda"))
      {
        yield return new ChatResponseUpdate(ChatRole.Assistant,
          [new FunctionCallContent(Guid.NewGuid().ToString("N"), "consultarAgenda", new Dictionary<string, object?>())])
        { FinishReason = ChatFinishReason.ToolCalls };
        yield break;
      }

      // 3) Caso geral: devolve a persona do system prompt, para mostrar que o prompt chegou ao agente.
      var instructions = options?.Instructions
        ?? list.FirstOrDefault(m => m.Role == ChatRole.System)?.Text ?? "(sem instruções)";
      var firstLine = instructions.Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim() ?? "";
      var tools = toolNames.Count == 0 ? "nenhuma" : string.Join(", ", toolNames);
      var screen = list.FirstOrDefault(m => m.Role == ChatRole.System && m.Text.StartsWith("ESTADO ATUAL DA TELA"))?.Text;
      var screenInfo = screen is null ? "sem estado da tela" : "estado da tela recebido: " + screen[(screen.IndexOf('\n') + 1)..];
      var reply = $"(simulado) Instrução recebida: \"{firstLine}\". Ferramentas disponíveis: {tools}. {screenInfo}. Você disse: \"{last?.Text}\".";
      await foreach (var u in Stream(reply, cancellationToken)) yield return u;
    }

    private static async IAsyncEnumerable<ChatResponseUpdate> Stream(string text,
      [EnumeratorCancellation] CancellationToken cancellationToken)
    {
      var messageId = Guid.NewGuid().ToString("N");
      foreach (var word in text.Split(' '))
      {
        await Task.Delay(25, cancellationToken);
        yield return new ChatResponseUpdate(ChatRole.Assistant, word + " ") { MessageId = messageId };
      }
    }

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose() { }
  }
}
