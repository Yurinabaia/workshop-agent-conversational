import { Injectable, signal } from '@angular/core';

export type ChartType = 'barras' | 'linha' | 'pizza' | 'rosca';

export interface ChartWidget {
  kind: 'grafico';
  id: string;
  titulo: string;
  tipo: ChartType;
  rotulos: string[];
  valores: number[];
  unidade?: string;
}

export interface InfoWidget {
  kind: 'informacao';
  id: string;
  titulo: string;
  texto: string;
  topicos: string[];
}

export interface TableWidget {
  kind: 'tabela';
  id: string;
  titulo: string;
  colunas: string[];
  linhas: string[][];
  /** Estado de interface: coluna usada na ordenação (índice) e direção. */
  sortCol: number | null;
  sortDir: 'asc' | 'desc';
}

export interface ChecklistWidget {
  kind: 'checklist';
  id: string;
  titulo: string;
  itens: { texto: string; feito: boolean }[];
}

export interface OptionsWidget {
  kind: 'opcoes';
  id: string;
  /** A pergunta é também o título do cartão. */
  titulo: string;
  opcoes: string[];
  escolhida: string | null;
}

export interface TimelineWidget {
  kind: 'linhaDoTempo';
  id: string;
  titulo: string;
  etapas: { horario?: string; titulo: string; detalhe: string }[];
}

/** Human in the loop: pedido de aprovação do agente, que aguarda Aprovar/Reprovar da pessoa. */
export interface ApprovalWidget {
  kind: 'aprovacao';
  /** É o toolCallId da chamada "solicitarAprovacao": a chave que o backend usa para destravar a ferramenta. */
  id: string;
  /** A ação pedida é também o título do cartão. */
  titulo: string;
  detalhes: string;
  risco?: string;
  status: 'pendente' | 'aprovado' | 'reprovado' | 'expirado';
  motivo?: string;
}

export type Widget =
  ChartWidget | InfoWidget | TableWidget | ChecklistWidget | OptionsWidget | TimelineWidget | ApprovalWidget;

/** Ponto, linha ou etapa que o usuário clicou na tela. */
export interface Selection {
  itemId: string;
  titulo: string;
  rotulo: string;
  valor?: number;
  detalhe?: string;
}

const CHART_TYPES: ChartType[] = ['barras', 'linha', 'pizza', 'rosca'];
const strings = (v: unknown): string[] => (Array.isArray(v) ? v.map(x => String(x ?? '')) : []);

/**
 * Painel da página de apresentação: é o ESTADO COMPARTILHADO entre o chat e a tela.
 *  - agente → tela: as ferramentas de painel (exibirGrafico, exibirTabela, removerDaTela etc., observadas
 *    nos eventos TOOL_CALL_ do AG-UI) chamam apply();
 *  - tela → agente: snapshot() vai no campo "state" do AG-UI a cada mensagem.
 */
@Injectable({ providedIn: 'root' })
export class DashboardService {
  readonly widgets = signal<Widget[]>([]);
  readonly selection = signal<Selection | null>(null);
  /** Id do último item alterado pelo agente (para destacar na tela). */
  readonly highlight = signal<string | null>(null);
  private highlightTimer?: ReturnType<typeof setTimeout>;

  /** Estado enviado ao agente. Nomes em português porque o modelo lê este JSON. */
  snapshot(): Record<string, unknown> {
    const itensNaTela = this.widgets().map(w => {
      switch (w.kind) {
        case 'grafico':
          return { id: w.id, tipo: 'grafico', tipoGrafico: w.tipo, titulo: w.titulo, unidade: w.unidade ?? null, rotulos: w.rotulos, valores: w.valores };
        case 'informacao':
          return { id: w.id, tipo: 'informacao', titulo: w.titulo, texto: w.texto, topicos: w.topicos };
        case 'tabela':
          return {
            id: w.id, tipo: 'tabela', titulo: w.titulo, colunas: w.colunas, linhas: w.linhas.slice(0, 50),
            ordenadoPor: w.sortCol === null ? null : { coluna: w.colunas[w.sortCol], direcao: w.sortDir },
          };
        case 'checklist':
          return {
            id: w.id, tipo: 'checklist', titulo: w.titulo,
            itens: w.itens.map(i => ({ texto: i.texto, marcado: i.feito })),
            progresso: `${w.itens.filter(i => i.feito).length}/${w.itens.length}`,
          };
        case 'opcoes':
          return { id: w.id, tipo: 'opcoes', pergunta: w.titulo, opcoes: w.opcoes, escolhida: w.escolhida };
        case 'linhaDoTempo':
          return { id: w.id, tipo: 'linhaDoTempo', titulo: w.titulo, etapas: w.etapas };
        case 'aprovacao':
          return { id: w.id, tipo: 'aprovacao', acao: w.titulo, detalhes: w.detalhes, status: w.status, motivo: w.motivo ?? null };
      }
    });
    return { itensNaTela, selecao: this.selection() };
  }

