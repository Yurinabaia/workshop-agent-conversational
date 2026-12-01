using Workshop.Application.Common.Interfaces.Persistence;
using Workshop.Application.Dtos.Tools;
using Workshop.Application.Extensions.Tools;
using Workshop.Application.Services.Catalog;
using Workshop.Domain.Entities.Tools;

namespace Workshop.Application.Services.Tools
{
  public class ToolsService(IUnitOfWork unitOfWork) : IToolsService
  {
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<List<ToolDto>> GetAllAsync()
    {
      var repo = _unitOfWork.Repository<ToolEntity>();
      var entities = await repo.WhereAsync(_ => true, e => e.Id, asNoTracking: true);
      return entities.Select(e => e.ToDto()).ToList();
    }

    public async Task<ToolDto> GetByIdAsync(int id)
    {
      var repo = _unitOfWork.Repository<ToolEntity>();
      var entity = await repo.GetFirstAsync(e => e.Id == id, asNoTracking: true)
        ?? throw new Exception($"Ferramenta {id} não encontrada. 404");
      return entity.ToDto();
    }

    public async Task<ToolDto> CreateAsync(ToolDto dto)
    {
      Validate(dto);
      var repo = _unitOfWork.Repository<ToolEntity>();
      if (await repo.AnyAsync(e => e.FunctionKey == dto.FunctionKey))
        throw new Exception($"A função '{dto.FunctionKey}' já está cadastrada. 409");

      var entity = dto.ToEntity();
      entity.Id = 0;
      await repo.AddAsync(entity);
      await _unitOfWork.CommitAsync();
      return entity.ToDto();
    }

    public async Task<ToolDto> UpdateAsync(ToolDto dto)
    {
      Validate(dto);
      var repo = _unitOfWork.Repository<ToolEntity>();
      var entity = await repo.GetFirstAsync(e => e.Id == dto.Id)
        ?? throw new Exception($"Ferramenta {dto.Id} não encontrada. 404");

      if (await repo.AnyAsync(e => e.FunctionKey == dto.FunctionKey && e.Id != dto.Id))
        throw new Exception($"A função '{dto.FunctionKey}' já está cadastrada. 409");

      entity.FunctionKey = dto.FunctionKey;
      entity.Description = dto.Description;
      entity.StatusText = dto.StatusText;
      entity.Active = dto.Active;
      await _unitOfWork.CommitAsync();
      return entity.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
      var repo = _unitOfWork.Repository<ToolEntity>();
      var entity = await repo.GetFirstAsync(e => e.Id == id)
        ?? throw new Exception($"Ferramenta {id} não encontrada. 404");
      repo.Remove(entity);
      await _unitOfWork.CommitAsync();
    }

    private static void Validate(ToolDto dto)
    {
      // Somente funções aprovadas no backend podem ser cadastradas: nada é executado a partir de texto livre.
      if (FunctionCatalog.Find(dto.FunctionKey) is null)
        throw new Exception($"A função '{dto.FunctionKey}' não existe no catálogo do backend. 400");
      if (string.IsNullOrWhiteSpace(dto.Description))
        throw new Exception("A descrição da ferramenta é obrigatória. 400");
    }
  }
}
