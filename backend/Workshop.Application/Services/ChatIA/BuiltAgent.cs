using Microsoft.Agents.AI;

namespace Workshop.Application.Services.ChatIA
{
  /// <summary>Agente montado + recursos que precisam viver junto com ele (conexões MCP).</summary>
  public sealed class BuiltAgent(AIAgent agent, IReadOnlyList<IAsyncDisposable> resources) : IAsyncDisposable
  {
    public AIAgent Agent { get; } = agent;

    public async ValueTask DisposeAsync()
    {
      foreach (var resource in resources)
      {
        try { await resource.DisposeAsync(); }
        catch { /* encerramento best-effort */ }
      }
    }
  }
}
