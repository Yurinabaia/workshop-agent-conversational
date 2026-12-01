using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Workshop.Api.Common;
using Workshop.Api.Middleware;
using Workshop.Infrastructure;

// Chaves do provedor de IA ficam no backend: .env (não versionado) ou variáveis de ambiente.
EnvFileLoader.Load();

var builder = WebApplication.CreateBuilder(args);

Workshop.Application.DependencyInjection.AddApplication(builder.Services);
builder.Services.AddInfrastructure(builder.Configuration);
// Tempo máximo que o agente espera a decisão humana (padrão 120 s). Ex.: Approvals__TimeoutSeconds=300.
Workshop.Application.Services.Approvals.ApprovalCoordinator.Timeout =
  TimeSpan.FromSeconds(builder.Configuration.GetValue("Approvals:TimeoutSeconds", 120));

builder.Services.AddControllers();

// AG-UI: protocolo de eventos (SSE) entre a interface e o agente.
builder.Services.AddAGUIServer();

// Servidor MCP de demonstração (opcional): http://localhost:5080/mcp-demo
builder.Services.AddMcpServer()
  .WithHttpTransport(options => options.Stateless = true)
  .WithTools<Workshop.Api.McpDemo.DemoMcpTools>();

builder.Services.AddCors(options =>
{
  options.AddPolicy("CorsPolicy", policy => policy
    .WithOrigins("http://localhost:4200")
    .AllowAnyMethod()
    .AllowAnyHeader());
});

var app = builder.Build();

app.Services.InitializeDatabase();

app.UseCors("CorsPolicy");
app.UseMiddleware<ConversationAgentMiddleware>();

app.MapControllers();
app.MapMcp("/mcp-demo");

// O agente de cada conversa vem do middleware (montado com a configuração salva).
app.MapAGUIServer("/agui", context => (AIAgent)context.Items[ConversationAgentMiddleware.AgentItemKey]!);

app.Run();
