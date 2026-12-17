# BunnyCloud.Engine

Ainda não existe implementação do servidor Terraria dedicado neste pacote.

O Engine deverá ser uma aplicação separada responsável por:
- carregar o runtime server-side compatível com Bunny Loader;
- carregar mundo e mods conforme manifesto imutável;
- implementar o protocolo multiplayer esperado pelo cliente;
- reportar saúde, jogadores conectados e atividade ao Control Plane;
- salvar o mundo antes de suspensão/desligamento.

Não confundir o worker de gerenciamento com o Engine de jogo: são processos e responsabilidades diferentes.
