import { Injectable, inject, signal } from '@angular/core';
import { HttpAgent } from '@ag-ui/client';
import { ApiService, errorMessage } from './api.service';
import { DashboardService } from './dashboard.service';

export type ChatItem =
  | { kind: 'user'; id: string; text: string }
  | { kind: 'assistant'; id: string; text: string; streaming: boolean }
  | { kind: 'tool'; id: string; label: string; done: boolean }
  | { kind: 'error'; id: string; text: string };

const APPROVAL_TOOL = 'solicitarAprovacao';

/** Rótulos das ferramentas nativas de skills (nomes definidos pelo AgentSkillsProvider). */
const BUILTIN_LABELS: Record<string, string> = {
  load_skill: 'Carregando skill',
  read_skill_resource: 'Lendo recurso da skill',
  run_skill_script: 'Executando script aprovado',
};

/**
 * Conversa com o agente via protocolo AG-UI (SSE). Cada conversa tem um id próprio, enviado no
 * cabeçalho X-Conversation-Id: o backend monta o agente com a configuração salva no início dela.
 *
 * Estado compartilhado com a tela:
 *  - a cada mensagem enviamos o painel em `state` (tela → agente);
 *  - quando o agente chama uma ferramenta de painel (exibirGrafico etc.), aplicamos o resultado
 *    no DashboardService (agente → tela), usando os eventos TOOL_CALL_END e TOOL_CALL_RESULT.
 */
@Injectable({ providedIn: 'root' })
export class ChatService {
  private readonly api = inject(ApiService);
  private readonly dashboard = inject(DashboardService);

  readonly items = signal<ChatItem[]>([]);
  readonly busy = signal(false);
  /** Painel de chat aberto (controlado também pelos widgets da tela, ex.: "Perguntar sobre isto"). */
  readonly open = signal(false);

  private agent?: HttpAgent;
  private labels = new Map<string, string>();
  private pendingTools = new Map<string, { name: string; args: Record<string, any> }>();

  /** Inicia uma nova conversa: descarta o histórico e carrega os rótulos das ferramentas. */
  async newConversation(): Promise<void> {
    this.agent?.abortRun();
    const id = crypto.randomUUID();
    this.agent = new HttpAgent({ url: '/agui', threadId: id, headers: { 'X-Conversation-Id': id } });
    this.items.set([]);
    this.busy.set(false);
    this.pendingTools.clear();
    try {
      const tools = await this.api.getTools();
      this.labels = new Map(tools.map(t => [t.functionKey, t.statusText]));
    } catch { /* os rótulos são opcionais */ }
  }

  /** Abre o chat e envia uma pergunta (usado pelos itens do painel). */
  async ask(text: string): Promise<void> {
    this.open.set(true);
    if (!this.agent) await this.newConversation();
    await this.send(text);
  }

  async send(text: string): Promise<void> {
    text = text.trim();
    if (!text || this.busy()) return;
    if (!this.agent) await this.newConversation();
    const agent = this.agent!;

    const userId = crypto.randomUUID();
    this.items.update(l => [...l, { kind: 'user', id: userId, text }]);
    agent.addMessage({ id: userId, role: 'user', content: text });
    // Tela → agente: o que está exibido e o que o usuário selecionou.
    agent.setState(this.dashboard.snapshot());
    this.busy.set(true);

    try {
      await agent.runAgent({}, {
        onTextMessageStartEvent: ({ event }) =>
          this.items.update(l => [...l, { kind: 'assistant', id: event.messageId, text: '', streaming: true }]),
        onTextMessageContentEvent: ({ event }) =>
          this.patch(event.messageId, i => i.kind === 'assistant' ? { ...i, text: i.text + event.delta } : i),
        onTextMessageEndEvent: ({ event }) =>
          this.patch(event.messageId, i => i.kind === 'assistant' ? { ...i, streaming: false } : i),
        onToolCallStartEvent: ({ event }) =>
          this.items.update(l => [...l, {
            kind: 'tool', id: event.toolCallId, label: this.labelFor(event.toolCallName), done: false,
          }]),
        // Guarda os argumentos já interpretados; só aplicamos na tela quando o backend confirmar (resultado ok).
        onToolCallEndEvent: ({ event, toolCallName, toolCallArgs }) => {
          this.pendingTools.set(event.toolCallId, { name: toolCallName, args: toolCallArgs });
          // Human in the loop: a ferramenta fica PAUSADA no backend; o cartão precisa aparecer já,
          // antes do resultado, para a pessoa poder decidir.
          if (toolCallName === APPROVAL_TOOL) this.dashboard.requestApproval(event.toolCallId, toolCallArgs);
        },
        onToolCallResultEvent: ({ event }) => {
          this.patch(event.toolCallId, i => i.kind === 'tool' ? { ...i, done: true } : i);
          this.applyToScreen(event.toolCallId, typeof event.content === 'string' ? event.content : JSON.stringify(event.content));
        },
        onRunErrorEvent: ({ event }) => this.pushError(event.message),
      });
    } catch (err) {
      this.pushError(errorMessage(err));
    } finally {
      // Garante que nada fique "carregando" ao fim da execução.
      this.items.update(l => l.map(i =>
        i.kind === 'tool' ? { ...i, done: true } : i.kind === 'assistant' ? { ...i, streaming: false } : i));
      this.busy.set(false);
    }
  }

  /** Agente → tela: se a ferramenta é de painel e o backend a validou (ok), desenha na página. */
  private applyToScreen(toolCallId: string, content: string) {
    const call = this.pendingTools.get(toolCallId);
    this.pendingTools.delete(toolCallId);
    if (!call) return;
    let result: any;
    try { result = JSON.parse(content); } catch { /* resultado que não é JSON: segue */ }
    if (call.name === APPROVAL_TOOL) {
      // Confirma no cartão o que o backend registrou (aprovado, reprovado ou expirado).
      const d = result?.decisao;
      if (d === 'aprovado' || d === 'reprovado' || d === 'expirado') this.dashboard.setApprovalStatus(toolCallId, d, result?.motivo);
      return;
    }
    if (result?.ok === false) return;
    this.dashboard.apply(call.name, call.args);
  }

  private labelFor(toolName: string): string {
    return this.labels.get(toolName) ?? (BUILTIN_LABELS[toolName] ? BUILTIN_LABELS[toolName] + '…' : `Executando ${toolName}…`);
  }

  private patch(id: string, fn: (i: ChatItem) => ChatItem) {
    this.items.update(l => l.map(i => (i.id === id ? fn(i) : i)));
  }

  private pushError(text: string) {
    this.items.update(l => [...l, { kind: 'error', id: crypto.randomUUID(), text }]);
  }
}
