using Microsoft.AspNetCore.Mvc;
using Workshop.Api.Filter;
using Workshop.Application.Dtos.Tools;
using Workshop.Application.Services.Tools;

namespace Workshop.Api.Controllers
{
  [ApiController]
  [ErrorHandlingFilter]
  [Route("api/tools")]
  public class ToolsController(IToolsService toolsService) : ControllerBase
  {
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await toolsService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await toolsService.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ToolDto dto)
    {
      var result = await toolsService.CreateAsync(dto);
      return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ToolDto dto)
    {
      dto.Id = id;
      return Ok(await toolsService.UpdateAsync(dto));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
      await toolsService.DeleteAsync(id);
      return NoContent();
    }
  }
}
