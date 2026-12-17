# Aplicativo Avalonia

Siga o [guia da raiz](../../AGENTS.md) e o [guia técnico](../../docs/CONTRIBUTING.md#temas-e-estilos). A composição fica em App.axaml.cs. Views tratam interação e aparência. Lógica de produto fica no Core.

- Preserve o logo Steam, painel de 376 px, linhas de 46 px e cabeçalho com atualizar, minimizar e mais ações. Use JetBrains Mono para títulos e números, Exo 2 para nomes, texto e controles.
- Use os recursos dinâmicos de cor e os estilos existentes. Confira Escuro, Claro, Vidro, Cyberpunk 2077, Baldur’s Gate 3 e GTA VI ao alterar estilos compartilhados. Valide a prévia e a restauração ao cancelar.
- Use bindings compilados com x:DataType, nomes acessíveis, foco visível e operação por teclado. Diferencie clique de arrasto. Preserve o posicionamento ao minimizar e a moldura do Vidro.
- Rode `dotnet run --project src/SteamWishlistWidget -- --demo --theme=Dark` a partir da raiz. Use as opções de [ThemeNames](../SteamWishlistWidget.Core/Models/ThemeNames.cs). Confira capturas reais, títulos longos, falhas e escalas relevantes. Não feche a instância pessoal do usuário.
