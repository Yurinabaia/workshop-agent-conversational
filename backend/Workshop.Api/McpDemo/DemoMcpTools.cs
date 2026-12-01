using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Workshop.Api.McpDemo
{
  /// <summary>
  /// Servidor MCP de demonstração embutido (endpoint /mcp-demo). Serve para você cadastrar
  /// "http://localhost:5080/mcp-demo" na aba MCP e ver o fluxo de ponta a ponta.
  /// A demonstração principal NÃO depende dele.
  /// </summary>
  [McpServerToolType]
  public class DemoMcpTools
  {
    private static readonly string[] Dicas =
    [
      "Descreva bem as ferramentas: o modelo escolhe pela descrição.",
      "Prompts curtos e objetivos costumam funcionar melhor que textos enormes.",
      "Teste o agente com perguntas fora do escopo para validar os limites do prompt.",
      "Se a ferramenta não for chamada, revise a descrição antes de culpar o modelo."
    ];

    [McpServerTool(Name = "dica_do_workshop"), Description("Retorna uma dica aleatória sobre como construir bons agentes.")]
    public static string DicaDoWorkshop() => Dicas[Random.Shared.Next(Dicas.Length)];

    [McpServerTool(Name = "sortear_numero"), Description("Sorteia um número inteiro entre 1 e o máximo informado.")]
    public static int SortearNumero([Description("Valor máximo (inclusive).")] int maximo = 100) =>
      Random.Shared.Next(1, Math.Max(2, maximo + 1));
  }
}
