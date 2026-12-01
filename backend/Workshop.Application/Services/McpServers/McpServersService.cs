using System.Text.Json;
using Workshop.Application.Common.Interfaces.Persistence;
using Workshop.Application.Dtos.McpServers;
using Workshop.Application.Extensions.McpServers;
using Workshop.Domain.Entities.McpServers;

namespace Workshop.Application.Services.McpServers
{
  public class McpServersService(IUnitOfWork unitOfWork) : IMcpServersService
  {
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<List<McpServerDto>> GetAllAsync()
    {
      var repo = _unitOfWork.Repository<McpServerEntity>();
      var entities = await repo.WhereAsync(_ => true, e => e.Id, asNoTracking: true);
      return entities.Select(e => e.ToDto()).ToList();
    }

    public async Task<McpServerDto> GetByIdAsync(int id)
    {
      var repo = _unitOfWork.Repository<McpServerEntity>();
      var entity = await repo.GetFirstAsync(e => e.Id == id, asNoTracking: true)
        ?? throw new Exception($"Servidor MCP {id} não encontrado. 404");
      return entity.ToDto();
    }

    public async Task<McpServerDto> CreateAsync(McpServerDto dto)
    {
      Validate(dto);
      var repo = _unitOfWork.Repository<McpServerEntity>();
      var entity = dto.ToEntity();
      entity.Id = 0;
      await repo.AddAsync(entity);
      await _unitOfWork.CommitAsync();
      return entity.ToDto();
    }

    public async Task<McpServerDto> UpdateAsync(McpServerDto dto)
    {
      Validate(dto);
      var repo = _unitOfWork.Repository<McpServerEntity>();
      var entity = await repo.GetFirstAsync(e => e.Id == dto.Id)
        ?? throw new Exception($"Servidor MCP {dto.Id} não encontrado. 404");

      entity.Name = dto.Name;
      entity.Url = dto.Url;
      entity.Active = dto.Active;
      entity.EnabledTools = JsonSerializer.Serialize(dto.EnabledTools);
      await _unitOfWork.CommitAsync();
      return entity.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
      var repo = _unitOfWork.Repository<McpServerEntity>();
      var entity = await repo.GetFirstAsync(e => e.Id == id)
        ?? throw new Exception($"Servidor MCP {id} não encontrado. 404");
      repo.Remove(entity);
      await _unitOfWork.CommitAsync();
    }

    private static void Validate(McpServerDto dto)
    {
      if (string.IsNullOrWhiteSpace(dto.Name))
        throw new Exception("O nome do servidor MCP é obrigatório. 400");
      if (!Uri.TryCreate(dto.Url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
        throw new Exception("Informe uma URL http(s) válida para o servidor MCP. 400");
    }
  }
}
