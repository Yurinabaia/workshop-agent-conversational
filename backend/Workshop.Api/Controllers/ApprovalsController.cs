using Microsoft.AspNetCore.Mvc;
using Workshop.Api.Filter;
using Workshop.Application.Dtos.Approvals;
using Workshop.Application.Services.Approvals;

namespace Workshop.Api.Controllers
{
  [ApiController]
  [ErrorHandlingFilter]
  [Route("api/approvals")]
  public class ApprovalsController : ControllerBase
  {
    /// <summary>Decisão da pessoa (Aprovar/Reprovar) sobre uma chamada de "solicitarAprovacao" em andamento.</summary>
    [HttpPost("{toolCallId}")]
    public IActionResult Decide(string toolCallId, [FromBody] DecideApprovalDto dto)
    {
      if (string.IsNullOrWhiteSpace(toolCallId) || toolCallId.Length > 100) throw new Exception("Identificador de aprovação inválido 400");
      if (dto.Motivo is { Length: > 500 }) throw new Exception("Motivo muito longo (máximo 500) 400");
      if (!ApprovalCoordinator.Decide(toolCallId, dto.Aprovado, dto.Motivo)) throw new Exception("Esta aprovação já foi decidida 409");
      return NoContent();
    }
  }
}
