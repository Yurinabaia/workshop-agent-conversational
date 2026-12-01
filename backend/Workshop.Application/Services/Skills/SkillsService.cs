using System.Text.Json;
using Workshop.Application.Common.Interfaces.Persistence;
using Workshop.Application.Dtos.Skills;
using Workshop.Application.Extensions.Skills;
using Workshop.Application.Services.Catalog;
using Workshop.Domain.Entities.Skills;

namespace Workshop.Application.Services.Skills
{
  public class SkillsService(IUnitOfWork unitOfWork) : ISkillsService
  {
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<List<SkillDto>> GetAllAsync()
    {
      var repo = _unitOfWork.Repository<SkillEntity>();
      var entities = await repo.WhereAsync(_ => true, e => e.Id, asNoTracking: true);
      return entities.Select(e => e.ToDto()).ToList();
    }

    public async Task<SkillDto> GetByIdAsync(int id)
    {
      var repo = _unitOfWork.Repository<SkillEntity>();
      var entity = await repo.GetFirstAsync(e => e.Id == id, asNoTracking: true)
        ?? throw new Exception($"Skill {id} não encontrada. 404");
      return entity.ToDto();
    }

    public async Task<SkillDto> CreateAsync(SkillDto dto)
    {
      Validate(dto);
      var repo = _unitOfWork.Repository<SkillEntity>();
      if (await repo.AnyAsync(e => e.Name == dto.Name))
        throw new Exception($"Já existe uma skill chamada '{dto.Name}'. 409");

      var entity = dto.ToEntity();
      entity.Id = 0;
      await repo.AddAsync(entity);
      await _unitOfWork.CommitAsync();
      return entity.ToDto();
    }

    public async Task<SkillDto> UpdateAsync(SkillDto dto)
    {
      Validate(dto);
      var repo = _unitOfWork.Repository<SkillEntity>();
      var entity = await repo.GetFirstAsync(e => e.Id == dto.Id)
        ?? throw new Exception($"Skill {dto.Id} não encontrada. 404");

      if (await repo.AnyAsync(e => e.Name == dto.Name && e.Id != dto.Id))
        throw new Exception($"Já existe uma skill chamada '{dto.Name}'. 409");

      entity.Name = dto.Name;
      entity.Description = dto.Description;
      entity.Instructions = dto.Instructions;
      entity.Active = dto.Active;
      entity.Resources = JsonSerializer.Serialize(dto.Resources);
      entity.Scripts = JsonSerializer.Serialize(dto.Scripts);
      await _unitOfWork.CommitAsync();
      return entity.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
      var repo = _unitOfWork.Repository<SkillEntity>();
      var entity = await repo.GetFirstAsync(e => e.Id == id)
        ?? throw new Exception($"Skill {id} não encontrada. 404");
      repo.Remove(entity);
      await _unitOfWork.CommitAsync();
    }

    private static void Validate(SkillDto dto)
    {
      if (string.IsNullOrWhiteSpace(dto.Name))
        throw new Exception("O nome da skill é obrigatório. 400");
      if (string.IsNullOrWhiteSpace(dto.Description))
        throw new Exception("A descrição da skill é obrigatória. 400");
      if (string.IsNullOrWhiteSpace(dto.Instructions))
        throw new Exception("As instruções da skill são obrigatórias. 400");

      // Recursos e scripts só podem vir do catálogo aprovado no backend.
      var approvedResources = ResourceCatalog.Keys();
      foreach (var r in dto.Resources.Where(r => !approvedResources.Contains(r)))
        throw new Exception($"O recurso '{r}' não é um arquivo aprovado. 400");
      foreach (var s in dto.Scripts.Where(s => ScriptCatalog.Find(s) is null))
        throw new Exception($"O script '{s}' não existe no catálogo aprovado. 400");
    }
  }
}
