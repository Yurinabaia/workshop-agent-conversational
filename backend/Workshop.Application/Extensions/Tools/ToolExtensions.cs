using Workshop.Application.Dtos.Tools;
using Workshop.Domain.Entities.Tools;

namespace Workshop.Application.Extensions.Tools
{
  public static class ToolExtensions
  {
    public static ToolDto ToDto(this ToolEntity entity) => new()
    {
      Id = entity.Id,
      FunctionKey = entity.FunctionKey,
      Description = entity.Description,
      StatusText = entity.StatusText,
      Active = entity.Active
    };

    public static ToolEntity ToEntity(this ToolDto dto) => new()
    {
      Id = dto.Id,
      FunctionKey = dto.FunctionKey,
      Description = dto.Description,
      StatusText = dto.StatusText,
      Active = dto.Active
    };
  }
}
