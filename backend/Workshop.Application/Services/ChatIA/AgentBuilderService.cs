using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Workshop.Application.Common.Interfaces.Persistence;
using Workshop.Application.Common.Interfaces.Services;
using Workshop.Application.Extensions.Skills;
using Workshop.Application.Services.Catalog;
using Workshop.Application.Services.McpServers;
using Workshop.Domain.Entities.AgentSettings;
using Workshop.Domain.Entities.McpServers;
using Workshop.Domain.Entities.Skills;
using Workshop.Domain.Entities.Tools;

namespace Workshop.Application.Services.ChatIA
{
  /// <summary>
  /// É aqui que a configuração salva é APLICADA ao agente:
  /// system prompt → ChatOptions.Instructions; ferramentas → AIFunction; skills → AgentSkillsProvider;
  /// servidores MCP → ferramentas descobertas em tempo de execução.
  /// </summary>
  public class AgentBuilderService(
    IUnitOfWork unitOfWork,
    IChatClientProvider chatClientProvider,
    IMcpConnectorService mcpConnector,
    IScreenStateAccessor screenState,
    ILogger<AgentBuilderService> logger) : IAgentBuilderService
  {
    public async Task<BuiltAgent> BuildAsync(CancellationToken cancellationToken = default)
    {
      var settings = await unitOfWork.Repository<AgentSettingsEntity>().GetFirstAsync(e => e.Id == 1, asNoTracking: true)
        ?? throw new Exception("Configuração do agente não encontrada. 404");

      var tools = new List<AITool>();
      var resources = new List<IAsyncDisposable>();

      // 1) Ferramentas (function calling) do catálogo do backend, com a descrição definida na tela.
      var toolEntities = await unitOfWork.Repository<ToolEntity>().WhereAsync(t => t.Active, e => e.Id, asNoTracking: true);
      foreach (var tool in toolEntities)
      {
        var catalogFunction = FunctionCatalog.Find(tool.FunctionKey);
        if (catalogFunction is null)
        {
          logger.LogWarning("Função {Key} não existe mais no catálogo; ignorada.", tool.FunctionKey);
          continue;
        }
        tools.Add(catalogFunction.Create(tool.Description));
      }

      // 2) Servidores MCP: conecta, lista e filtra pelas ferramentas habilitadas.
      var servers = await unitOfWork.Repository<McpServerEntity>().WhereAsync(s => s.Active, e => e.Id, asNoTracking: true);
      foreach (var server in servers)
      {
        var enabled = SkillExtensions.ParseList(server.EnabledTools);
        if (enabled.Count == 0) continue;
        try
        {
          var connection = await mcpConnector.ConnectAsync(server.Url, cancellationToken);
          resources.Add(connection);
          tools.AddRange(connection.Tools.Where(t => enabled.Contains(t.Name)));
        }
        catch (Exception ex)
        {
          // A demo principal deve funcionar mesmo com o MCP fora do ar.
          logger.LogWarning(ex, "Servidor MCP '{Name}' indisponível; ferramentas ignoradas.", server.Name);
        }
      }

      // 3) Skills (nativo do framework): AgentInlineSkill + AgentSkillsProvider.
      var skillEntities = await unitOfWork.Repository<SkillEntity>().WhereAsync(s => s.Active, e => e.Id, asNoTracking: true);
      var skills = skillEntities.Select(BuildSkill).ToList();

      var options = new ChatClientAgentOptions
      {
        Name = settings.Name,
        Description = "Apresentador do workshop de agentes conversacionais",
        ChatOptions = new ChatOptions
        {
          Instructions = settings.SystemPrompt,
          Tools = tools
        }
      };

      if (skills.Count > 0)
      {
        // Aprovação desligada porque este é um demo local; em produção mantenha o padrão (exige aprovação).
        options.AIContextProviders =
        [
          new AgentSkillsProvider(skills, new AgentSkillsProviderOptions
          {
            DisableLoadSkillApproval = true,
            DisableReadSkillResourceApproval = true,
            DisableRunSkillScriptApproval = true
          })
        ];
      }

      // O wrapper injeta o estado da tela (enviado pelo Angular no "state" do AG-UI) em cada chamada ao modelo.
      var chatClient = new ScreenStateChatClient(chatClientProvider.CreateChatClient(), screenState);
      var agent = chatClient.AsAIAgent(options);
      return new BuiltAgent(agent, resources);
    }

    private AgentSkill BuildSkill(SkillEntity entity)
    {
      var skill = new AgentInlineSkill(ToSlug(entity.Name), entity.Description, entity.Instructions);

      foreach (var key in SkillExtensions.ParseList(entity.Resources))
      {
        var content = ResourceCatalog.Read(key);
        if (content is not null) skill.AddResource(key, content, $"Documento de referência {key}");
      }

      foreach (var key in SkillExtensions.ParseList(entity.Scripts))
      {
        var script = ScriptCatalog.Find(key);
        if (script is not null) skill.AddScript(script.Key, script.Handler, script.Description);
      }

      return skill;
    }

    /// <summary>"Apresentar o workshop" → "apresentar-o-workshop" (formato exigido para nomes de skill).</summary>
    public static string ToSlug(string name)
    {
      var normalized = name.Normalize(NormalizationForm.FormD);
      var sb = new StringBuilder();
      foreach (var c in normalized)
        if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);

      var slug = Regex.Replace(sb.ToString().ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
      if (slug.Length > 64) slug = slug[..64].Trim('-');
      return slug.Length == 0 ? "skill" : slug;
    }
  }
}
