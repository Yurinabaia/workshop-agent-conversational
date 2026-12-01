export interface AgentSettings {
  name: string;
  systemPrompt: string;
  updatedAt: string;
}

export interface Tool {
  id: number;
  functionKey: string;
  description: string;
  statusText: string;
  active: boolean;
}

export interface Skill {
  id: number;
  name: string;
  description: string;
  instructions: string;
  active: boolean;
  resources: string[];
  scripts: string[];
}

export interface McpServer {
  id: number;
  name: string;
  url: string;
  active: boolean;
  enabledTools: string[];
}

export interface McpToolInfo {
  name: string;
  description?: string | null;
}

export interface McpTestResult {
  ok: boolean;
  error?: string | null;
  serverName?: string | null;
  tools: McpToolInfo[];
}

export interface CatalogFunction {
  key: string;
  defaultDescription: string;
  defaultStatusText: string;
}

export interface CatalogScript {
  key: string;
  description: string;
}

/** O que o backend aprovou: a interface só escolhe entre estes itens. */
export interface Catalog {
  functions: CatalogFunction[];
  resources: string[];
  scripts: CatalogScript[];
}

export interface ProviderStatus {
  provider: string;
  model: string;
  configured: boolean;
  message?: string | null;
}
