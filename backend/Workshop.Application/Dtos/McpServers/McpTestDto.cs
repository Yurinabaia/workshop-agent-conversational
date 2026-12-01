namespace Workshop.Application.Dtos.McpServers
{
  public class McpTestRequestDto
  {
    public string Url { get; set; } = string.Empty;
  }

  public class McpToolInfoDto
  {
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
  }

  public class McpTestResultDto
  {
    public bool Ok { get; set; }
    public string? Error { get; set; }
    public string? ServerName { get; set; }
    public List<McpToolInfoDto> Tools { get; set; } = [];
  }
}
