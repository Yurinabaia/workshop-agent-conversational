using Microsoft.AspNetCore.Mvc;
using Workshop.Api.Filter;
using Workshop.Application.Dtos.Skills;
using Workshop.Application.Services.Skills;

namespace Workshop.Api.Controllers
{
  [ApiController]
  [ErrorHandlingFilter]
  [Route("api/skills")]
  public class SkillsController(ISkillsService skillsService) : ControllerBase
  {
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await skillsService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await skillsService.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SkillDto dto)
    {
      var result = await skillsService.CreateAsync(dto);
      return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SkillDto dto)
    {
      dto.Id = id;
      return Ok(await skillsService.UpdateAsync(dto));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
      await skillsService.DeleteAsync(id);
      return NoContent();
    }
  }
}
