using Microsoft.AspNetCore.Mvc;
using Workshop.Api.Filter;
using Workshop.Application.Common.Interfaces.Services;
using Workshop.Application.Services.Catalog;

namespace Workshop.Api.Controllers
{
  [ApiController]
  [ErrorHandlingFilter]
  [Route("api")]
  public class CatalogController(ICatalogService catalogService, IChatClientProvider chatClientProvider) : ControllerBase
  {
    /// <summary>Funções, recursos e scripts aprovados no backend (o que a interface pode escolher).</summary>
    [HttpGet("catalog")]
    public IActionResult GetCatalog() => Ok(catalogService.Get());

    /// <summary>Estado do provedor de IA (chave configurada ou não).</summary>
    [HttpGet("status")]
    public IActionResult GetStatus() => Ok(chatClientProvider.GetStatus());
  }
}
