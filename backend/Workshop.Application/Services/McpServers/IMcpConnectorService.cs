using ModelContextProtocol.Client;
using Workshop.Application.Dtos.McpServers;

namespace Workshop.Application.Services.McpServers
{
  /// <summary>Conexão MCP aberta: mantém o cliente vivo enquanto as ferramentas estiverem em uso.</summary>
  public sealed class McpConnection(McpClient client, IList<McpClientTool> tools) : IAsyncDisposable
  {
    public IList<McpClientTool> Tools { get; } = tools;
    public string? ServerName { get; } = client.ServerInfo?.Name;

    public ValueTask DisposeAsync() => client.DisposeAsync();
  }

  public interface IMcpConnectorService
  {
    /// <summary>Testa a conexão e lista as ferramentas do servidor (nunca lança: o erro vai no resultado).</summary>
    Task<McpTestResultDto> TestAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>Abre uma conexão para uso pelo agente. O chamador deve descartá-la.</summary>
    Task<McpConnection> ConnectAsync(string url, CancellationToken cancellationToken = default);
  }
}