  /** Aplica na tela uma ferramenta de painel chamada pelo agente. Retorna true se era uma delas. */
  apply(toolName: string, args: Record<string, any>): boolean {
    const id = String(args['id'] ?? '');
    switch (toolName) {
      case 'exibirGrafico': {
        const tipo = String(args['tipo'] ?? '').trim().toLowerCase() as ChartType;
        const rotulos = strings(args['rotulos']);
        const valores = Array.isArray(args['valores']) ? args['valores'].map(Number) : [];
        if (!CHART_TYPES.includes(tipo) || rotulos.length === 0 || rotulos.length !== valores.length) return true;
        this.upsert({
          kind: 'grafico', id, titulo: String(args['titulo'] ?? ''), tipo, rotulos, valores,
          unidade: args['unidade'] ? String(args['unidade']) : undefined,
        });
        return true;
      }
      case 'exibirInformacao':
        this.upsert({
          kind: 'informacao', id, titulo: String(args['titulo'] ?? ''),
          texto: String(args['texto'] ?? ''), topicos: strings(args['topicos']),
        });
        return true;
      case 'exibirTabela': {
        const colunas = strings(args['colunas']);
        const linhas = Array.isArray(args['linhas']) ? args['linhas'].map(strings) : [];
        if (colunas.length === 0 || linhas.length === 0 || linhas.some(l => l.length !== colunas.length)) return true;
        this.upsert({ kind: 'tabela', id, titulo: String(args['titulo'] ?? ''), colunas, linhas, sortCol: null, sortDir: 'asc' });
        return true;
      }
      case 'exibirChecklist': {
        const textos = strings(args['itens']);
        if (textos.length === 0) return true;
        // Ao substituir um checklist, itens com o mesmo texto mantêm a marcação.
        const anterior = this.widgets().find(w => w.id === id && w.kind === 'checklist') as ChecklistWidget | undefined;
        const marcados = new Set(anterior?.itens.filter(i => i.feito).map(i => i.texto));
        this.upsert({ kind: 'checklist', id, titulo: String(args['titulo'] ?? ''), itens: textos.map(t => ({ texto: t, feito: marcados.has(t) })) });
        return true;
      }
      case 'exibirOpcoes': {
        const opcoes = strings(args['opcoes']);
        if (opcoes.length < 2) return true;
        this.upsert({ kind: 'opcoes', id, titulo: String(args['pergunta'] ?? ''), opcoes, escolhida: null });
        return true;
      }
      case 'exibirLinhaDoTempo': {
        const titulos = strings(args['titulos']);
        const detalhes = strings(args['detalhes']);
        const horarios = strings(args['horarios']);
        if (titulos.length === 0 || detalhes.length !== titulos.length) return true;
        this.upsert({
          kind: 'linhaDoTempo', id, titulo: String(args['titulo'] ?? ''),
          etapas: titulos.map((t, i) => ({ titulo: t, detalhe: detalhes[i], horario: horarios[i] || undefined })),
        });
        return true;
      }
      case 'removerDaTela':
        this.remove(id);
        return true;
      case 'limparTela':
        this.clear();
        return true;
      default:
        return false;
    }
  }

  // ---- Human in the loop (aprovação) ----

  /** O agente pediu aprovação: mostra o cartão e fica aguardando a pessoa (a ferramenta está pausada no backend). */
  requestApproval(toolCallId: string, args: Record<string, any>) {
    const acao = String(args['acao'] ?? '').trim();
    if (!toolCallId || !acao) return;
    this.upsert({
      kind: 'aprovacao', id: toolCallId, titulo: acao, detalhes: String(args['detalhes'] ?? ''),
      risco: args['risco'] ? String(args['risco']) : undefined, status: 'pendente',
    });
  }

  /** Registra a decisão (da pessoa ou o resultado devolvido pelo backend, inclusive "expirado"). */
  setApprovalStatus(id: string, status: ApprovalWidget['status'], motivo?: string) {
    this.mutate<ApprovalWidget>(id, 'aprovacao', a => ({ ...a, status, motivo: motivo || undefined }));
  }

  // ---- Interações do usuário na tela (alteram o estado que o agente verá) ----

  remove(id: string) {
    this.widgets.update(l => l.filter(w => w.id !== id));
    if (this.selection()?.itemId === id) this.selection.set(null);
  }

  clear() {
    this.widgets.set([]);
    this.selection.set(null);
  }

  select(sel: Selection | null) { this.selection.set(sel); }

  /** Clique no cabeçalho: alterna asc → desc → sem ordenação. */
  sortTable(id: string, col: number) {
    this.mutate<TableWidget>(id, 'tabela', t => {
      if (t.sortCol !== col) return { ...t, sortCol: col, sortDir: 'asc' };
      return t.sortDir === 'asc' ? { ...t, sortDir: 'desc' } : { ...t, sortCol: null, sortDir: 'asc' };
    });
  }

  toggleChecklistItem(id: string, index: number) {
    this.mutate<ChecklistWidget>(id, 'checklist', c => ({
      ...c, itens: c.itens.map((it, i) => (i === index ? { ...it, feito: !it.feito } : it)),
    }));
  }

  chooseOption(id: string, opcao: string) {
    this.mutate<OptionsWidget>(id, 'opcoes', o => ({ ...o, escolhida: opcao }));
  }

  private mutate<T extends Widget>(id: string, kind: T['kind'], fn: (w: T) => T) {
    this.widgets.update(l => l.map(w => (w.id === id && w.kind === kind ? fn(w as T) : w)));
  }

  private upsert(widget: Widget) {
    this.widgets.update(l => (l.some(w => w.id === widget.id)
      ? l.map(w => (w.id === widget.id ? widget : w))
      : [...l, widget]));
    // Se o item foi substituído, a seleção antiga pode não existir mais.
    const sel = this.selection();
    if (sel?.itemId === widget.id) {
      const stillThere =
        (widget.kind === 'grafico' && widget.rotulos.includes(sel.rotulo)) ||
        (widget.kind === 'tabela' && widget.linhas.some(r => r[0] === sel.rotulo)) ||
        (widget.kind === 'linhaDoTempo' && widget.etapas.some(e => e.titulo === sel.rotulo));
      if (!stillThere) this.selection.set(null);
    }

    this.highlight.set(widget.id);
    clearTimeout(this.highlightTimer);
    this.highlightTimer = setTimeout(() => this.highlight.set(null), 2000);
  }
}
