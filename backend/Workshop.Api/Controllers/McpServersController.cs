using Microsoft.AspNetCore.Mvc;
using Workshop.Api.Filter;
using Workshop.Application.Dtos.McpServers;
using Workshop.Application.Services.McpServers;

namespace Workshop.Api.Controllers
{
  [ApiController]
  [ErrorHandlingFilter]
  [Route("api/mcp-servers")]
  public class McpServersController(IMcpServersService mcpServersService, IMcpConnectorService mcpConnectorService) : ControllerBase
  {
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await mcpServersService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await mcpServersService.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] McpServerDto dto)
    {
      var result = await mcpServersService.CreateAsync(dto);
      return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] McpServerDto dto)
    {
      dto.Id = id;
      return Ok(await mcpServersService.UpdateAsync(dto));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
      await mcpServersService.DeleteAsync(id);
      return NoContent();
    }

    /// <summary>Testa a conexão com a URL informada e lista as ferramentas do servidor.</summary>
    [HttpPost("test")]
    public async Task<IActionResult> Test([FromBody] McpTestRequestDto request, CancellationToken cancellationToken)
    {
      if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
        return Ok(new McpTestResultDto { Ok = false, Error = "Informe uma URL http(s) válida." });

      return Ok(await mcpConnectorService.TestAsync(request.Url, cancellationToken));
    }
  }
}
