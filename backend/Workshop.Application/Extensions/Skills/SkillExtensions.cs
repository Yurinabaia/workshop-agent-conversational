using System.Text.Json;
using Workshop.Application.Dtos.Skills;
using Workshop.Domain.Entities.Skills;

namespace Workshop.Application.Extensions.Skills
{
  public static class SkillExtensions
  {
    public static List<string> ParseList(string? json) =>
      string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<string>>(json) ?? [];

    public static SkillDto ToDto(this SkillEntity entity) => new()
    {
      Id = entity.Id,
      Name = entity.Name,
      Description = entity.Description,
      Instructions = entity.Instructions,
      Active = entity.Active,
      Resources = ParseList(entity.Resources),
      Scripts = ParseList(entity.Scripts)
    };

    public static SkillEntity ToEntity(this SkillDto dto) => new()
    {
      Id = dto.Id,
      Name = dto.Name,
      Description = dto.Description,
      Instructions = dto.Instructions,
      Active = dto.Active,
      Resources = JsonSerializer.Serialize(dto.Resources),
      Scripts = JsonSerializer.Serialize(dto.Scripts)
    };
  }
}
