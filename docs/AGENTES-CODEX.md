# Agentes do Codex no widget

O [agente principal](../AGENTS.md) define o escopo, distribui o trabalho e integra as entregas. Cada perfil está em [um TOML do projeto](../.codex/agents). A distribuição segue a do Finance-Dev.

| Perfil | Modelo | Esforço | Responsabilidade | Revisão |
|---|---|---|---|---|
| [scout](../.codex/agents/scout.toml) | gpt-6-luna | high | Mapear usos, dependências e mudanças mecânicas | reviewer |
| [developer](../.codex/agents/developer.toml) | gpt-6.1-terra | high | Implementações locais, fakes, testes e documentação | reviewer |
| [architect](../.codex/agents/architect.toml) | gpt-6.2-sol | high | Contratos, operações assíncronas, segurança e integração Steam | auditor |
| [designer](../.codex/agents/designer.toml) | gpt-6.3-astra | xhigh | Janelas Avalonia, temas, interação e acessibilidade | auditor |
| [reviewer](../.codex/agents/reviewer.toml) | gpt-6.1-terra | high | Conferência independente de alterações comuns | Principal integra |
| [auditor](../.codex/agents/auditor.toml) | gpt-6.2-sol | high | Revisão de arquitetura, privacidade e fidelidade visual | Principal integra |

## Como distribuir

1. Identifique o resultado esperado e escolha só os perfis necessários. Uma pergunta direta pode ser respondida pelo principal. Para alterações delegadas, envie objetivo, contexto, arquivos permitidos, exclusões, dependências e critérios de aceite.
2. Defina um responsável por arquivo. Antes de trabalhar em paralelo, combine contratos compartilhados. Separe alterações no mesmo arquivo em etapas e coordene builds e execuções com mutex para evitar concorrência.
3. Cada autor devolve arquivos alterados, justificativa, comandos e resultados, itens não verificados e riscos. O principal entrega ao revisor o pedido original, o relatório e o escopo exato do diff. Para mudanças integradas, confira também as fronteiras entre áreas.
4. A revisão indica **APROVADO** ou **REPROVADO**, separa bloqueios de sugestões e dá evidências. O autor corrige bloqueios e o revisor reavalia. O principal verifica o conjunto e comunica o resultado ao usuário.
5. Quando um perfil ou modelo não estiver disponível, use um agente permitido com as mesmas responsabilidades ou execute diretamente. Identifique qualquer revisão feita pelo próprio principal. Não declare que houve revisão independente sem uma segunda análise real.

Os perfis herdam as permissões da sessão. A regra de não editar para os revisores é uma instrução de trabalho. A disponibilidade de delegação depende da sessão. Consulte a [documentação de subagentes](https://developers.openai.com/codex/multi-agent).

## Exemplo para a janela de detalhes

- O scout localiza o clique em um jogo, os diálogos e a leitura dos dados da loja. O architect define o contrato no Core, incluindo ausência de dados, falhas e cancelamento.
- Com o contrato definido, o designer implementa a janela e as abas no app. Em paralelo, o developer prepara dados de demonstração, fakes e testes. O principal reserva para si a integração em arquivos compartilhados, como `App.axaml.cs`.
- O reviewer verifica testes e dados. O auditor confere contratos, origens das imagens, acionamento por teclado, temas e estados da janela. O principal valida o fluxo completo em demonstração.

## Design

Designer e auditor usam o [DESIGN.md](../DESIGN.md) como referência visual comum. As propostas futuras estão identificadas separadamente.

Consulte as [regras do aplicativo](../src/SteamWishlistWidget/AGENTS.md) e as skills disponíveis conforme a tarefa. Use `emil-design-eng` para interações e acabamento, `apple-design` para tipografia e materiais, `gestures` para arrasto e `break-ui` para casos extremos. Ao tratar movimento, considere `animate`, `review-animations` e `animation-performance`. Adapte as recomendações ao Avalonia e preserve as escolhas aprovadas. Não instale bibliotecas ou skills por sugestão automática.
