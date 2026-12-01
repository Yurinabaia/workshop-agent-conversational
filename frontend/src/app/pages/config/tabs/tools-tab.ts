import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, errorMessage } from '../../../core/api.service';
import { Catalog, Tool } from '../../../core/models';
import { ToastService } from '../../../core/toast.service';

@Component({
  selector: 'app-tools-tab',
  imports: [FormsModule],
  template: `
    <div class="panel">
      <div class="panel-head">
        <div>
          <h2>Ferramentas (function calling)</h2>
          <p class="muted">
            Funções implementadas no backend. Aqui você escolhe quais o agente enxerga e
            <strong>como elas são descritas</strong> — o modelo decide quando chamar pela descrição.
          </p>
        </div>
        <button class="btn primary" (click)="startNew()" [disabled]="available().length === 0">+ Nova ferramenta</button>
      </div>

      <div class="table">
        @for (t of tools(); track t.id) {
          <div class="row">
            <label class="switch" [title]="t.active ? 'Habilitada' : 'Desabilitada'">
              <input type="checkbox" [checked]="t.active" (change)="toggle(t)" />
              <span></span>
            </label>
            <div class="grow">
              <strong class="mono">{{ t.functionKey }}</strong>
              <div class="muted clamp">{{ t.description }}</div>
            </div>
            <span class="tag">{{ t.statusText }}</span>
            <button class="btn small" (click)="edit(t)">Editar</button>
            <button class="btn small danger" (click)="remove(t)">Excluir</button>
          </div>
        } @empty {
          <p class="muted">Nenhuma ferramenta cadastrada.</p>
        }
      </div>

      @if (draft(); as d) {
        <div class="editor">
          <h3>{{ d.id ? 'Editar ferramenta' : 'Nova ferramenta' }}</h3>

          <label class="field">
            <span>Função do backend</span>
            <select [ngModel]="d.functionKey" (ngModelChange)="pickFunction($event)" [disabled]="!!d.id">
              @for (f of functionOptions(); track f.key) {
                <option [value]="f.key">{{ f.key }}</option>
              }
            </select>
          </label>

          <label class="field">
            <span>Descrição enviada ao agente</span>
            <textarea rows="4" [ngModel]="d.description" (ngModelChange)="patch({ description: $event })"></textarea>
          </label>

          <label class="field">
            <span>Texto exibido no chat durante a execução</span>
            <input [ngModel]="d.statusText" (ngModelChange)="patch({ statusText: $event })" />
          </label>

          <label class="check">
            <input type="checkbox" [ngModel]="d.active" (ngModelChange)="patch({ active: $event })" />
            Habilitada para o agente
          </label>

          <div class="actions">
            <button class="btn primary" (click)="save()">Salvar</button>
            <button class="btn" (click)="restoreDefaults()">Descrição padrão</button>
            <button class="btn ghost" (click)="draft.set(null)">Cancelar</button>
          </div>
        </div>
      }
    </div>
  `,
})
export class ToolsTab {
  private readonly api = inject(ApiService);
  private readonly toast = inject(ToastService);

  protected readonly tools = signal<Tool[]>([]);
  protected readonly catalog = signal<Catalog | null>(null);
  protected readonly draft = signal<Tool | null>(null);

  /** Funções do catálogo ainda não cadastradas. */
  protected readonly available = computed(() => {
    const used = new Set(this.tools().map(t => t.functionKey));
    return (this.catalog()?.functions ?? []).filter(f => !used.has(f.key));
  });
  protected readonly functionOptions = computed(() => {
    const d = this.draft();
    if (!d) return [];
    return d.id ? (this.catalog()?.functions ?? []).filter(f => f.key === d.functionKey) : this.available();
  });

  constructor() { this.load(); }

  private async load() {
    try {
      const [tools, catalog] = await Promise.all([this.api.getTools(), this.api.getCatalog()]);
      this.tools.set(tools);
      this.catalog.set(catalog);
    } catch (e) { this.toast.error(errorMessage(e)); }
  }

  protected startNew() {
    const f = this.available()[0];
    if (!f) return;
    this.draft.set({ id: 0, functionKey: f.key, description: f.defaultDescription, statusText: f.defaultStatusText, active: true });
  }

  protected edit(t: Tool) { this.draft.set({ ...t }); }

  protected patch(p: Partial<Tool>) { this.draft.update(d => (d ? { ...d, ...p } : d)); }

  protected pickFunction(key: string) {
    const f = this.catalog()?.functions.find(x => x.key === key);
    if (f) this.patch({ functionKey: key, description: f.defaultDescription, statusText: f.defaultStatusText });
  }

  protected restoreDefaults() {
    const d = this.draft();
    const f = this.catalog()?.functions.find(x => x.key === d?.functionKey);
    if (f) this.patch({ description: f.defaultDescription, statusText: f.defaultStatusText });
  }

  protected async save() {
    const d = this.draft();
    if (!d) return;
    try {
      if (d.id) await this.api.updateTool(d);
      else await this.api.createTool(d);
      this.draft.set(null);
      this.tools.set(await this.api.getTools());
      this.toast.ok('Ferramenta salva.');
    } catch (e) { this.toast.error(errorMessage(e)); }
  }

  protected async toggle(t: Tool) {
    try {
      await this.api.updateTool({ ...t, active: !t.active });
      this.tools.set(await this.api.getTools());
    } catch (e) { this.toast.error(errorMessage(e)); this.tools.set(await this.api.getTools()); }
  }

  protected async remove(t: Tool) {
    try {
      await this.api.deleteTool(t.id);
      this.tools.set(await this.api.getTools());
      this.toast.ok('Ferramenta excluída.');
    } catch (e) { this.toast.error(errorMessage(e)); }
  }
}
