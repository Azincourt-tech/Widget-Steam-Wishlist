# Testes do widget

Siga o [guia da raiz](../../AGENTS.md) e as [regras de testes e fakes](CLAUDE.md). O projeto xUnit referencia apenas o Core.

- Teste comportamento observável e regressões. Use fakes, respostas JSON/XML locais, relógios controláveis quando aplicável e armazenamento temporário. Não dependa da Steam, do perfil pessoal, do registro real ou das notificações do sistema.
- Cubra também resposta vazia, erro e cancelamento quando pertinentes. Isole testes específicos de Windows e mantenha a suíte portátil.
- Rode os testes afetados e informe os resultados ao principal. A verificação integrada usa `dotnet test SteamWishlistWidget.sln` na raiz.
