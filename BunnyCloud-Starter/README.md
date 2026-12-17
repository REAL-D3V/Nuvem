# BunnyCloud — Starter

Primeiro pacote de implementação do BunnyCloud. Este é um **protótipo de Control Plane**: API de gerenciamento, estados de servidor e fila FIFO de operações com um worker em background.

> Ainda não é um servidor Terraria dedicado. O Engine real, autenticação, banco persistente, catálogo de mods, rede multiplayer e integração com o Bunny Loader serão etapas posteriores.

## Requisitos

- .NET SDK 10.0
- Docker (opcional)

## Executar localmente

Na pasta `src/BunnyCloud.API`:

```bash
dotnet run
```

A API informa no terminal o endereço HTTP/HTTPS usado pelo ASP.NET Core.

## Endpoints disponíveis

| Método | Rota | Função |
|---|---|---|
| GET | `/health` | Verificar saúde da API |
| GET | `/api/servers` | Listar servidores |
| POST | `/api/servers` | Criar servidor |
| GET | `/api/servers/{id}` | Consultar servidor |
| POST | `/api/servers/{id}/start` | Enfileirar inicialização |
| POST | `/api/servers/{id}/stop` | Enfileirar desligamento |
| POST | `/api/servers/{id}/suspend` | Enfileirar suspensão manual |

### Criar servidor

```bash
curl -X POST http://localhost:5000/api/servers \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Meu mundo",
    "visibility": "public",
    "maxPlayers": 8,
    "idleTimeoutSeconds": 600
  }'
```

A porta pode ser diferente conforme o perfil de execução. Consulte a saída do `dotnet run`.

### Iniciar servidor

```bash
curl -X POST http://localhost:5000/api/servers/ID_DO_SERVIDOR/start
```

A inicialização é simulada pelo worker e muda o estado para `Online` após um pequeno atraso.

## Estados implementados

- `Offline`
- `Starting`
- `Online`
- `Stopping`
- `Suspending`
- `Suspended`
- `Error`

## Decisões do produto refletidas neste starter

- Servidores podem ser `public` ou `private`.
- A fila de operações é FIFO.
- O proprietário não precisa estar online para a instância existir.
- A suspensão libera a instância lógica, preservando a configuração do servidor.
- O tempo ocioso padrão sugerido é 600 segundos (10 minutos).

## Limitações intencionais desta primeira versão

1. Os dados ficam em memória e são perdidos ao reiniciar a API.
2. Não há login, contas, papéis ou autorização ainda.
3. Não há implementação real de Terraria networking.
4. O worker simula inicialização/desligamento; não cria processos de Engine.
5. O endpoint de suspensão é administrativo; a detecção automática de zero jogadores será ligada ao Engine multiplayer real.
6. Não execute este protótipo exposto publicamente. Ainda não possui autenticação nem hardening de produção.

## Próximas etapas

1. Compilar e testar este starter.
2. Adicionar persistência PostgreSQL.
3. Adicionar autenticação e permissões.
4. Implementar fila durável e limites globais de capacidade.
5. Criar o processo BunnyCloud Engine e provar o protocolo Terraria/Bunny Loader.
6. Integrar descoberta, convites por código e sincronização de mods no Bunny Loader.

## Estrutura

```text
BunnyCloud-Starter/
├── src/
│   ├── BunnyCloud.Domain/
│   ├── BunnyCloud.Application/
│   ├── BunnyCloud.Infrastructure/
│   ├── BunnyCloud.API/
│   ├── BunnyCloud.Worker/       # ponto de extração do worker em processo separado
│   └── BunnyCloud.Engine/       # contrato/planejamento do Engine Terraria
├── tests/
├── docker-compose.yml
└── README.md
```
