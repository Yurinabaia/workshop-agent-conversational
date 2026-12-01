using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Workshop.Application.Common.Interfaces.Services;
using Workshop.Application.Erros;
using Workshop.Application.Services.ChatIA;

namespace Workshop.Api.Middleware
{
  /// <summary>
  /// Antes de cada requisição AG-UI:
  /// 1) obtém (ou monta) o agente da conversa e o deixa em HttpContext.Items. O cabeçalho
  ///    X-Conversation-Id identifica a conversa: um id novo = agente remontado com a configuração
  ///    salva naquele instante. O seletor do MapAGUIServer é síncrono, por isso a montagem
  ///    (que pode abrir conexões MCP) acontece aqui;
  /// 2) lê o campo "state" do corpo (RunAgentInput) — o estado da tela enviado pelo Angular — e o
  ///    publica no IScreenStateAccessor para que o agente "enxergue" o painel.
  /// </summary>
  public class ConversationAgentMiddleware(RequestDelegate next)
  {
    public const string ConversationHeader = "X-Conversation-Id";
    public const string AgentItemKey = "workshop.agent";
    private const int MaxStateChars = 64_000;

    public async Task InvokeAsync(HttpContext context, IConversationAgentCache cache, IScreenStateAccessor screenState)
    {
      if (!context.Request.Path.StartsWithSegments("/agui"))
      {
        await next(context);
        return;
      }

      try
      {
        var conversationId = context.Request.Headers[ConversationHeader].FirstOrDefault();
        context.Items[AgentItemKey] = await cache.GetOrCreateAsync(conversationId, context.RequestAborted);
        screenState.Current = await ReadScreenStateAsync(context.Request);
      }
      catch (Exception ex)
      {
        var erros = new ErrosException();
        erros.Exceptions(ex.Message);
        context.Response.StatusCode = erros.StatusReturn;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
          Title = erros.ErroReturn,
          Status = erros.StatusReturn
        });
        return;
      }

      try
      {
        await next(context);
      }
      finally
      {
        screenState.Current = null;
      }
    }

    /// <summary>Extrai "state" do corpo sem consumi-lo (o endpoint AG-UI ainda precisa lê-lo).</summary>
    private static async Task<string?> ReadScreenStateAsync(HttpRequest request)
    {
      if (!HttpMethods.IsPost(request.Method)) return null;

      request.EnableBuffering();
      try
      {
        using var doc = await JsonDocument.ParseAsync(request.Body, cancellationToken: request.HttpContext.RequestAborted);
        if (doc.RootElement.ValueKind != JsonValueKind.Object ||
            !doc.RootElement.TryGetProperty("state", out var state) ||
            state.ValueKind != JsonValueKind.Object ||
            !state.EnumerateObject().Any())
          return null;

        var json = state.GetRawText();
        return json.Length <= MaxStateChars ? json : null;
      }
      catch (JsonException)
      {
        return null; // corpo inválido: o endpoint AG-UI responderá com o erro apropriado
      }
      finally
      {
        request.Body.Position = 0;
      }
    }
  }
}
