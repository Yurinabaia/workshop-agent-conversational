using Microsoft.Extensions.DependencyInjection;
using Workshop.Application.Common.Interfaces.Services;
using Workshop.Application.Services.AgentSettings;
using Workshop.Application.Services.Catalog;
using Workshop.Application.Services.ChatIA;
using Workshop.Application.Services.McpServers;
using Workshop.Application.Services.Skills;
using Workshop.Application.Services.Tools;

namespace Workshop.Application
{
  public static class DependencyInjection
  {
    public static IServiceCollection AddApplication(IServiceCollection services)
    {
      services.AddMemoryCache();

      services.AddScoped<IAgentSettingsService, AgentSettingsService>();
      services.AddScoped<IToolsService, ToolsService>();
      services.AddScoped<ISkillsService, SkillsService>();
      services.AddScoped<IMcpServersService, McpServersService>();
      services.AddScoped<ICatalogService, CatalogService>();
      services.AddScoped<IAgentBuilderService, AgentBuilderService>();

      services.AddSingleton<IScreenStateAccessor, ScreenStateAccessor>();
      services.AddSingleton<IMcpConnectorService, McpConnectorService>();
      services.AddSingleton<IConversationAgentCache, ConversationAgentCache>();
      return services;
    }
  }
}
