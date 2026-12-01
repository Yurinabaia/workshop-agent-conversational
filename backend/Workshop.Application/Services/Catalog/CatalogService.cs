using Workshop.Application.Dtos.Catalog;

namespace Workshop.Application.Services.Catalog
{
  public class CatalogService : ICatalogService
  {
    public CatalogDto Get() => new()
    {
      Functions = FunctionCatalog.All.Select(f => new CatalogFunctionDto
      {
        Key = f.Key,
        DefaultDescription = f.DefaultDescription,
        DefaultStatusText = f.DefaultStatusText
      }).ToList(),
      Resources = ResourceCatalog.Keys().ToList(),
      Scripts = ScriptCatalog.All.Select(s => new CatalogScriptDto { Key = s.Key, Description = s.Description }).ToList()
    };
  }
}
