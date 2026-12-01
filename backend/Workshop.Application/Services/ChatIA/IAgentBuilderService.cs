namespace Workshop.Application.Services.ChatIA
{
  public interface IAgentBuilderService
  {
    /// <summary>Lê a configuração salva (prompt, ferramentas, skills, MCP) e monta um agente novo.</summary>
    Task<BuiltAgent> BuildAsync(CancellationToken cancellationToken = default);
  }
}
