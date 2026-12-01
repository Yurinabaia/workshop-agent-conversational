namespace Workshop.Application.Services.Catalog
{
  public record AgendaItem(string Horario, string Titulo, string Palestrante);

  public record EstatisticaSessao(string Sessao, int Inscritos, double NotaSatisfacao);

  /// <summary>Dados fictícios do workshop, usados pelas ferramentas consultarAgenda e consultarEstatisticas.</summary>
  public static class AgendaData
  {
    public static readonly IReadOnlyList<AgendaItem> Itens =
    [
      new("09:00 - 09:30", "Abertura e boas-vindas", "Equipe do workshop"),
      new("09:30 - 10:30", "O que é um agente conversacional", "Atlas (apresentador virtual)"),
      new("10:30 - 10:45", "Intervalo para o café", "—"),
      new("10:45 - 11:45", "Ferramentas e skills: dando poderes ao agente", "Marina Costa"),
      new("11:45 - 12:30", "MCP: conectando o agente ao mundo", "Rafael Lima"),
      new("12:30 - 13:30", "Almoço", "—"),
      new("13:30 - 14:30", "AG-UI: interfaces com streaming", "Juliana Prado"),
      new("14:30 - 15:00", "Perguntas e encerramento", "Equipe do workshop"),
    ];

    public static readonly IReadOnlyList<EstatisticaSessao> Estatisticas =
    [
      new("Abertura e boas-vindas", 120, 8.4),
      new("O que é um agente conversacional", 118, 9.1),
      new("Ferramentas e skills", 96, 9.3),
      new("MCP", 74, 8.7),
      new("AG-UI", 61, 8.9),
      new("Perguntas e encerramento", 88, 9.0),
    ];
  }
}
