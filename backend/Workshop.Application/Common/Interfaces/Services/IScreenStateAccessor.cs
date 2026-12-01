namespace Workshop.Application.Common.Interfaces.Services
{
  /// <summary>
  /// Estado da tela do usuário (JSON) enviado pelo Angular no campo "state" do AG-UI
  /// na requisição em andamento. É o canal tela → agente.
  /// </summary>
  public interface IScreenStateAccessor
  {
    string? Current { get; set; }
  }
}
