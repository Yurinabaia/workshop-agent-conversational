import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ToastService } from './core/toast.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <nav class="topbar">
      <span class="brand">🤖 Workshop de Agentes</span>
      <div class="navlinks">
        <a routerLink="/config" routerLinkActive="active">1 · Configuração</a>
        <a routerLink="/apresentacao" routerLinkActive="active">2 · Apresentação</a>
      </div>
    </nav>
    <main class="container"><router-outlet /></main>

    @if (toast.toast(); as t) {
      <div class="toast" [class.error]="t.kind === 'error'" role="status">{{ t.text }}</div>
    }
  `,
})
export class App {
  protected readonly toast = inject(ToastService);
}
