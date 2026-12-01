using ModelContextProtocol.Client;
using Workshop.Application.Dtos.McpServers;

namespace Workshop.Application.Services.McpServers
{
  public class McpConnectorService : IMcpConnectorService
  {
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(10);

    public async Task<McpTestResultDto> TestAsync(string url, CancellationToken cancellationToken = default)
    {
      try
      {
        await using var connection = await ConnectAsync(url, cancellationToken);
        return new McpTestResultDto
        {
          Ok = true,
          ServerName = connection.ServerName,
          Tools = connection.Tools.Select(t => new McpToolInfoDto { Name = t.Name, Description = t.Description }).ToList()
        };
      }
      catch (Exception ex)
      {
        return new McpTestResultDto { Ok = false, Error = ex.Message };
      }
    }

    public async Task<McpConnection> ConnectAsync(string url, CancellationToken cancellationToken = default)
    {
      using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
      timeout.CancelAfter(ConnectTimeout);

      var transport = new HttpClientTransport(new HttpClientTransportOptions
      {
        Endpoint = new Uri(url),
        Name = "workshop-mcp-client"
      });

      var client = await McpClient.CreateAsync(transport, cancellationToken: timeout.Token);
      try
      {
        var tools = await client.ListToolsAsync(cancellationToken: timeout.Token);
        return new McpConnection(client, tools);
      }
      catch
      {
        await client.DisposeAsync();
        throw;
      }
    }
  }
}
