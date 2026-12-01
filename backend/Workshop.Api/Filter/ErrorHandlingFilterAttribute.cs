using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Workshop.Application.Erros;

namespace Workshop.Api.Filter
{
  // Converte exceções em ProblemDetails (RFC 7807). O sufixo " 404", " 409"... da mensagem define o status.
  public class ErrorHandlingFilterAttribute : ExceptionFilterAttribute
  {
    public override void OnException(ExceptionContext context)
    {
      var errosException = new ErrosException();
      errosException.Exceptions(context.Exception.Message);

      var problemDetails = new ProblemDetails
      {
        Type = "https://datatracker.ietf.org/doc/html/rfc7807",
        Title = errosException.ErroReturn,
        Status = errosException.StatusReturn
      };

      context.Result = new ObjectResult(problemDetails) { StatusCode = errosException.StatusReturn };
      context.ExceptionHandled = true;
    }
  }
}
