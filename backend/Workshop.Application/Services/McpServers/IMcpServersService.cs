using Workshop.Application.Dtos.McpServers;

namespace Workshop.Application.Services.McpServers
{
  public interface IMcpServersService
  {
    Task<List<McpServerDto>> GetAllAsync();
    Task<McpServerDto> GetByIdAsync(int id);
    Task<McpServerDto> CreateAsync(McpServerDto dto);
    Task<McpServerDto> UpdateAsync(McpServerDto dto);
    Task DeleteAsync(int id);
  }
}
