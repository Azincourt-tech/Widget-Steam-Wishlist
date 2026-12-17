<div align="center">

<img src="docs/icon.png" alt="Ícone do Steam Wishlist Widget" width="96" />

# 🎮 Steam Wishlist Widget

**Sua lista de desejos da Steam na área de trabalho do Windows, com as promoções sempre no topo.**

![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?logo=windows&logoColor=white)
![Steam](https://img.shields.io/badge/Steam-lista%20de%20desejos-171A21?logo=steam&logoColor=white)
![Grátis](https://img.shields.io/badge/pre%C3%A7o-gr%C3%A1tis-30D158)
![Licença MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-blue)

<img src="docs/widget-dark.png" alt="Widget no tema escuro" width="340" />
&nbsp;&nbsp;
<img src="docs/widget-light.png" alt="Widget no tema claro" width="340" />

[**⬇️ Baixar a versão mais recente**](../../releases/latest)

</div>

---

## ✨ Recursos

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
| 🔒 **Sem login** | Não pede senha nem conta; só o link do seu perfil |

---

<details>
<summary><b>Ver os três temas inspirados em jogos</b></summary>

| Cyberpunk 2077 | Baldur’s Gate 3 | GTA VI |
|---|---|---|
| ![Cyberpunk 2077](docs/widget-cyberpunk.png) | ![Baldur’s Gate 3](docs/widget-baldurs-gate.png) | ![GTA VI](docs/widget-gta-vi.png) |

</details>

## 📥 Instalação

1. Baixe o arquivo `SteamWishlistWidget-v<versão>-win-x64.exe` na página de [**Releases**](../../releases/latest)
2. Coloque o arquivo numa pasta fixa, por exemplo `C:\Apps\SteamWishlistWidget`
3. Abra com dois cliques

Não precisa instalar mais nada.

> **O Windows mostrou "O Windows protegeu o computador"?**
> Isso acontece com programas que não têm assinatura digital paga. Clique em **Mais informações → Executar assim mesmo**.

---

## 🚀 Primeiro uso

1. Deixe sua lista de desejos **pública** na Steam:
   **Perfil → Editar perfil → Configurações de privacidade → Detalhes do jogo → Público**
2. Abra o widget e cole o link do seu perfil:
   - `https://steamcommunity.com/id/seunome`
   - ou `https://steamcommunity.com/profiles/76561190000000001`

   (os links acima são só exemplos; use o do seu perfil)
3. Clique em **Conectar**

### Como usar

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

<details>
<summary><b>Ver a janela de detalhes em modo demonstração</b></summary>

<img src="docs/game-details.png" alt="Galeria, compatibilidade e preço de um jogo com dados de demonstração" width="420" />

</details>

---

## ⚙️ Configurações

<img src="docs/settings.png" alt="Tela de configurações" width="360" align="right" />

Abra **Mais ações (⋯) → Configurações** ou clique com o botão direito e escolha **Configurações**.

| Opção | Valores |
|---|---|
| **Tema** | Escuro, Claro, Vidro, Cyberpunk 2077, Baldur’s Gate 3 e GTA VI |
| **Ao clicar em um jogo** | Ver detalhes (padrão) ou Abrir na loja |
| **Perfil Steam** | Link do perfil ou SteamID64 |
| **Idioma** | Português, English, Español |
| **País da loja** | Selecione o país pelo nome ou sigla |
| **Jogos visíveis** | 3, 5, 8, 10 ou 15 antes da rolagem |
| **Atualizar a cada** | 15 min, 30 min, 1 h, 3 h |
| **Só promoções** | Esconde os jogos sem desconto |
| **Iniciar com o Windows** | Liga ou desliga |
| **Avisar quando um jogo entrar em promoção** | Liga ou desliga (vem ligado) |

O tema muda na hora enquanto você escolhe; **Cancelar** volta ao anterior.

O aviso de promoção vem na próxima atualização da lista depois que o desconto começa. Jogos que já estavam em promoção quando o widget abriu não geram aviso. As notificações respeitam o **Não incomodar** do Windows.

<br clear="right" />

---

## 🔒 Privacidade

- O widget **não pede login nem senha**. Ele só lê informações públicas do seu perfil na Steam.
- Seu perfil fica salvo **criptografado** no seu computador e só pode ser lido pela sua conta do Windows.
- Nada é enviado para outros servidores além da própria Steam.

---

## ❓ Problemas comuns

<details>
<summary><b>"Lista de desejos vazia ou privada"</b></summary>

A Steam só mostra a lista de desejos se os **detalhes do jogo** do perfil estiverem públicos. Vá em **Perfil → Editar perfil → Configurações de privacidade → Detalhes do jogo** e escolha **Público**. Depois clique em atualizar no widget.
</details>

<details>
<summary><b>"Perfil não encontrado"</b></summary>

Confira o link. Ele deve ser do tipo `steamcommunity.com/id/seunome` ou `steamcommunity.com/profiles/76561190000000001` (exemplo). Você encontra o seu abrindo seu perfil na Steam e copiando o endereço.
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
