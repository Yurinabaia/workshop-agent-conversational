# Tópicos do workshop “Agentes Conversacionais na Prática”

## 1. O que é um agente conversacional
Um agente é um modelo de linguagem (LLM) que recebe instruções, mantém o contexto da conversa e pode decidir usar ferramentas para agir no mundo, em vez de apenas gerar texto.

## 2. Instruções (system prompt)
O system prompt define persona, tom, regras e limites. Mudar o prompt muda o comportamento sem tocar em código.

## 3. Ferramentas (function calling)
Funções do backend que o agente pode chamar. O modelo escolhe a ferramenta pela descrição; o código só é executado pelo servidor.

## 4. Skills, recursos e scripts
Skills empacotam instruções especializadas, documentos de referência (recursos) e scripts aprovados. São carregadas sob demanda para economizar contexto.

## 5. MCP (Model Context Protocol)
Padrão aberto para plugar ferramentas externas ao agente. Um servidor MCP expõe ferramentas que o agente descobre em tempo de execução.

## 6. AG-UI e streaming
Protocolo de eventos (SSE) entre o agente e a interface: texto em streaming, início e fim de chamadas de ferramenta, erros e término da execução.
