import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, errorMessage } from '../../../core/api.service';
import { McpServer, McpTestResult } from '../../../core/models';
import { ToastService } from '../../../core/toast.service';

@Component({
  selector: 'app-mcp-tab',
  imports: [FormsModule],
  template: `
    <div class="panel">
      <div class="panel-head">
        <div>
          <h2>Servidores MCP</h2>
          <p class="muted">
            Cadastre um servidor MCP (HTTP), teste a conexão e escolha quais ferramentas o agente poderá usar.
            <strong>Opcional:</strong> a demonstração principal funciona sem nenhum servidor MCP.
          </p>
        </div>
        <button class="btn primary" (click)="startNew()">+ Novo servidor</button>
      </div>

      <div class="table">
        @for (s of servers(); track s.id) {
          <div class="row">
            <label class="switch">
              <input type="checkbox" [checked]="s.active" (change)="toggle(s)" />
              <span></span>
            </label>
            <div class="grow">
              <strong>{{ s.name }}</strong>
              <div class="muted mono clamp">{{ s.url }}</div>
            </div>
            <span class="tag">{{ s.enabledTools.length }} ferramenta(s) habilitada(s)</span>
            <button class="btn small" (click)="edit(s)">Editar</button>
            <button class="btn small danger" (click)="remove(s)">Excluir</button>
          </div>
        } @empty {
          <p class="muted">Nenhum servidor MCP cadastrado — tudo bem, o agente funciona sem eles.</p>
        }
      </div>

      @if (draft(); as d) {
        <div class="editor">
          <h3>{{ d.id ? 'Editar servidor' : 'Novo servidor' }}</h3>

          <label class="field">
            <span>Nome</span>
            <input [ngModel]="d.name" (ngModelChange)="patch({ name: $event })" maxlength="100" />
          </label>

          <label class="field">
            <span>Endereço (URL do endpoint MCP)</span>
            <input class="mono" placeholder="http://localhost:5080/mcp-demo" [ngModel]="d.url" (ngModelChange)="patch({ url: $event })" />
          </label>
          <button class="link" (click)="useDemo()">Usar o servidor MCP de demonstração embutido</button>

          <div class="actions">
            <button class="btn" (click)="test()" [disabled]="testing() || !d.url">
              {{ testing() ? 'Testando…' : 'Testar conexão' }}
            </button>
          </div>

          @if (result(); as r) {
            @if (r.ok) {
              <div class="banner ok">Conectado{{ r.serverName ? ' a ' + r.serverName : '' }} — {{ r.tools.length }} ferramenta(s) disponível(is).</div>
              <fieldset>
                <legend>Ferramentas liberadas para o agente</legend>
                @for (t of r.tools; track t.name) {
                  <label class="check">
                    <input type="checkbox" [checked]="d.enabledTools.includes(t.name)" (change)="toggleTool(t.name)" />
                    <span><span class="mono">{{ t.name }}</span><br /><span class="muted">{{ t.description }}</span></span>
                  </label>
                }
              </fieldset>
            } @else {
              <div class="banner warn">Falha na conexão: {{ r.error }}</div>
            }
          } @else if (d.enabledTools.length > 0) {
            <p class="muted">Habilitadas: <span class="mono">{{ d.enabledTools.join(', ') }}</span>. Teste a conexão para alterar a seleção.</p>
          }

          <label class="check">
            <input type="checkbox" [ngModel]="d.active" (ngModelChange)="patch({ active: $event })" />
            Habilitado para o agente
          </label>

          <div class="actions">
            <button class="btn primary" (click)="save()">Salvar</button>
            <button class="btn ghost" (click)="close()">Cancelar</button>
          </div>
        </div>
      }
    </div>
  `,
})
export class McpTab {
  private readonly api = inject(ApiService);
  private readonly toast = inject(ToastService);

  protected readonly servers = signal<McpServer[]>([]);
  protected readonly draft = signal<McpServer | null>(null);
  protected readonly result = signal<McpTestResult | null>(null);
  protected readonly testing = signal(false);

  constructor() { this.load(); }

  private async load() {
    try { this.servers.set(await this.api.getMcpServers()); } catch (e) { this.toast.error(errorMessage(e)); }
  }

  protected startNew() {
    this.result.set(null);
    this.draft.set({ id: 0, name: '', url: '', active: true, enabledTools: [] });
  }

  protected edit(s: McpServer) {
    this.result.set(null);
    this.draft.set({ ...s, enabledTools: [...s.enabledTools] });
  }

  protected close() { this.draft.set(null); this.result.set(null); }

  protected patch(p: Partial<McpServer>) { this.draft.update(d => (d ? { ...d, ...p } : d)); }

  protected useDemo() { this.patch({ name: this.draft()?.name || 'Demo MCP', url: 'http://localhost:5080/mcp-demo' }); }

  protected toggleTool(name: string) {
    this.draft.update(d => d && ({
      ...d,
      enabledTools: d.enabledTools.includes(name) ? d.enabledTools.filter(x => x !== name) : [...d.enabledTools, name],
    }));
  }

  protected async test() {
    const d = this.draft();
    if (!d) return;
    this.testing.set(true);
    try { this.result.set(await this.api.testMcp(d.url)); }
    catch (e) { this.result.set({ ok: false, error: errorMessage(e), tools: [] }); }
    finally { this.testing.set(false); }
  }

  protected async save() {
    const d = this.draft();
    if (!d) return;
    try {
      if (d.id) await this.api.updateMcpServer(d);
      else await this.api.createMcpServer(d);
      this.close();
      await this.load();
      this.toast.ok('Servidor MCP salvo.');
    } catch (e) { this.toast.error(errorMessage(e)); }
  }

  protected async toggle(s: McpServer) {
    try { await this.api.updateMcpServer({ ...s, active: !s.active }); }
    catch (e) { this.toast.error(errorMessage(e)); }
    await this.load();
  }

  protected async remove(s: McpServer) {
    try {
      await this.api.deleteMcpServer(s.id);
      await this.load();
      this.toast.ok('Servidor MCP excluído.');
    } catch (e) { this.toast.error(errorMessage(e)); }
  }
}
