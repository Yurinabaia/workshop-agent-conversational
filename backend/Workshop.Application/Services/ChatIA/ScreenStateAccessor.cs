using Workshop.Application.Common.Interfaces.Services;

namespace Workshop.Application.Services.ChatIA
{
  /// <summary>Guarda o estado da tela por requisição (AsyncLocal), sem vazar entre conversas simultâneas.</summary>
  public class ScreenStateAccessor : IScreenStateAccessor
  {
    private static readonly AsyncLocal<string?> _current = new();

    public string? Current
    {
      get => _current.Value;
      set => _current.Value = value;
    }
  }
}
