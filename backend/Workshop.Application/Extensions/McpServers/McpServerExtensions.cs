using System.Text.Json;
using Workshop.Application.Dtos.McpServers;
using Workshop.Application.Extensions.Skills;
using Workshop.Domain.Entities.McpServers;

namespace Workshop.Application.Extensions.McpServers
{
  public static class McpServerExtensions
  {
    public static McpServerDto ToDto(this McpServerEntity entity) => new()
    {
      Id = entity.Id,
      Name = entity.Name,
      Url = entity.Url,
      Active = entity.Active,
      EnabledTools = SkillExtensions.ParseList(entity.EnabledTools)
    };

    public static McpServerEntity ToEntity(this McpServerDto dto) => new()
    {
      Id = dto.Id,
      Name = dto.Name,
      Url = dto.Url,
      Active = dto.Active,
      EnabledTools = JsonSerializer.Serialize(dto.EnabledTools)
    };
  }
}
