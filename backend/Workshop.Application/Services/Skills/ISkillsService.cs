using Workshop.Application.Dtos.Skills;

namespace Workshop.Application.Services.Skills
{
  public interface ISkillsService
  {
    Task<List<SkillDto>> GetAllAsync();
    Task<SkillDto> GetByIdAsync(int id);
    Task<SkillDto> CreateAsync(SkillDto dto);
    Task<SkillDto> UpdateAsync(SkillDto dto);
    Task DeleteAsync(int id);
  }
}
