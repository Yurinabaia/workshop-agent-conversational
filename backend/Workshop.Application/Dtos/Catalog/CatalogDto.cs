namespace Workshop.Application.Dtos.Catalog
{
  public class CatalogFunctionDto
  {
    public string Key { get; set; } = string.Empty;
    public string DefaultDescription { get; set; } = string.Empty;
    public string DefaultStatusText { get; set; } = string.Empty;
  }

  public class CatalogScriptDto
  {
    public string Key { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
  }

  /// <summary>O que o backend aprovou: a interface só pode escolher entre estes itens.</summary>
  public class CatalogDto
  {
    public List<CatalogFunctionDto> Functions { get; set; } = [];
    public List<string> Resources { get; set; } = [];
    public List<CatalogScriptDto> Scripts { get; set; } = [];
  }
}
