import { Component } from '@angular/core';
import { ChatWidget } from './chat-widget';
import { Dashboard } from './dashboard';
import { SelectionAsk } from './selection-ask';

@Component({
  selector: 'app-presentation-page',
  imports: [ChatWidget, Dashboard, SelectionAsk],
  template: `
    <section class="hero">
      <span class="eyebrow">Workshop</span>
      <h1>Agentes Conversacionais na Prática</h1>
      <p class="lead">
        Veja como instruções, ferramentas, skills e servidores MCP mudam o comportamento de um agente —
        ao vivo, sem editar código e sem reiniciar a aplicação.
      </p>
      <div class="hero-cards">
        <div class="card"><strong>1. Instruções</strong><span>O system prompt define persona e regras.</span></div>
        <div class="card"><strong>2. Ferramentas</strong><span>Funções reais do backend que o agente chama.</span></div>
        <div class="card"><strong>3. Skills e MCP</strong><span>Conhecimento sob demanda e ferramentas externas.</span></div>
      </div>
      <p class="muted">
        Use o botão de chat no canto inferior direito para conversar com o Atlas 👉 —
        ou <strong>selecione qualquer texto desta página</strong> para perguntar sobre ele.
      </p>
    </section>

    <app-dashboard />
    <app-chat-widget />
    <app-selection-ask />
  `,
})
export class PresentationPage {}
