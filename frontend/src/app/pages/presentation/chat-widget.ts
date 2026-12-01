import { Component, ElementRef, effect, inject, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { ChatService } from '../../core/chat.service';
import { DashboardService } from '../../core/dashboard.service';
import { renderMarkdown } from '../../core/markdown';
import { ProviderStatus } from '../../core/models';

@Component({
  selector: 'app-chat-widget',
  imports: [FormsModule],
  template: `
    @if (chat.open()) {
      <section class="chat-panel" role="dialog" aria-label="Chat com o agente">
        <header class="chat-header">
          <div>
            <strong>Atlas</strong>
            <span class="muted">apresentador do workshop</span>
          </div>
          <div class="chat-actions">
            <button class="btn ghost small" (click)="newConversation()" [disabled]="chat.busy()"
                    title="Descarta o histórico e usa a configuração salva agora">Nova conversa</button>
            <button class="icon-btn" (click)="chat.open.set(false)" aria-label="Fechar chat">✕</button>
          </div>
        </header>

        @if (status() && !status()!.configured) {
          <div class="banner warn">{{ status()!.message }}</div>
        } @else if (status()?.message) {
          <div class="banner info">{{ status()!.message }}</div>
        }

        <div class="chat-messages" #scroller>
          @if (chat.items().length === 0) {
            <p class="muted center">Pergunte algo ou escolha uma sugestão:</p>
            @for (grupo of suggestions; track grupo.titulo) {
              <div class="suggestion-group">{{ grupo.titulo }}</div>
              <div class="suggestions">
                @for (s of grupo.itens; track s) {
                  <button class="chip" (click)="send(s)">{{ s }}</button>
                }
              </div>
            }
            <p class="muted center">Dica: selecione qualquer texto da página para perguntar sobre ele.</p>
          }

          @for (item of chat.items(); track item.id) {
            @switch (item.kind) {
              @case ('user') { <div class="bubble user">{{ item.text }}</div> }
              @case ('assistant') {
                <div class="bubble bot" [class.streaming]="item.streaming" [innerHTML]="render(item.text)"></div>
              }
              @case ('tool') {
                <div class="tool-chip" [class.done]="item.done">
                  <span class="tool-dot"></span>{{ item.label }}
                </div>
              }
              @case ('error') { <div class="bubble error">⚠ {{ item.text }}</div> }
            }
          }
          @if (chat.busy() && !hasLiveOutput()) {
            <div class="typing"><span></span><span></span><span></span></div>
          }
        </div>

        @if (dash.selection(); as sel) {
          <div class="context-chip" title="Este item da tela será enviado ao agente junto com a próxima mensagem">
            <span>📍 Selecionado na tela: <strong>{{ sel.rotulo }}</strong>{{ sel.valor !== undefined ? ' (' + sel.valor + ')' : '' }} — {{ sel.titulo }}</span>
            <button class="icon-btn" (click)="dash.select(null)" aria-label="Limpar seleção">✕</button>
          </div>
        }

        <form class="chat-input" (ngSubmit)="send(draft())">
          <input name="msg" autocomplete="off" placeholder="Digite sua mensagem…"
                 [ngModel]="draft()" (ngModelChange)="draft.set($event)" [disabled]="chat.busy()" />
          <button class="btn primary" type="submit" [disabled]="chat.busy() || !draft().trim()">Enviar</button>
        </form>
      </section>
    }

    <button class="fab" (click)="toggle()" [attr.aria-label]="chat.open() ? 'Fechar chat' : 'Abrir chat'">
      {{ chat.open() ? '✕' : '💬' }}
    </button>
  `,
})
export class ChatWidget {
  protected readonly chat = inject(ChatService);
  protected readonly dash = inject(DashboardService);
  private readonly api = inject(ApiService);

  protected readonly draft = signal('');
  protected readonly status = signal<ProviderStatus | null>(null);
  private readonly scroller = viewChild<ElementRef<HTMLElement>>('scroller');

  protected readonly suggestions: { titulo: string; itens: string[] }[] = [
    {
      titulo: 'Conversa e ferramentas',
      itens: [
        'O que é um agente conversacional?',
        'Qual é a programação do workshop?',
        'Resuma os tópicos da apresentação.',
      ],
    },
    {
      titulo: 'O agente desenha na tela',
      itens: [
        'Mostre um gráfico com os inscritos por sessão.',
        'Compare a satisfação das sessões em um gráfico de linha.',
        'Monte uma tabela com as sessões, inscritos e nota.',
        'Faça um checklist de preparação para o workshop.',
        'Pergunte meu nível com agentes usando opções.',
        'Mostre a programação em linha do tempo.',
        'Destaque em um cartão os 3 principais pontos do workshop.',
      ],
    },
    {
      titulo: 'Humano no controle (aprovação)',
      itens: [
        'Envie um lembrete para a Ana sobre o início do workshop.',
      ],
    },
    {
      titulo: 'Interagindo com a tela',
      itens: [
        'Troque o gráfico por uma pizza.',
        'Qual item da tela eu selecionei?',
        'Remova tudo da tela.',
      ],
    },
  ];

  constructor() {
    // Rola para o fim sempre que chegam novos itens/trechos.
    effect(() => {
      this.chat.items();
      const el = this.scroller()?.nativeElement;
      if (el) queueMicrotask(() => (el.scrollTop = el.scrollHeight));
    });

    // Sempre que o chat abre (pelo botão ou por um item do painel) atualiza o status do provedor.
    effect(() => {
      if (this.chat.open()) this.api.getStatus().then(s => this.status.set(s)).catch(() => this.status.set(null));
    });
  }

  protected async toggle() {
    this.chat.open.update(v => !v);
    // Primeira abertura: a conversa começa com a configuração salva neste momento.
    if (this.chat.open() && this.chat.items().length === 0) await this.chat.newConversation();
  }

  protected async newConversation() {
    await this.chat.newConversation();
  }

  protected async send(text: string) {
    this.draft.set('');
    await this.chat.send(text);
  }

  protected render = renderMarkdown;

  /** Já há resposta em andamento (texto ou ferramenta) — então esconde os pontinhos de "digitando". */
  protected hasLiveOutput(): boolean {
    const l = this.chat.items();
    const last = l[l.length - 1];
    return !!last && (last.kind === 'tool' || (last.kind === 'assistant' && last.streaming));
  }
}
