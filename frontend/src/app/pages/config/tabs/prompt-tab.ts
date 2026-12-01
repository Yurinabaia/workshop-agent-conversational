import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, errorMessage } from '../../../core/api.service';
import { AgentSettings } from '../../../core/models';
import { ToastService } from '../../../core/toast.service';

@Component({
  selector: 'app-prompt-tab',
  imports: [FormsModule, DatePipe],
  template: `
    <div class="panel">
      <div class="panel-head">
        <div>
          <h2>Instruções do agente (system prompt)</h2>
          <p class="muted">
            Define persona, tom, regras e limites. É aplicado quando uma <strong>nova conversa</strong> começa.
          </p>
        </div>
      </div>

      <label class="field">
        <span>Nome do agente</span>
        <input [ngModel]="name()" (ngModelChange)="name.set($event)" maxlength="100" />
      </label>

      <label class="field">
        <span>System prompt</span>
        <textarea class="mono tall" [ngModel]="prompt()" (ngModelChange)="prompt.set($event)" rows="18"></textarea>
      </label>

      <div class="actions">
        <button class="btn primary" (click)="save()" [disabled]="saving() || !dirty()">
          {{ saving() ? 'Salvando…' : 'Salvar' }}
        </button>
        <button class="btn" (click)="restore()" [disabled]="saving()">Restaurar prompt padrão</button>
        @if (dirty()) { <span class="muted">Alterações não salvas</span> }
        @else if (saved()) {
          <span class="muted">Salvo em {{ saved()!.updatedAt | date: 'dd/MM/yyyy HH:mm:ss' }}. Inicie uma nova conversa no chat para ver o efeito.</span>
        }
      </div>
    </div>
  `,
})
export class PromptTab {
  private readonly api = inject(ApiService);
  private readonly toast = inject(ToastService);

  protected readonly name = signal('');
  protected readonly prompt = signal('');
  protected readonly saved = signal<AgentSettings | null>(null);
  protected readonly saving = signal(false);
  protected readonly dirty = computed(() =>
    !!this.saved() && (this.name() !== this.saved()!.name || this.prompt() !== this.saved()!.systemPrompt));

  constructor() { this.load(); }

  private apply(a: AgentSettings) {
    this.saved.set(a);
    this.name.set(a.name);
    this.prompt.set(a.systemPrompt);
  }

  private async load() {
    try { this.apply(await this.api.getAgent()); } catch (e) { this.toast.error(errorMessage(e)); }
  }

  protected async save() {
    this.saving.set(true);
    try {
      this.apply(await this.api.saveAgent({ name: this.name(), systemPrompt: this.prompt() }));
      this.toast.ok('System prompt salvo.');
    } catch (e) { this.toast.error(errorMessage(e)); }
    finally { this.saving.set(false); }
  }

  protected async restore() {
    this.saving.set(true);
    try {
      this.apply(await this.api.resetPrompt());
      this.toast.ok('Prompt padrão restaurado.');
    } catch (e) { this.toast.error(errorMessage(e)); }
    finally { this.saving.set(false); }
  }
}
