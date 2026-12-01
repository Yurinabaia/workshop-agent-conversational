import { Component, inject, signal } from '@angular/core';
import { ApiService, errorMessage } from '../../core/api.service';
import { ChatService } from '../../core/chat.service';
import { ToastService } from '../../core/toast.service';
import {
  ApprovalWidget, ChecklistWidget, DashboardService, OptionsWidget, Selection, TableWidget, TimelineWidget, Widget,
} from '../../core/dashboard.service';
import { ChartPointClick, ChartWidgetComponent } from './chart-widget';

/** Painel na página: onde o agente "desenha" widgets, e onde o usuário interage e volta a falar com o agente. */
@Component({
  selector: 'app-dashboard',
  imports: [ChartWidgetComponent],
  template: `
    <section class="dash">
      <header class="dash-head">
        <h2>Painel</h2>
        @if (dash.widgets().length > 0) {
          <button class="btn small ghost" (click)="dash.clear()">Limpar tudo</button>
        }
      </header>

      @if (dash.widgets().length === 0) {
        <div class="dash-empty">
          <strong>A tela está vazia.</strong>
          <span class="muted">
            Peça no chat, por exemplo: <em>“Mostre um gráfico com os inscritos por sessão”</em>,
            <em>“Monte uma tabela das sessões”</em>, <em>“Faça um checklist de preparação”</em> ou
            <em>“Mostre a programação em linha do tempo”</em>. Você também pode selecionar qualquer texto da página e perguntar ao Atlas.
          </span>
        </div>
      }

      <div class="dash-grid">
        @for (w of dash.widgets(); track w.id) {
          <article class="widget" [class.flash]="dash.highlight() === w.id">
            <header class="widget-head">
              <h3>{{ w.titulo }}</h3>
              <button class="icon-btn" (click)="dash.remove(w.id)" [attr.aria-label]="'Remover ' + w.titulo" title="Remover da tela">✕</button>
            </header>

            @switch (w.kind) {
              @case ('grafico') {
                <app-chart-widget [widget]="w" [selectedLabel]="selectedLabel(w)" (pointClick)="onChartPoint(w, $event)" />
                @if (w.unidade) { <div class="muted widget-foot">Unidade: {{ w.unidade }}</div> }
              }

              @case ('informacao') {
                <p class="info-text">{{ w.texto }}</p>
                @if (w.topicos.length > 0) {
                  <ul class="info-list">
                    @for (t of w.topicos; track $index) { <li>{{ t }}</li> }
                  </ul>
                }
              }

              @case ('tabela') {
                <div class="table-wrap">
                  <table class="data-table">
                    <thead>
                      <tr>
                        @for (c of w.colunas; track $index) {
                          <th (click)="dash.sortTable(w.id, $index)" [attr.aria-sort]="ariaSort(w, $index)" title="Clique para ordenar">
                            {{ c }}<span class="sort-ind">{{ sortIndicator(w, $index) }}</span>
                          </th>
                        }
                      </tr>
                    </thead>
                    <tbody>
                      @for (row of sortedRows(w); track $index) {
                        <tr [class.selected]="selectedLabel(w) === row[0]" (click)="onRow(w, row)">
                          @for (cell of row; track $index) { <td>{{ cell }}</td> }
                        </tr>
                      }
                    </tbody>
                  </table>
                </div>
                <div class="muted widget-foot">Clique no cabeçalho para ordenar e em uma linha para selecioná-la.</div>
              }

              @case ('checklist') {
                <div class="progress" role="progressbar" [attr.aria-valuenow]="done(w)" [attr.aria-valuemax]="w.itens.length">
                  <div class="progress-bar" [style.width.%]="(done(w) / w.itens.length) * 100"></div>
                </div>
                <div class="muted widget-foot">{{ done(w) }} de {{ w.itens.length }} concluído(s)</div>
                @for (it of w.itens; track $index) {
                  <label class="check todo" [class.done]="it.feito">
                    <input type="checkbox" [checked]="it.feito" (change)="dash.toggleChecklistItem(w.id, $index)" />
                    <span>{{ it.texto }}</span>
                  </label>
                }
              }

              @case ('opcoes') {
                <div class="options">
                  @for (o of w.opcoes; track $index) {
                    <button class="btn" [class.primary]="w.escolhida === o"
                            [disabled]="w.escolhida !== null || chat.busy()" (click)="choose(w, o)">{{ o }}</button>
                  }
                </div>
                @if (w.escolhida) { <div class="muted widget-foot">Você escolheu: {{ w.escolhida }}</div> }
              }

              @case ('aprovacao') {
                <div class="approval" [class.aprovado]="w.status === 'aprovado'"
                     [class.reprovado]="w.status === 'reprovado' || w.status === 'expirado'">
                  <p class="info-text">{{ w.detalhes }}</p>
                  @if (w.risco) { <div class="muted widget-foot">Impacto: {{ w.risco }}</div> }
                  @if (w.status === 'pendente') {
                    <div class="approval-status">⏸ O agente está pausado aguardando você.</div>
                    <input class="approval-reason" placeholder="Motivo (opcional)" maxlength="200"
                           [value]="reason()" (input)="reason.set($any($event.target).value)" />
                    <div class="options">
                      <button class="btn primary" (click)="decide(w, true)">✔ Aprovar</button>
                      <button class="btn danger" (click)="decide(w, false)">✖ Reprovar</button>
                    </div>
                  } @else {
                    <div class="approval-status">
                      {{ w.status === 'aprovado' ? '✔ Aprovado' : w.status === 'reprovado' ? '✖ Reprovado' : '⌛ Expirado' }}
                      @if (w.motivo) { — {{ w.motivo }} }
                    </div>
                  }
                </div>
              }

              @case ('linhaDoTempo') {
                <ol class="timeline">
                  @for (e of w.etapas; track $index) {
                    <li [class.active]="selectedLabel(w) === e.titulo" (click)="onStep(w, e)">
                      <span class="tl-dot"></span>
                      <div class="tl-body">
                        <div class="tl-title">
                          @if (e.horario) { <span class="tag">{{ e.horario }}</span> }
                          <strong>{{ e.titulo }}</strong>
                        </div>
                        @if (selectedLabel(w) === e.titulo) { <p class="tl-detail">{{ e.detalhe }}</p> }
                      </div>
                    </li>
                  }
                </ol>
                <div class="muted widget-foot">Clique em uma etapa para ver o detalhe.</div>
              }
            }

            @if (w.kind !== 'opcoes' && w.kind !== 'aprovacao') {
              <footer class="widget-actions">
                <button class="btn small" (click)="askAbout(w)" [disabled]="chat.busy()">
                  💬 {{ selectedLabel(w) !== null ? 'Perguntar sobre o item selecionado' : 'Perguntar sobre isto' }}
                </button>
              </footer>
            }
          </article>
        }
      </div>
    </section>
  `,
})
export class Dashboard {
  protected readonly dash = inject(DashboardService);
  protected readonly chat = inject(ChatService);
  private readonly api = inject(ApiService);
  private readonly toast = inject(ToastService);
  protected readonly reason = signal('');

