using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Workshop.Application.Services.Catalog
{
  /// <summary>Uma função C# aprovada que pode ser exposta ao agente como ferramenta.</summary>
  /// <param name="Create">Cria o AIFunction usando a descrição definida na tela de configuração.</param>
  /// <param name="EnabledByDefault">Se já nasce habilitada no banco inicial da demonstração.</param>
  public record CatalogFunction(
    string Key,
    string DefaultDescription,
    string DefaultStatusText,
    Func<string, AIFunction> Create,
    bool EnabledByDefault = false);

  /// <summary>
  /// Catálogo de funções do backend. Para disponibilizar uma nova função ao agente,
  /// basta adicioná-la aqui (veja o passo a passo no README) e cadastrá-la na aba "Ferramentas".
  /// </summary>
  public static class FunctionCatalog
  {
    public static readonly IReadOnlyList<CatalogFunction> All =
    [
      new(
        "consultarAgenda",
        "Consulta a programação (agenda) do workshop: horários, títulos das sessões e palestrantes. Use sempre que o usuário perguntar sobre programação, horários ou intervalos.",
        "Consultando a agenda…",
        description => AIFunctionFactory.Create(ConsultarAgenda, "consultarAgenda", description),
        EnabledByDefault: true),

      new(
        "consultarEstatisticas",
        "Consulta números do workshop por sessão: quantidade de inscritos e nota média de satisfação (0 a 10). Use como fonte de dados quando o usuário pedir comparações, gráficos ou análises.",
        "Consultando estatísticas…",
        description => AIFunctionFactory.Create(ConsultarEstatisticas, "consultarEstatisticas", description),
        EnabledByDefault: true),

      new(
        "exibirGrafico",
        "Desenha um gráfico NA TELA do usuário (fora do chat). Use quando o usuário pedir um gráfico ou quando uma comparação/distribuição/evolução ficar mais clara visualmente. Reutilizar o mesmo id substitui o gráfico existente. Depois de chamar, comente brevemente o que o gráfico mostra.",
        "Montando o gráfico na tela…",
        description => AIFunctionFactory.Create(ExibirGrafico, "exibirGrafico", description),
        EnabledByDefault: true),

      new(
        "exibirInformacao",
        "Mostra um cartão de informação NA TELA do usuário (fora do chat), com título, texto e tópicos opcionais. Use para destacar resumos, avisos ou listas que o usuário queira manter visíveis. Reutilizar o mesmo id substitui o cartão existente.",
        "Exibindo informação na tela…",
        description => AIFunctionFactory.Create(ExibirInformacao, "exibirInformacao", description),
        EnabledByDefault: true),

      new(
        "exibirTabela",
        "Mostra uma TABELA interativa NA TELA do usuário (colunas ordenáveis ao clicar no cabeçalho; linhas clicáveis para selecionar). Use para listas com várias colunas (ex.: sessões com horário, palestrante e inscritos). Reutilizar o mesmo id substitui a tabela.",
        "Montando a tabela na tela…",
        description => AIFunctionFactory.Create(ExibirTabela, "exibirTabela", description),
        EnabledByDefault: true),

      new(
        "exibirChecklist",
        "Mostra um CHECKLIST NA TELA do usuário, com caixas que ele marca. O ESTADO DA TELA informa quais itens estão marcados. Use para tarefas, preparação, passos a cumprir. Reutilizar o mesmo id substitui o checklist (itens com o mesmo texto mantêm a marcação).",
        "Montando o checklist na tela…",
        description => AIFunctionFactory.Create(ExibirChecklist, "exibirChecklist", description),
        EnabledByDefault: true),

      new(
        "exibirOpcoes",
        "Mostra BOTÕES DE ESCOLHA NA TELA do usuário (2 a 6 opções). Quando ele clica, a escolha chega ao chat como uma nova mensagem do usuário. Use para fazer uma pergunta com respostas curtas (ex.: nível de experiência, tema de interesse). Depois de chamar, aguarde a escolha; não responda por ele.",
        "Mostrando opções na tela…",
        description => AIFunctionFactory.Create(ExibirOpcoes, "exibirOpcoes", description),
        EnabledByDefault: true),

      new(
        "exibirLinhaDoTempo",
        "Mostra uma LINHA DO TEMPO NA TELA do usuário, com etapas clicáveis (a etapa clicada é expandida e informada a você pelo ESTADO DA TELA). Use para sequências: programação do dia, passos de um processo, histórico.",
        "Montando a linha do tempo…",
        description => AIFunctionFactory.Create(ExibirLinhaDoTempo, "exibirLinhaDoTempo", description),
        EnabledByDefault: true),

      new(
        "removerDaTela",
        "Remove da tela um gráfico ou cartão pelo id. Consulte o ESTADO DA TELA para saber os ids que estão exibidos.",
        "Removendo item da tela…",
        description => AIFunctionFactory.Create(RemoverDaTela, "removerDaTela", description),
        EnabledByDefault: true),

      new(
        "limparTela",
        "Remove TODOS os gráficos e cartões exibidos na tela.",
        "Limpando a tela…",
        description => AIFunctionFactory.Create(LimparTela, "limparTela", description),
        EnabledByDefault: true),

      new(
        "solicitarAprovacao",
        "Pede a APROVAÇÃO de uma pessoa (human in the loop) antes de uma ação com efeito externo ou difícil de desfazer (enviar mensagem, inscrever, excluir). A execução PAUSA até a pessoa clicar em Aprovar ou Reprovar na tela. Só prossiga com a ação se a decisão for 'aprovado'; se for 'reprovado' ou 'expirado', não execute e informe o usuário.",
        "Aguardando aprovação da pessoa…",
        description => AIFunctionFactory.Create(SolicitarAprovacao, "solicitarAprovacao", description),
        EnabledByDefault: true),

      new(
        "enviarLembrete",
        "Envia um lembrete por e-mail a um participante (SIMULADO: nada é enviado de verdade). É uma ação com efeito externo: ANTES de chamar, use solicitarAprovacao e só envie se a decisão for 'aprovado'.",
        "Enviando lembrete…",
        description => AIFunctionFactory.Create(EnviarLembrete, "enviarLembrete", description),
        EnabledByDefault: true),

      new(
        "obterHoraAtual",
        "Retorna a data e a hora atuais no fuso de Brasília. Use quando o usuário perguntar que horas são ou qual é a data de hoje.",
        "Verificando a hora…",
        description => AIFunctionFactory.Create(ObterHoraAtual, "obterHoraAtual", description)),

      new(
        "buscarPalestrante",
        "Busca informações sobre um palestrante do workshop pelo nome (sessão e horário).",
        "Buscando palestrante…",
        description => AIFunctionFactory.Create(BuscarPalestrante, "buscarPalestrante", description)),
    ];

    public static CatalogFunction? Find(string key) =>
      All.FirstOrDefault(f => string.Equals(f.Key, key, StringComparison.OrdinalIgnoreCase));

    /// <summary>Tipos de gráfico aceitos por exibirGrafico (o Angular desenha com Chart.js).</summary>
    public static readonly string[] ChartTypes = ["barras", "linha", "pizza", "rosca"];

    // ---- Implementações (código real executado no servidor) ----

    private static IEnumerable<AgendaItem> ConsultarAgenda(
      [Description("Filtro opcional por trecho do título ou palestrante, ex.: 'MCP'. Deixe vazio para a programação completa.")]
      string? filtro = null)
    {
      var itens = AgendaData.Itens.AsEnumerable();
      if (!string.IsNullOrWhiteSpace(filtro))
        itens = itens.Where(i =>
          i.Titulo.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
          i.Palestrante.Contains(filtro, StringComparison.OrdinalIgnoreCase));
      return itens.ToList();
    }

    private static IEnumerable<EstatisticaSessao> ConsultarEstatisticas() => AgendaData.Estatisticas;

    /// <summary>
    /// A execução aqui só valida e confirma. Quem DESENHA é o Angular, que observa esta chamada
    /// nos eventos TOOL_CALL_* do AG-UI e renderiza o gráfico fora do chat.
    /// </summary>
    private static object ExibirGrafico(
      [Description("Identificador curto e estável do gráfico, ex.: 'inscritos'. Reutilize para atualizar o mesmo gráfico.")] string id,
      [Description("Título do gráfico.")] string titulo,
      [Description("Tipo do gráfico: 'barras', 'linha', 'pizza' ou 'rosca'.")] string tipo,
      [Description("Rótulos do eixo/fatias, na mesma ordem dos valores. Máximo 40.")] string[] rotulos,
      [Description("Valores numéricos, um para cada rótulo.")] double[] valores,
      [Description("Unidade opcional dos valores, ex.: 'inscritos', 'min', 'pontos'.")] string? unidade = null)
    {
      if (string.IsNullOrWhiteSpace(id)) return new { ok = false, erro = "Informe um id para o gráfico." };
      if (!ChartTypes.Contains(tipo?.Trim().ToLowerInvariant()))
        return new { ok = false, erro = $"Tipo inválido. Use um destes: {string.Join(", ", ChartTypes)}." };
      if (rotulos is null || valores is null || rotulos.Length == 0 || rotulos.Length != valores.Length)
        return new { ok = false, erro = "rotulos e valores devem ter o mesmo tamanho e não podem ser vazios." };
      if (rotulos.Length > 40) return new { ok = false, erro = "Máximo de 40 pontos por gráfico." };

      return new { ok = true, mensagem = $"Gráfico '{titulo}' exibido na tela com {rotulos.Length} ponto(s)." };
    }

    private static object ExibirInformacao(
      [Description("Identificador curto e estável do cartão, ex.: 'resumo'. Reutilize para atualizar o mesmo cartão.")] string id,
      [Description("Título do cartão.")] string titulo,
      [Description("Texto principal do cartão.")] string texto,
      [Description("Tópicos opcionais exibidos como lista.")] string[]? topicos = null)
    {
      if (string.IsNullOrWhiteSpace(id)) return new { ok = false, erro = "Informe um id para o cartão." };
      if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(texto))
        return new { ok = false, erro = "titulo e texto são obrigatórios." };

      return new { ok = true, mensagem = $"Cartão '{titulo}' exibido na tela." };
    }

    private static object ExibirTabela(
      [Description("Identificador curto e estável da tabela, ex.: 'sessoes'.")] string id,
      [Description("Título da tabela.")] string titulo,
      [Description("Nomes das colunas (máximo 10).")] string[] colunas,
      [Description("Linhas da tabela: cada linha é uma lista de células (texto) na mesma ordem e quantidade das colunas. Máximo 50 linhas.")] string[][] linhas)
    {
      if (string.IsNullOrWhiteSpace(id)) return new { ok = false, erro = "Informe um id para a tabela." };
      if (colunas is null || colunas.Length == 0 || colunas.Length > 10)
        return new { ok = false, erro = "Informe de 1 a 10 colunas." };
      if (linhas is null || linhas.Length == 0 || linhas.Length > 50)
        return new { ok = false, erro = "Informe de 1 a 50 linhas." };
      if (linhas.Any(l => l is null || l.Length != colunas.Length))
        return new { ok = false, erro = $"Cada linha deve ter exatamente {colunas.Length} célula(s), uma por coluna." };

      return new { ok = true, mensagem = $"Tabela '{titulo}' exibida na tela ({linhas.Length} linha(s))." };
    }

    private static object ExibirChecklist(
      [Description("Identificador curto e estável do checklist, ex.: 'preparacao'.")] string id,
      [Description("Título do checklist.")] string titulo,
      [Description("Textos dos itens (máximo 20).")] string[] itens)
    {
      if (string.IsNullOrWhiteSpace(id)) return new { ok = false, erro = "Informe um id para o checklist." };
      if (itens is null || itens.Length == 0 || itens.Length > 20 || itens.Any(string.IsNullOrWhiteSpace))
        return new { ok = false, erro = "Informe de 1 a 20 itens não vazios." };

      return new { ok = true, mensagem = $"Checklist '{titulo}' exibido na tela com {itens.Length} item(ns)." };
    }

    private static object ExibirOpcoes(
      [Description("Identificador curto e estável do conjunto de opções, ex.: 'nivel'.")] string id,
      [Description("A pergunta exibida acima dos botões.")] string pergunta,
      [Description("Textos dos botões (de 2 a 6).")] string[] opcoes)
    {
      if (string.IsNullOrWhiteSpace(id)) return new { ok = false, erro = "Informe um id para as opções." };
      if (string.IsNullOrWhiteSpace(pergunta)) return new { ok = false, erro = "A pergunta é obrigatória." };
      if (opcoes is null || opcoes.Length < 2 || opcoes.Length > 6 || opcoes.Any(string.IsNullOrWhiteSpace))
        return new { ok = false, erro = "Informe de 2 a 6 opções não vazias." };

      return new { ok = true, mensagem = "Opções exibidas. Aguarde o usuário clicar em uma delas." };
    }

    private static object ExibirLinhaDoTempo(
      [Description("Identificador curto e estável da linha do tempo, ex.: 'dia'.")] string id,
      [Description("Título da linha do tempo.")] string titulo,
      [Description("Título de cada etapa, em ordem (máximo 15).")] string[] titulos,
      [Description("Detalhe de cada etapa, mesma ordem e quantidade dos títulos (use texto curto).")] string[] detalhes,
      [Description("Horário/rótulo de cada etapa (ex.: '09:00'), mesma quantidade dos títulos. Opcional.")] string[]? horarios = null)
    {
      if (string.IsNullOrWhiteSpace(id)) return new { ok = false, erro = "Informe um id para a linha do tempo." };
      if (titulos is null || titulos.Length == 0 || titulos.Length > 15)
        return new { ok = false, erro = "Informe de 1 a 15 etapas." };
      if (detalhes is null || detalhes.Length != titulos.Length)
        return new { ok = false, erro = "detalhes deve ter o mesmo tamanho de titulos." };
      if (horarios is not null && horarios.Length != titulos.Length)
        return new { ok = false, erro = "horarios, se informado, deve ter o mesmo tamanho de titulos." };

      return new { ok = true, mensagem = $"Linha do tempo '{titulo}' exibida na tela com {titulos.Length} etapa(s)." };
    }

    private static object RemoverDaTela([Description("Id do item a remover.")] string id) =>
      new { ok = !string.IsNullOrWhiteSpace(id), mensagem = $"Pedido de remoção do item '{id}' enviado à tela." };

    private static object LimparTela() => new { ok = true, mensagem = "Tela limpa." };

    /// <summary>
    /// Human in the loop de verdade: esta chamada BLOQUEIA até a pessoa decidir no painel (ou 2 min).
    /// O Angular vê a chamada nos eventos TOOL_CALL_* (antes do resultado), mostra o cartão
    /// Aprovar/Reprovar e envia a decisão para POST /api/approvals/{toolCallId}.
    /// </summary>
    private static async Task<object> SolicitarAprovacao(
      [Description("Ação que será executada se for aprovada, em uma frase curta. Ex.: 'Enviar lembrete a ana@exemplo.com'.")] string acao,
      [Description("Detalhes que a pessoa precisa para decidir (o que será feito, para quem, conteúdo).")] string detalhes,
      [Description("Impacto/risco, opcional. Ex.: 'baixo', 'envia e-mail externo'.")] string? risco = null,
      CancellationToken cancellationToken = default)
    {
      if (string.IsNullOrWhiteSpace(acao) || string.IsNullOrWhiteSpace(detalhes))
        return new { ok = false, erro = "acao e detalhes são obrigatórios." };

      var callId = FunctionInvokingChatClient.CurrentContext?.CallContent.CallId;
      if (string.IsNullOrWhiteSpace(callId))
        return new { ok = false, erro = "Não foi possível identificar a chamada para aguardar a aprovação." };

      var d = await Approvals.ApprovalCoordinator.WaitAsync(callId, cancellationToken);
      var msg = d.Decisao switch
      {
        "aprovado" => "A pessoa APROVOU. Pode executar a ação.",
        "reprovado" => "A pessoa REPROVOU. NÃO execute a ação.",
        _ => "Ninguém respondeu a tempo. NÃO execute a ação."
      };
      return new { ok = true, decisao = d.Decisao, motivo = d.Motivo, mensagem = msg };
    }

    private static object EnviarLembrete(
      [Description("E-mail do participante.")] string email,
      [Description("Texto do lembrete.")] string mensagem)
    {
      if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || string.IsNullOrWhiteSpace(mensagem))
        return new { ok = false, erro = "Informe um e-mail válido e a mensagem." };
      return new { ok = true, mensagem = $"(simulado) Lembrete enviado para {email}." };
    }

    private static object ObterHoraAtual()
    {
      var tz = TimeZoneInfo.FindSystemTimeZoneById(OperatingSystem.IsWindows() ? "E. South America Standard Time" : "America/Sao_Paulo");
      var agora = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz);
      return new { dataHora = agora.ToString("dd/MM/yyyy HH:mm"), fuso = "Brasília" };
    }

    private static object BuscarPalestrante([Description("Nome (ou parte do nome) do palestrante.")] string nome)
    {
      var item = AgendaData.Itens.FirstOrDefault(i => i.Palestrante.Contains(nome, StringComparison.OrdinalIgnoreCase));
      return item is null
        ? new { encontrado = false, mensagem = $"Nenhum palestrante encontrado para '{nome}'." }
        : new { encontrado = true, palestrante = item.Palestrante, sessao = item.Titulo, horario = item.Horario };
    }
  }
}
