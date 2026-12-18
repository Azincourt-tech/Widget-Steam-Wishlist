# Steam Wishlist Widget — guia de design

O widget serve para consultar promoções rapidamente sem ocupar a área de trabalho. O olhar deve encontrar primeiro o jogo, depois o desconto e o preço final. Preserve a mesma hierarquia em todos os temas. A identidade vem da combinação de fontes, das capas e das cores de destaque.

Este guia registra as decisões visuais. Os valores em execução ficam nos [temas](src/SteamWishlistWidget/Themes), [estilos compartilhados](src/SteamWishlistWidget/Styles/Controls.axaml) e [janelas](src/SteamWishlistWidget/Views). Atualize o guia e as capturas quando uma decisão mudar. Medidas em unidades lógicas do Avalonia, antes da escala do sistema.

## Referências implementadas

| Escuro | Claro |
|---|---|
| ![Lista escura](docs/widget-dark.png) | ![Lista clara](docs/widget-light.png) |

| Cyberpunk 2077 | Baldur’s Gate 3 | GTA VI |
|---|---|---|
| ![Ciano e amarelo](docs/widget-cyberpunk.png) | ![Dourado e ameixa](docs/widget-baldurs-gate.png) | ![Rosa e turquesa](docs/widget-gta-vi.png) |

As capturas usam dados de demonstração. O efeito Vidro precisa ser avaliado sobre fundos reais claros, escuros e variados. Uma imagem com fundo preto não comprova o desfoque.

## Tipografia

As duas famílias estão [embutidas no aplicativo](src/SteamWishlistWidget/Assets/Fonts/README.md). Use os recursos definidos em [App.axaml](src/SteamWishlistWidget/App.axaml).

| Uso | Família e recurso | Tamanho / peso |
|---|---|---|
| Título do widget e das configurações | JetBrains Mono, `MonoFont` | 14 e 15, Bold |
| Grupos das configurações | JetBrains Mono | 12, SemiBold |
| Horário e contagem | JetBrains Mono | 11, Regular |
| Nome do jogo | Exo 2, `UiFont` | 14, SemiBold, entrelinha 17 |
| Desconto e preço original | JetBrains Mono | 11, Bold no desconto e Regular tachado no original |
| Preço final | JetBrains Mono | 12, Bold |
| Botões principais e textos | Exo 2 | 13, Medium nos botões e Regular no corpo |
| Dicas e opções segmentadas | Exo 2 | 12 |

Use Exo 2 para leitura contínua e JetBrains Mono para títulos curtos, números e comparação de valores. Não reduza a fonte para acomodar nomes longos. Permita até duas linhas, mantenha o número de uma sequência junto à palavra anterior e ofereça o título completo ao passar o mouse.

## Paletas

| Tema / identificador | Fundo do painel | Título | Ação | Desconto |
|---|---|---|---|---|
| Escuro / `Dark` | #F51C1C1E | #F5F5F7 | #0065CC | #52DF79 |
| Claro / `Light` | #F7FFFFFF | #1C1C1E | #0065CC | #166A32 |
| Vidro / `Glass` | #CE161722 | #F5F5F7 | #0065CC | #52DF79 |
| Cyberpunk 2077 / `Cyberpunk` | #10121E | #FCEE09 | #FCEE09 | #45EFFF |
| Baldur’s Gate 3 / `BaldursGate` | #211921 | #F0C580 | #F0C580 | #B1E2C0 |
| GTA VI / `GtaVI` | #241734 | #FF9ACC | #FF9ACC | #70F3ED |

Valores de oito dígitos usam AARRGGBB. Aplique as cores com `DynamicResource`. Use `Heading`, `TextMain` e `TextDim` para a hierarquia, `Accent` com `OnAccent` para ações, `Green` com `GreenSoft` para descontos e `Badge` com `OnBadge` para o contador. Os nomes históricos Green e GreenSoft também representam descontos em ciano. Preserve a indicação em texto e verifique o contraste sobre o fundo composto.

## Componentes e interação

