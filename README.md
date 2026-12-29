# STRIKON — PUGNIX

Aplicativo multiplataforma de treinamento de boxe com treinador 3D e análise corporal por câmera. Nome do produto provisório: **STRIKON**. Repositório: **Pugnix**.

## Estado atual

Este repositório contém a fundação inicial do MVP: contratos de pose, preview de câmera, controle de sessão e um detector temporal experimental de movimento de golpe com testes de regressão. A integração real de pose, o aplicativo Unity completo, a interface funcional, o treinador 3D e builds móveis ainda precisam ser implementados e validados.

**Não conte golpes nem atribua notas técnicas sem um provedor de pose real conectado e validado.** A heurística atual é experimental e não substitui avaliação de treinador.

## Decisões do produto

- Android e iOS.
- Unity 6 LTS / C# (a versão exata deve ser fixada após verificação do ambiente).
- Câmera frontal como fluxo principal; avaliação lateral complementar com reposicionamento do mesmo celular.
- Suporte a ortodoxa, southpaw e switch.
- Processamento local por padrão; sem upload ou persistência de vídeo bruto sem consentimento.
- O celular é a plataforma básica. Kinect, luvas, roupas e sensores externos ficam fora do MVP.

## Como continuar o desenvolvimento

1. Leia [CLAUDE.md](CLAUDE.md) para as regras permanentes do agente.
2. Leia o [Plano mestre de implementação](Documentation/IMPLEMENTATION_MASTERPLAN.md).
3. Copie o [Prompt mestre para Claude Code](Documentation/CLAUDE_CODE_EXECUTION_PROMPT.md) para executar o trabalho de ponta a ponta.
4. Use a [Matriz de QA](Documentation/QA_ACCEPTANCE_MATRIX.md) para registrar somente testes realmente executados.
5. Siga as regras de [privacidade e limites de medição](Documentation/PRIVACY_AND_MEASUREMENT.md).

## Começar

O repositório ainda precisa ser consolidado como um projeto Unity completo. Não presuma que basta abrir a pasta atual no Unity. Consulte a documentação e registre a versão exata do Editor, pacotes, cenas e configurações após a auditoria.

A compilação iOS exige macOS e Xcode. Android requer Android Build Support e SDK/NDK compatíveis.

## Documentação

- [Arquitetura](Documentation/ARCHITECTURE.md)
- [Roadmap](Documentation/ROADMAP.md)
- [Decisões](Documentation/DECISIONS.md)
- [Plano mestre](Documentation/IMPLEMENTATION_MASTERPLAN.md)
- [Prompt de execução Claude Code](Documentation/CLAUDE_CODE_EXECUTION_PROMPT.md)
- [Matriz de QA](Documentation/QA_ACCEPTANCE_MATRIX.md)
- [Privacidade e limites de medição](Documentation/PRIVACY_AND_MEASUREMENT.md)

## Segurança e privacidade

Vídeo deve ser processado localmente por padrão. Não enviar nem armazenar vídeo sem consentimento explícito. O aplicativo não substitui supervisão profissional e não deve fazer diagnósticos médicos nem afirmar medições que a câmera não consegue sustentar.


## Continuidade entre sessões

O arquivo [CONTINUIDADE.md](CONTINUIDADE.md) é obrigatório para retomar o desenvolvimento após desligamento do computador, travamento do agente ou expiração da sessão. O Claude Code deve lê-lo no início e atualizá-lo durante o trabalho e antes de parar. Ele registra estado, branch, commit, testes, bloqueios e próxima ação. Commits frequentes continuam obrigatórios: o arquivo não recupera alterações locais que nunca foram salvas.


## Última evolução do núcleo
Foi adicionado um detector temporal experimental que exige extensão e retorno do cotovelo, confiança mínima, timestamps válidos, continuidade de frames e cooldown. Ele substitui a heurística antiga no controlador de sessão. Ainda não é uma experiência testável ponta a ponta: falta conectar inferência real de pose, criar cenas e interface, e compilar/validar no aparelho.
