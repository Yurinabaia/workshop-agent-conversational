import { Component, HostListener, inject, signal } from '@angular/core';
import { ChatService } from '../../core/chat.service';

/**
 * Tela → chat: ao selecionar um trecho de texto em QUALQUER lugar da página (menos no próprio chat),
 * aparece um botão "Perguntar ao Atlas". O clique abre o chat e envia o trecho como pergunta.
 */
@Component({
  selector: 'app-selection-ask',
  template: `
    @if (pos(); as p) {
      <button class="sel-ask" [style.left.px]="p.x" [style.top.px]="p.y"
              (mousedown)="$event.preventDefault()" (click)="ask()">💬 Perguntar ao Atlas</button>
    }
  `,
})
export class SelectionAsk {
  private readonly chat = inject(ChatService);
  protected readonly pos = signal<{ x: number; y: number } | null>(null);
  private text = '';

  @HostListener('document:mouseup')
  @HostListener('document:keyup')
  protected onSelectionMaybeChanged() {
    // Espera o navegador consolidar a seleção.
    setTimeout(() => this.update());
  }

  @HostListener('document:scroll')
  protected hide() { this.pos.set(null); }

  private update() {
    const sel = window.getSelection();
    const text = sel?.toString().trim() ?? '';
    if (!sel || sel.rangeCount === 0 || text.length < 4 || text.length > 600) { this.pos.set(null); return; }

    const range = sel.getRangeAt(0);
    const node = range.commonAncestorContainer;
    const el = node instanceof Element ? node : node.parentElement;
    // Só dentro do conteúdo da página; nunca no chat nem em campos de digitação.
    if (!el || !el.closest('main.container') || el.closest('.chat-panel, input, textarea, button')) {
      this.pos.set(null);
      return;
    }

    const rect = range.getBoundingClientRect();
    const x = Math.min(Math.max(rect.left + rect.width / 2 - 80, 8), window.innerWidth - 180);
    const y = rect.top > 56 ? rect.top - 44 : rect.bottom + 8;
    this.text = text;
    this.pos.set({ x, y });
  }

  protected ask() {
    const text = this.text;
    this.pos.set(null);
    window.getSelection()?.removeAllRanges();
    void this.chat.ask(`Sobre este trecho que selecionei na tela: "${text}" — pode explicar melhor?`);
  }
}
