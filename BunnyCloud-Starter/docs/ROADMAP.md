# BunnyCloud Roadmap

## Fase 0 — Starter Control Plane
- [x] API mínima
- [x] Modelo de servidor e estados
- [x] Fila FIFO em memória
- [x] Worker simulado
- [x] Operações create/list/get/start/stop/suspend

## Fase 1 — Base confiável
- [ ] Compilar e validar em .NET SDK 10
- [ ] Testes automatizados
- [ ] PostgreSQL para persistência
- [ ] Fila durável e idempotência
- [ ] Autenticação de contas
- [ ] Proprietário, administrador, moderador e jogador
- [ ] Códigos de convite com hash, expiração e limite de uso
- [ ] Auditoria de ações

## Fase 2 — Orquestração
- [ ] Worker separado
- [ ] Limites globais de CPU/RAM/armazenamento
- [ ] Fila com concorrência limitada e prioridade justa
- [ ] Política de retries e backoff
- [ ] Monitoramento e health checks
- [ ] Sleep automático baseado em jogadores conectados
- [ ] Inicialização sob demanda e reserva temporária de vagas

## Fase 3 — BunnyCloud Engine
- [ ] Investigar e separar API server-side do Bunny Loader
- [ ] Carregar mundo sem cliente Android
- [ ] Carregar mods server-side
- [ ] Compatibilidade de pacotes multiplayer
- [ ] Sincronização de jogadores e entidades
- [ ] Primeiro cliente Bunny Loader conectando ao Engine

## Fase 4 — Integração Bunny Loader
- [ ] Descoberta pública e pesquisa
- [ ] Entrada por código privado
- [ ] Manifesto e sincronização automática de mods
- [ ] Painel nativo na tela Multiplayer
- [ ] Console, backups e configurações
