# BunnyCloud.Worker

Este diretório é reservado para a extração do worker em processo separado.

Na primeira prova de conceito, `ServerLifecycleWorker` roda dentro do projeto `BunnyCloud.API` para manter a fila simples e executável. Antes de separar o processo, a fila em memória deverá ser substituída por uma fila durável (por exemplo, PostgreSQL/Redis) e os estados deverão ser persistidos.
