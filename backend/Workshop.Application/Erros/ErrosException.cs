namespace Workshop.Application.Erros
{
  /// <summary>
  /// Converte a mensagem das exceções em status HTTP. Convenção do projeto:
  /// o serviço lança <c>new Exception("Mensagem 404")</c> e o sufixo define o status.
  /// </summary>
  public class ErrosException : IServiceException
  {
    private static readonly int[] KnownStatus = [400, 401, 403, 404, 409];

    public string ErroReturn { get; private set; } = string.Empty;
    public int StatusReturn { get; private set; }

    public void Exceptions(string erro)
    {
      foreach (var status in KnownStatus)
      {
        var suffix = $" {status}";
        if (erro.Contains(suffix))
        {
          ErroReturn = erro.Replace(suffix, "").Trim();
          StatusReturn = status;
          return;
        }
      }

      ErroReturn = erro.Trim();
      StatusReturn = 500;
    }
  }
}