- **[Painel principal](src/SteamWishlistWidget/Views/MainWindow.axaml)** — 376 de largura, raio 18, borda 1 e margem externa 14 para sombra. No Vidro, sem sombra externa e com raio nativo no Windows. O logo Steam branco fica em um quadrado de 31. Cabeçalho sempre visível com atualizar, minimizar e mais ações. Configurações, fixar e fechar ficam no menu. Preserve o clique direito.
- **Linha de jogo** — altura 46 definida em [WidgetViewModel](src/SteamWishlistWidget.Core/ViewModels/WidgetViewModel.cs), raio 8, capa 72 × 27 com raio 6. Deixe 10 entre capa e nome. Alinhe preços à direita. Sem desconto, oculte a etiqueta e o preço anterior. O foco de teclado deve ser perceptível. Tab alcança a lista, setas mudam de linha e Enter abre o jogo. Arrastar a janela não deve acionar o jogo.
- **Minimizado** — área de 52 × 52, círculo de 44, logo de 26 e contador de altura 18. Oculte o contador quando não houver promoções. Preserve a borda direita ao restaurar desse lado da tela.
- **[Configurações](src/SteamWishlistWidget/Views/SettingsWindow.axaml)** — margem 16, raio do painel 18 e cartões de raio 12. Agrupe Aparência, Perfil Steam e Loja à esquerda, Lista e Sistema à direita. Mantenha título e ações fora da área rolável. Seletor expansível com seis [amostras](src/SteamWishlistWidget/Themes/ThemeOption.cs) em duas colunas. A seleção atualiza a prévia imediatamente. Cancelar, Esc ou fechar restauram a escolha salva.
- **Estados** — no primeiro uso, explique qual perfil informar e a necessidade de lista pública. Diferencie carregamento, falha de conexão e ausência de promoções. Evite deslocar controles sob o ponteiro. Dê nomes acessíveis aos ícones. Use movimento breve para comunicar mudança de estado e respeite a preferência de redução de movimento.

## Espaço disponível nas janelas

Em Configurações e Detalhes, considere a área útil do monitor na escala do sistema. A partir de 852 unidades de largura, use uma janela de 836 com duas colunas de 376 e espaço de 18 entre elas. Ao adicionar conteúdo, distribua os grupos relacionados entre as colunas antes de aumentar a altura. Preserve as fontes, a ordem de leitura e a navegação por teclado.

Em telas estreitas, empilhe os grupos em uma coluna. As larguras de referência são 442 para Configurações e 452 para Detalhes. Em telas baixas, mantenha as ações acessíveis e permita rolagem do conteúdo central.

[Ver captura das configurações com o seletor aberto](docs/settings.png)

## Detalhes do jogo

A [janela de detalhes](src/SteamWishlistWidget/Views/GameDetailsWindow.axaml) abre sem bloquear a lista. Na disposição ampla, mantenha a galeria e a identificação do jogo à esquerda, com a compatibilidade e as abas à direita. O rodapé reúne a oferta e a ação de abrir a loja. No tema Vidro, use a superfície opaca das configurações.

1. Arraste pelo título e feche pelo botão ou com Esc. Na galeria, preserve a proporção da capa e das capturas. Mostre miniaturas, contador e navegação quando houver mais de uma imagem. As setas horizontais percorrem a galeria ou as abas conforme o foco.
2. Nome em Exo 2 SemiBold, desenvolvedora e data. Mantenha suporte a controle e sistemas compatíveis visíveis ao trocar de aba. Diferencie suporte total, parcial e informação ausente.
3. Abas em JetBrains Mono. **Visão geral** reúne avaliações, descrição e marcadores. **Recursos** reúne idiomas, modos de jogo, conquistas e nuvem. **Requisitos** mostra mínimos por sistema quando disponíveis.
4. Rodapé com preço final e **Abrir na Steam**. Mostre desconto, preço original, economia e prazo somente quando conhecidos. Não confunda dado ausente com falta de suporte.

Se a oferta mudou ou venceu ao consultar os detalhes, oriente a conferir o preço na Steam. Em falhas parciais, preserve os dados recebidos e permita tentar de novo. Mantenha o acesso à loja mesmo sem detalhes. A compatibilidade do jogo com Linux ou macOS é independente do suporte do próprio widget.

[Ver captura da janela no tema Escuro](docs/game-details.png)

## Conferência visual

Execute `dotnet run --project src/SteamWishlistWidget -- --demo --theme=Dark` e substitua Dark pelo identificador da tabela. Use somente perfis fictícios. Compare as janelas com as capturas e registre o que foi verificado.

- Para estilos compartilhados, passe pelos seis temas. Teste salvar, cancelar e reabrir. Confira foco, menus, teclas e arrasto.
- Verifique nomes extensos, preços largos, jogos sem desconto e imagens indisponíveis. Use dados simulados para estados fora da demonstração padrão.
- Confira escala de 100%, 125% e 150% quando disponíveis, inclusive em telas baixas. Procure cortes, controles inacessíveis e mudanças de posição. Como meta de revisão, busque contraste de pelo menos 4,5 para 1 no texto pequeno.
- Informe ao [responsável pela revisão](docs/AGENTES-CODEX.md) os temas e escalas observados, as limitações e qualquer diferença em relação ao desenho aprovado.