  // ---- Seleção (tela → agente via "state") ----

  protected selectedLabel(w: Widget): string | null {
    const s = this.dash.selection();
    return s?.itemId === w.id ? s.rotulo : null;
  }

  /** Clicar seleciona; clicar de novo no mesmo item desmarca. */
  private toggleSelect(w: Widget, rotulo: string, extra: Partial<Selection> = {}) {
    if (this.selectedLabel(w) === rotulo) { this.dash.select(null); return; }
    this.dash.select({ itemId: w.id, titulo: w.titulo, rotulo, ...extra });
  }

  protected onChartPoint(w: Widget, p: ChartPointClick) { this.toggleSelect(w, p.rotulo, { valor: p.valor }); }

  protected onRow(w: TableWidget, row: string[]) {
    this.toggleSelect(w, row[0], { detalhe: w.colunas.map((c, i) => `${c}: ${row[i]}`).join('; ') });
  }

  protected onStep(w: TimelineWidget, e: TimelineWidget['etapas'][number]) {
    this.toggleSelect(w, e.titulo, { detalhe: [e.horario, e.detalhe].filter(Boolean).join(' — ') });
  }

  // ---- Tabela ----

  protected sortedRows(t: TableWidget): string[][] {
    if (t.sortCol === null) return t.linhas;
    const c = t.sortCol;
    const dir = t.sortDir === 'asc' ? 1 : -1;
    return [...t.linhas].sort((a, b) => {
      const na = parseFloat(a[c].replace(',', '.')), nb = parseFloat(b[c].replace(',', '.'));
      const both = !Number.isNaN(na) && !Number.isNaN(nb);
      return dir * (both ? na - nb : a[c].localeCompare(b[c], 'pt-BR', { numeric: true }));
    });
  }

  protected sortIndicator(t: TableWidget, col: number): string {
    return t.sortCol === col ? (t.sortDir === 'asc' ? ' ▲' : ' ▼') : '';
  }

  protected ariaSort(t: TableWidget, col: number): string {
    return t.sortCol === col ? (t.sortDir === 'asc' ? 'ascending' : 'descending') : 'none';
  }

  // ---- Checklist e opções ----

  protected done(w: ChecklistWidget): number { return w.itens.filter(i => i.feito).length; }

  /** Tela → chat: o clique no botão vira uma mensagem do usuário. */
  protected choose(w: OptionsWidget, opcao: string) {
    this.dash.chooseOption(w.id, opcao);
    void this.chat.ask(`Escolhi: "${opcao}" (resposta à pergunta "${w.titulo}").`);
  }

  // ---- Human in the loop ----

  /** Envia a decisão ao backend, que destrava a ferramenta pausada; o agente então continua a resposta. */
  protected async decide(w: ApprovalWidget, aprovado: boolean) {
    const motivo = this.reason().trim() || undefined;
    try {
      await this.api.decideApproval(w.id, aprovado, motivo);
      this.dash.setApprovalStatus(w.id, aprovado ? 'aprovado' : 'reprovado', motivo);
      this.reason.set('');
    } catch (err) {
      this.toast.error(errorMessage(err));
    }
  }

  // ---- Perguntar sobre o item ----

  /** Abre o chat e já pergunta ao agente sobre o item (ou sobre o ponto/linha/etapa selecionado). */
  protected askAbout(w: Widget) {
    const sel = this.dash.selection();
    let text: string;
    if (sel?.itemId === w.id) {
      text = w.kind === 'grafico'
        ? `Explique o ponto "${sel.rotulo}" (valor ${sel.valor}) do gráfico "${w.titulo}".`
        : `Fale sobre o item selecionado "${sel.rotulo}"${sel.detalhe ? ` (${sel.detalhe})` : ''} em "${w.titulo}".`;
    } else if (w.kind === 'checklist') {
      text = `Como estou indo no checklist "${w.titulo}"? Qual é o próximo passo?`;
    } else {
      text = `Comente "${w.titulo}" que está na tela.`;
    }
    void this.chat.ask(text);
  }
}
