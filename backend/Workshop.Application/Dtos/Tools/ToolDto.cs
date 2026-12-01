namespace Workshop.Application.Dtos.Tools
{
  public class ToolDto
  {
    public int Id { get; set; }

    public string FunctionKey { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string StatusText { get; set; } = string.Empty;

    public bool Active { get; set; }
  }
}
