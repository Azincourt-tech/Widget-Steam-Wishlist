# Steam Wishlist Widget — instruções para o Codex

Aplicativo desktop em .NET 10, Avalonia 12 e MVVM. Converse e documente em português do Brasil. Use inglês nos identificadores. Consulte o [guia técnico](docs/CONTRIBUTING.md), o [roadmap](docs/ROADMAP.md) e a [política de segurança](SECURITY.md) conforme a tarefa.

## Delegação

Para qualquer alteração de interface, leia o [guia de design](DESIGN.md) antes de desenhar, implementar ou revisar.

O agente principal coordena o trabalho. Delegue conforme a área e o risco, seguindo o [fluxo de agentes e revisão](docs/AGENTES-CODEX.md). Para tarefas com partes independentes, distribua arquivos distintos. O autor não aprova a própria alteração. Se os perfis não estiverem disponíveis, use os recursos permitidos na sessão e informe como a revisão foi feita. Respeite as instruções do usuário e os limites da sessão.

Antes de editar, leia as regras de cada área envolvida, inclusive quando iniciar na raiz.

| Área | Orientação |
|---|---|
| Lógica, Steam, persistência e ViewModels | [Core](src/SteamWishlistWidget.Core/AGENTS.md) |
| Interface, temas e Windows | [Aplicativo](src/SteamWishlistWidget/AGENTS.md) |
| Testes e fakes | [Testes](tests/SteamWishlistWidget.Tests/AGENTS.md) |
| Automação e publicação | [GitHub](.github/AGENTS.md) |

## Regras comuns

- Confira a branch e as alterações locais antes de editar. Preserve o trabalho alheio. Crie features a partir de `develop` quando solicitado. A `main` é de lançamento. O principal cuida de branches, commits, push e publicação conforme o pedido.
- Use apenas dados fictícios em testes, demonstrações e imagens. Nunca abra configurações pessoais para testar. Não registre SteamID, links de perfil nem credenciais. O SteamID persistido fica protegido pelo sistema operacional.
- Preserve as decisões de produto e a arquitetura. Discuta dependências novas e mudanças de escopo relevantes com o usuário. O suporte a Linux fica por último no planejamento.
- Para código, compile e teste a solução. Para alterações visuais, confira a janela real com `--demo`. Para documentação ou configuração, valide referências e o formato alterado. Atualize a documentação afetada e confira o diff, incluindo arquivos novos.
- Ao concluir, relate o resultado, verificações efetivamente executadas, limitações e decisões pendentes.
