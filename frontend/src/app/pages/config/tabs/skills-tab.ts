import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, errorMessage } from '../../../core/api.service';
import { Catalog, Skill } from '../../../core/models';
import { ToastService } from '../../../core/toast.service';

@Component({
  selector: 'app-skills-tab',
  imports: [FormsModule],
  template: `
    <div class="panel">
      <div class="panel-head">
        <div>
          <h2>Skills</h2>
          <p class="muted">
            Pacotes de conhecimento carregados sob demanda: instruções + <strong>recursos</strong> (arquivos Markdown)
            + <strong>scripts</strong> aprovados no backend. Nada digitado aqui é executado como código.
          </p>
        </div>
        <button class="btn primary" (click)="startNew()">+ Nova skill</button>
      </div>

      <div class="table">
        @for (s of skills(); track s.id) {
          <div class="row">
            <label class="switch">
              <input type="checkbox" [checked]="s.active" (change)="toggle(s)" />
              <span></span>
            </label>
            <div class="grow">
              <strong>{{ s.name }}</strong>
              <div class="muted clamp">{{ s.description }}</div>
            </div>
            <span class="tag">{{ s.resources.length }} recurso(s)</span>
            <span class="tag">{{ s.scripts.length }} script(s)</span>
            <button class="btn small" (click)="edit(s)">Editar</button>
            <button class="btn small danger" (click)="remove(s)">Excluir</button>
          </div>
        } @empty {
          <p class="muted">Nenhuma skill cadastrada.</p>
        }
      </div>

      @if (draft(); as d) {
        <div class="editor">
          <h3>{{ d.id ? 'Editar skill' : 'Nova skill' }}</h3>

          <label class="field">
            <span>Nome</span>
            <input [ngModel]="d.name" (ngModelChange)="patch({ name: $event })" maxlength="100" />
          </label>

          <label class="field">
            <span>Descrição (o agente usa para decidir quando carregar a skill)</span>
            <textarea rows="3" [ngModel]="d.description" (ngModelChange)="patch({ description: $event })"></textarea>
          </label>

          <label class="field">
            <span>Instruções (lidas quando a skill é carregada)</span>
            <textarea class="mono" rows="8" [ngModel]="d.instructions" (ngModelChange)="patch({ instructions: $event })"></textarea>
          </label>

          <div class="two-col">
            <fieldset>
              <legend>Recursos aprovados (.md)</legend>
              @for (r of catalog()?.resources ?? []; track r) {
                <label class="check">
                  <input type="checkbox" [checked]="d.resources.includes(r)" (change)="toggleItem('resources', r)" />
                  <span class="mono">{{ r }}</span>
                </label>
              } @empty { <span class="muted">Nenhum arquivo em Content/resources.</span> }
            </fieldset>

            <fieldset>
              <legend>Scripts aprovados</legend>
              @for (sc of catalog()?.scripts ?? []; track sc.key) {
                <label class="check">
                  <input type="checkbox" [checked]="d.scripts.includes(sc.key)" (change)="toggleItem('scripts', sc.key)" />
                  <span><span class="mono">{{ sc.key }}</span><br /><span class="muted">{{ sc.description }}</span></span>
                </label>
              }
            </fieldset>
          </div>

          <label class="check">
            <input type="checkbox" [ngModel]="d.active" (ngModelChange)="patch({ active: $event })" />
            Habilitada para o agente
          </label>

          <div class="actions">
            <button class="btn primary" (click)="save()">Salvar</button>
            <button class="btn ghost" (click)="draft.set(null)">Cancelar</button>
          </div>
        </div>
      }
    </div>
  `,
})
export class SkillsTab {
  private readonly api = inject(ApiService);
  private readonly toast = inject(ToastService);

  protected readonly skills = signal<Skill[]>([]);
  protected readonly catalog = signal<Catalog | null>(null);
  protected readonly draft = signal<Skill | null>(null);

  constructor() { this.load(); }

  private async load() {
    try {
      const [skills, catalog] = await Promise.all([this.api.getSkills(), this.api.getCatalog()]);
      this.skills.set(skills);
      this.catalog.set(catalog);
    } catch (e) { this.toast.error(errorMessage(e)); }
  }

  protected startNew() {
    this.draft.set({ id: 0, name: '', description: '', instructions: '', active: true, resources: [], scripts: [] });
  }

  protected edit(s: Skill) { this.draft.set({ ...s, resources: [...s.resources], scripts: [...s.scripts] }); }

  protected patch(p: Partial<Skill>) { this.draft.update(d => (d ? { ...d, ...p } : d)); }

  protected toggleItem(field: 'resources' | 'scripts', value: string) {
    this.draft.update(d => {
      if (!d) return d;
      const list = d[field];
      return { ...d, [field]: list.includes(value) ? list.filter(x => x !== value) : [...list, value] };
    });
  }

  protected async save() {
    const d = this.draft();
    if (!d) return;
    try {
      if (d.id) await this.api.updateSkill(d);
      else await this.api.createSkill(d);
      this.draft.set(null);
      this.skills.set(await this.api.getSkills());
      this.toast.ok('Skill salva.');
    } catch (e) { this.toast.error(errorMessage(e)); }
  }

  protected async toggle(s: Skill) {
    try {
      await this.api.updateSkill({ ...s, active: !s.active });
    } catch (e) { this.toast.error(errorMessage(e)); }
    this.skills.set(await this.api.getSkills());
  }

  protected async remove(s: Skill) {
    try {
      await this.api.deleteSkill(s.id);
      this.skills.set(await this.api.getSkills());
      this.toast.ok('Skill excluída.');
    } catch (e) { this.toast.error(errorMessage(e)); }
  }
}
