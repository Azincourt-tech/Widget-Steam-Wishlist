# Core

Siga o [guia da raiz](../../AGENTS.md) e as [regras técnicas do Core](CLAUDE.md). Mantenha o projeto net10.0 independente da interface.

- ViewModels recebem abstrações pelo construtor. Serviços de plataforma ficam atrás de interfaces. Preserve a exceção existente do WindowsDataProtector.
- Centralize URLs em SteamEndpoints, valide entradas e separe parsing da rede. Preserve HTTPS, hosts confiáveis, proteção contra DTD e cancelamento de chamadas.
- Para configurações, confira Normalize, carregamento, prévia, cancelamento, cópia e persistência. Preserve migração e gravação atômica. Evite efeitos colaterais durante a inicialização.
- Mudou um contrato? Confira implementação real, demonstração, fakes e testes antes da integração.
