import { Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { McpTab } from './tabs/mcp-tab';
import { PromptTab } from './tabs/prompt-tab';
import { SkillsTab } from './tabs/skills-tab';
import { ToolsTab } from './tabs/tools-tab';

type TabId = 'prompt' | 'tools' | 'skills' | 'mcp';

@Component({
  selector: 'app-config-page',
  imports: [PromptTab, ToolsTab, SkillsTab, McpTab, RouterLink],
  template: `
    <header class="page-head">
      <div>
        <h1>Configuração do agente</h1>
        <p class="muted">
          Tudo é salvo no banco e aplicado quando uma <strong>nova conversa</strong> começa — sem reiniciar nada.
        </p>
      </div>
      <a class="btn primary" routerLink="/apresentacao">Ir para a apresentação →</a>
    </header>

    <nav class="tabs" role="tablist">
      @for (t of tabs; track t.id) {
        <button role="tab" [class.active]="tab() === t.id" [attr.aria-selected]="tab() === t.id" (click)="tab.set(t.id)">
          {{ t.label }}
        </button>
      }
    </nav>

    @switch (tab()) {
      @case ('prompt') { <app-prompt-tab /> }
      @case ('tools') { <app-tools-tab /> }
      @case ('skills') { <app-skills-tab /> }
      @case ('mcp') { <app-mcp-tab /> }
    }
  `,
})
export class ConfigPage {
  protected readonly tab = signal<TabId>('prompt');
  protected readonly tabs: { id: TabId; label: string }[] = [
    { id: 'prompt', label: 'Instruções' },
    { id: 'tools', label: 'Ferramentas' },
    { id: 'skills', label: 'Skills' },
    { id: 'mcp', label: 'MCP' },
  ];
}
