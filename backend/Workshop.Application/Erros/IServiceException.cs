namespace Workshop.Application.Erros
{
  public interface IServiceException
  {
    void Exceptions(string erro);
    public string? ErroReturn { get; }
    public int StatusReturn { get; }
  }
}
