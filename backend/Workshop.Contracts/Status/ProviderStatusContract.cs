namespace Workshop.Contracts.Status
{
  /// <summary>Estado do provedor de IA, exibido na interface para avisar quando falta a chave.</summary>
  public class ProviderStatusContract
  {
    public string Provider { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public bool Configured { get; set; }
    public string? Message { get; set; }
  }
}
