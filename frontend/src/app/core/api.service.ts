import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import {
  AgentSettings, Catalog, McpServer, McpTestResult, ProviderStatus, Skill, Tool,
} from './models';

/** Extrai a mensagem amigável de um ProblemDetails (RFC 7807) devolvido pelo backend. */
export function errorMessage(err: unknown): string {
  if (err instanceof HttpErrorResponse) {
    return err.error?.title ?? (err.status === 0 ? 'Backend indisponível. Ele está em execução?' : err.message);
  }
  return err instanceof Error ? err.message : String(err);
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);

  // Agente
  getAgent = () => firstValueFrom(this.http.get<AgentSettings>('/api/agent'));
  saveAgent = (a: Pick<AgentSettings, 'name' | 'systemPrompt'>) =>
    firstValueFrom(this.http.put<AgentSettings>('/api/agent', a));
  resetPrompt = () => firstValueFrom(this.http.post<AgentSettings>('/api/agent/reset-prompt', {}));

  // Catálogo e status
  getCatalog = () => firstValueFrom(this.http.get<Catalog>('/api/catalog'));
  getStatus = () => firstValueFrom(this.http.get<ProviderStatus>('/api/status'));

  // Human in the loop
  decideApproval = (toolCallId: string, aprovado: boolean, motivo?: string) =>
    firstValueFrom(this.http.post<void>(`/api/approvals/${encodeURIComponent(toolCallId)}`, { aprovado, motivo }));

  // Ferramentas
  getTools = () => firstValueFrom(this.http.get<Tool[]>('/api/tools'));
  createTool = (t: Omit<Tool, 'id'>) => firstValueFrom(this.http.post<Tool>('/api/tools', t));
  updateTool = (t: Tool) => firstValueFrom(this.http.put<Tool>(`/api/tools/${t.id}`, t));
  deleteTool = (id: number) => firstValueFrom(this.http.delete<void>(`/api/tools/${id}`));

  // Skills
  getSkills = () => firstValueFrom(this.http.get<Skill[]>('/api/skills'));
  createSkill = (s: Omit<Skill, 'id'>) => firstValueFrom(this.http.post<Skill>('/api/skills', s));
  updateSkill = (s: Skill) => firstValueFrom(this.http.put<Skill>(`/api/skills/${s.id}`, s));
  deleteSkill = (id: number) => firstValueFrom(this.http.delete<void>(`/api/skills/${id}`));

  // MCP
  getMcpServers = () => firstValueFrom(this.http.get<McpServer[]>('/api/mcp-servers'));
  createMcpServer = (s: Omit<McpServer, 'id'>) => firstValueFrom(this.http.post<McpServer>('/api/mcp-servers', s));
  updateMcpServer = (s: McpServer) => firstValueFrom(this.http.put<McpServer>(`/api/mcp-servers/${s.id}`, s));
  deleteMcpServer = (id: number) => firstValueFrom(this.http.delete<void>(`/api/mcp-servers/${id}`));
  testMcp = (url: string) => firstValueFrom(this.http.post<McpTestResult>('/api/mcp-servers/test', { url }));
}
