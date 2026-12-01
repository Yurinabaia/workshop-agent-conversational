using Microsoft.Agents.AI;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace Workshop.Application.Services.ChatIA
{
  public class ConversationAgentCache(IMemoryCache cache, IServiceScopeFactory scopeFactory) : IConversationAgentCache
  {
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

    public async Task<AIAgent> GetOrCreateAsync(string? conversationId, CancellationToken cancellationToken = default)
    {
      var key = "agent:" + (string.IsNullOrWhiteSpace(conversationId) ? Guid.NewGuid().ToString("N") : conversationId);
      if (cache.TryGetValue(key, out BuiltAgent? existing) && existing is not null)
        return existing.Agent;

      BuiltAgent built;
      using (var scope = scopeFactory.CreateScope())
      {
        built = await scope.ServiceProvider.GetRequiredService<IAgentBuilderService>().BuildAsync(cancellationToken);
      }

      var options = new MemoryCacheEntryOptions { SlidingExpiration = Lifetime };
      options.RegisterPostEvictionCallback((_, value, _, _) =>
      {
        if (value is BuiltAgent b) _ = b.DisposeAsync().AsTask();
      });
      cache.Set(key, built, options);
      return built.Agent;
    }
  }
}
