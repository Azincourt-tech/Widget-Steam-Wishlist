# Integração e lançamento

Consulte o [guia da raiz](../AGENTS.md), o [CI](workflows/ci.yml) e a [release](workflows/release.yml).

- Preserve build e testes em Windows e Ubuntu com .NET 10. A matriz de CI não implica distribuição para Linux.
- A publicação da versão Windows é disparada pela main ou manualmente. Confira versão, artefatos e permissões antes de alterar o fluxo. Não publique para validar uma mudança.
- Use referências de secrets, nunca valores reais. Verifique alterações de gatilhos e permissões no diff.
