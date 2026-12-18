<div align="center">

<img src="docs/icon.png" alt="Ícone do Steam Wishlist Widget" width="96" />

# 🎮 Steam Wishlist Widget

**Sua lista de desejos da Steam na área de trabalho do Windows, com as promoções sempre no topo.**

[![Versão em desenvolvimento](https://img.shields.io/badge/vers%C3%A3o-1.0.0%20em%20desenvolvimento-59636e)](Directory.Build.props)
[![Downloads no GitHub](https://img.shields.io/badge/downloads-GitHub%20Releases-2563eb)](https://github.com/Azincourt-tech/Widget-Steam-Wishlist/releases)
[![CI na develop](https://github.com/Azincourt-tech/Widget-Steam-Wishlist/actions/workflows/ci.yml/badge.svg?branch=develop)](https://github.com/Azincourt-tech/Widget-Steam-Wishlist/actions/workflows/ci.yml?query=branch%3Adevelop)
[![Licença MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-blue)](LICENSE)

<!-- Na primeira release, substitua os dois primeiros selos pelos dinâmicos abaixo.
[![Versão publicada](https://img.shields.io/github/v/release/Azincourt-tech/Widget-Steam-Wishlist?label=vers%C3%A3o)](https://github.com/Azincourt-tech/Widget-Steam-Wishlist/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/Azincourt-tech/Widget-Steam-Wishlist/total?label=downloads)](https://github.com/Azincourt-tech/Widget-Steam-Wishlist/releases)
-->

![Windows 10 ou 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![Avalonia 12](https://img.shields.io/badge/Avalonia-12-6746ef)
[![Linux no planejamento](https://img.shields.io/badge/Linux-planejado-59636e)](docs/ROADMAP.md#-suporte-a-linux)

[**Baixar**](#baixar) · [Primeiros passos](#primeiros-passos) · [Temas](#temas) · [Perguntas frequentes](#perguntas-frequentes) · [Guia técnico](docs/CONTRIBUTING.md)

<img src="docs/widget-dark.png" alt="Widget no tema escuro" width="340" />
&nbsp;&nbsp;
<img src="docs/widget-cyberpunk.png" alt="Widget no tema Cyberpunk 2077" width="340" />

</div>

---

## Baixar

O widget é gratuito e requer **Windows 10 versão 2004 (build 19041) ou posterior, ou Windows 11**, em um computador x64.

Ainda não há um executável publicado. Para testar agora, siga o [guia para rodar pelo código](docs/CONTRIBUTING.md#primeiros-passos). O [modo demonstração](docs/CONTRIBUTING.md#modo-demonstração) permite explorar os temas e os detalhes sem informar seu perfil.

Quando a primeira versão estiver disponível, abra [Releases](https://github.com/Azincourt-tech/Widget-Steam-Wishlist/releases), baixe `SteamWishlistWidget-v<versão>-win-x64.exe` e abra o arquivo com dois cliques. O executável já inclui o .NET.

> Guarde o arquivo em uma pasta fixa, como `C:\Apps\SteamWishlistWidget`, **antes de ativar Iniciar com o Windows**. Se mover o arquivo depois, o Windows continuará procurando no caminho antigo.

## Primeiros passos

1. Na Steam, acesse **Perfil → Editar perfil → Configurações de privacidade**. Para o widget conseguir ler a lista, **Detalhes do jogo** precisa estar em **Público**. Essa opção também torna outras informações sobre seus jogos públicas.
2. Copie o endereço da página do seu perfil Steam e cole no widget. Você também pode usar o SteamID64.
3. Clique em **Conectar**. Em **Mais ações (⋯) → Configurações**, confira se o país da loja corresponde ao da sua conta.

## Recursos

| | |
|---|---|
| 🏷️ **Promoções primeiro** | Jogos com desconto no topo (maior desconto primeiro), depois os mais baratos |
| 📜 **Lista completa** | Todos os jogos da lista de desejos, com barra de rolagem discreta |
| 🎮 **Detalhes do jogo** | Galeria, avaliações, suporte a controle e requisitos por sistema |
| 🎨 **6 temas** | Escuro, Claro, Vidro e três paletas inspiradas em jogos |
| 🔽 **Modo ícone** | Minimiza para um ícone da Steam com o número de jogos em promoção |
| 📌 **Fixar** | Mantém o widget sempre visível sobre as outras janelas |
| 🔄 **Atualização automática** | A cada 15 min, 30 min, 1 h ou 3 h |
| 🔔 **Aviso de promoção** | Notificação do Windows quando um jogo da lista entra em promoção |
| 🚀 **Inicia com o Windows** | Opcional |
| 🔒 **Sem login** | Acesso à lista pública pelo link do perfil ou SteamID64 |

---

## Temas

Abra **Configurações → Tema** para experimentar as seis opções. A prévia muda na hora. Use **Salvar** para manter o tema ou **Cancelar** para voltar ao anterior.

| Escuro | Claro | Vidro |
|---|---|---|
| ![Escuro](docs/widget-dark.png) | ![Claro](docs/widget-light.png) | ![Vidro](docs/widget-glass.png) |

| Cyberpunk 2077 | Baldur’s Gate 3 | GTA VI |
|---|---|---|
| ![Cyberpunk 2077](docs/widget-cyberpunk.png) | ![Baldur’s Gate 3](docs/widget-baldurs-gate.png) | ![GTA VI](docs/widget-gta-vi.png) |

As capturas usam o modo demonstração. No tema Vidro, o efeito de transparência depende do fundo da área de trabalho.

## Como usar

- **Arraste** o widget por qualquer parte para mudar de lugar
- Use o cabeçalho para **atualizar**, **minimizar** ou abrir **Mais ações (⋯)** para configurar, fixar ou fechar
- **Clique num jogo** para ver os detalhes. Pelo teclado, use Tab para chegar à lista, ↑ e ↓ para navegar e Enter para abrir
- **Clique direito** para o menu com as mesmas ações
- **Minimizado**, clique no ícone da Steam para abrir a lista de novo

### Detalhes do jogo

Use as miniaturas para explorar as imagens. O suporte a controle e os sistemas compatíveis aparecem logo abaixo do nome do jogo, quando informados pela Steam.

- **Visão geral** reúne avaliações, descrição e gêneros.
- **Recursos** mostra idiomas e recursos como conquistas e Steam Cloud.
- **Requisitos** permite consultar os mínimos de cada sistema disponível.

Use ← e → com o foco na galeria ou nas abas. Pressione Esc para fechar a janela. Para acessar a loja, escolha **Abrir na Steam**. Se preferir ir direto para a loja ao clicar no jogo, selecione **Configurações → Ao clicar em um jogo → Abrir na loja** e salve.

Quando há espaço, a galeria fica ao lado das abas. Em telas estreitas, o conteúdo aparece em uma coluna com rolagem.

![Galeria, compatibilidade e oferta de um jogo de demonstração](docs/game-details.png)

---

## ⚙️ Configurações

Em telas largas, as opções de aparência, perfil e loja ficam à esquerda. As opções da lista e do sistema ficam à direita. Em telas estreitas, os grupos aparecem em sequência.

![Configurações com o seletor de temas aberto](docs/settings.png)

Abra **Mais ações (⋯) → Configurações** ou clique com o botão direito e escolha **Configurações**.

| Opção | Valores |
|---|---|
| **Tema** | Escuro, Claro, Vidro, Cyberpunk 2077, Baldur’s Gate 3 e GTA VI |
| **Ao clicar em um jogo** | Ver detalhes (padrão) ou Abrir na loja |
| **Perfil Steam** | Link do perfil ou SteamID64 |
| **Idioma da loja** | 30 idiomas, incluindo português do Brasil (padrão) e de Portugal. A escolha muda os dados consultados na Steam e a interface continua em português do Brasil. |
| **País da loja** | Escolha o país ou território da consulta. O padrão é Brasil (BR). A Steam define a moeda e a disponibilidade de cada oferta. |
| **Jogos visíveis** | 3, 5, 8, 10 ou 15 antes da rolagem |
| **Atualizar a cada** | 15 min, 30 min, 1 h, 3 h |
| **Mostrar só promoções** | Esconde os jogos sem desconto |
| **Preço máximo** | Mostra jogos com preço final até o valor informado, inclusive. Deixe em branco para remover o limite. |
| **Iniciar com o Windows** | Liga ou desliga |
| **Avisar sobre novas promoções** | Liga ou desliga (vem ligado) |

Em **Configurações → Lista**, digite o preço na moeda da loja, sem símbolo nem separador de milhar. Por exemplo, com a loja brasileira, `50`, `50,00` e `50.00` incluem jogos de até R$ 50,00. Combine com **Mostrar só promoções** para ver apenas os jogos com desconto nessa faixa. O contador e os avisos seguem o filtro.

Trocar o país limpa o campo para evitar que o mesmo valor seja aplicado em outra moeda. Informe um novo limite antes de salvar ou clique em **Cancelar** para manter as preferências anteriores.

---

## 🔒 Privacidade

- O widget **não pede login nem senha**. Ele só lê informações públicas do seu perfil na Steam.
- Seu perfil fica salvo **criptografado** no seu computador e só pode ser lido pela sua conta do Windows.
- Nada é enviado para outros servidores além da própria Steam.

---

## Perguntas frequentes

<details>
<summary><b>Posso abrir a loja diretamente ao clicar em um jogo?</b></summary>

Sim. Em **Configurações → Ao clicar em um jogo**, escolha **Abrir na loja** e clique em **Salvar**.
</details>

<details>
<summary><b>Por que não recebi um aviso de promoção?</b></summary>

O widget avisa quando detecta um novo desconto ao atualizar a lista. Jogos que já estavam em promoção ao abrir o widget não geram aviso. Confira **Avisar sobre novas promoções** nas configurações e o modo **Não incomodar** do Windows.
</details>

<details>
<summary><b>Por que alguns detalhes do jogo não aparecem?</b></summary>

Se a consulta à Steam falhar, clique em **Tentar novamente**. Você também pode usar **Abrir na Steam** para consultar a página do jogo. Alguns jogos não informam todos os requisitos ou o nível de suporte a controle.
</details>

<details>
<summary><b>"Lista de desejos vazia ou privada"</b></summary>

A Steam só mostra a lista de desejos se os **detalhes do jogo** do perfil estiverem públicos. Vá em **Perfil → Editar perfil → Configurações de privacidade → Detalhes do jogo** e escolha **Público**. Depois clique em atualizar no widget.
</details>

<details>
<summary><b>"Perfil não encontrado"</b></summary>

Abra seu perfil na Steam e copie o endereço da página do perfil. Confira se o endereço colado é o do perfil, pois o link da lista de desejos não identifica a conta no widget.
</details>

<details>
<summary><b>Os preços estão em outra moeda</b></summary>

Abra as **Configurações** e ajuste o **País da loja**, por exemplo **Brasil (BR)** para reais.
</details>

<details>
<summary><b>"Sem conexão com a Steam"</b></summary>

Verifique sua internet. Se a Steam estiver fora do ar, o widget tenta de novo na próxima atualização automática, ou clique em atualizar.
</details>

<details>
<summary><b>O widget sumiu da tela</b></summary>

Se o monitor onde ele estava foi desconectado, o widget volta sozinho para a tela principal ao abrir de novo. Se ele estiver minimizado, procure o ícone redondo da Steam.
</details>

---

## 🗑️ Desinstalar

1. Abra as **Configurações** e desligue **Iniciar com o Windows**
2. Feche o widget (clique direito → **Fechar**)
3. Apague o arquivo `.exe` do widget
4. Opcional: apague a pasta `%AppData%\SteamWishlistWidget` para remover suas configurações

---

## 🤝 Quer contribuir?

Veja o [guia para contribuidores](docs/CONTRIBUTING.md): o que aceitamos, como o projeto funciona, como rodar pelo código e como enviar melhorias.

Encontrou um problema ou tem uma ideia? Abra uma [issue](../../issues/new/choose).

Encontrou uma **falha de segurança**? Não abra issue pública: veja a [política de segurança](SECURITY.md).

---

## 📄 Licença

Distribuído sob a [licença MIT](LICENSE): você pode usar, copiar, modificar e distribuir livremente, mantendo o aviso de copyright.

---

## 🙏 Créditos

- Fonte [Exo 2](https://github.com/googlefonts/Exo-2.0), licença SIL Open Font License 1.1
- Fonte [JetBrains Mono](https://github.com/JetBrains/JetBrainsMono), licença SIL Open Font License 1.1
- Dados e imagens da [Steam](https://store.steampowered.com). Este projeto não tem vínculo com a Valve.
