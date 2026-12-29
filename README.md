# STRIKON — PUGNIX

Aplicativo multiplataforma de treinamento de boxe com análise corporal por câmera. Nome do produto provisório: **STRIKON**. Repositório: **Pugnix**.

## Estado atual

O núcleo contém contrato de pose, preview de câmera, controle de sessão, detector temporal experimental, mapper dos 33 landmarks MediaPipe e uma fronteira de integração para o runner nativo. **O MediaPipe ainda não executa inferência real**: falta importar o pacote nativo de release, o modelo e implementar o runner concreto contra a API efetivamente incluída no pacote. O projeto Unity completo, UI e builds móveis também permanecem pendentes.

**Não conte golpes nem atribua notas técnicas sem um provedor de pose real conectado e validado.** A heurística atual é experimental e não substitui avaliação de treinador.

## Decisões do produto

- Android e iOS.
- Unity 2022.3 ou superior como requisito mínimo do plugin MediaPipe candidato; versão exata do Editor ainda deve ser fixada no projeto.
- Câmera frontal como fluxo principal; avaliação lateral complementar com reposicionamento do mesmo celular.
- Suporte a ortodoxa, southpaw e switch.
- Processamento local por padrão; sem upload ou persistência de vídeo bruto sem consentimento.
- O celular é a plataforma básica. Kinect, luvas, roupas e sensores externos ficam fora do MVP.

## Integração MediaPipe

A decisão técnica e os passos para importar o pacote estão em [Documentação da integração MediaPipe](Documentation/MEDIAPIPE_INTEGRATION.md). Versão candidata fixada para avaliação: homuler MediaPipeUnityPlugin v0.16.3. Não é suficiente adicionar o repositório-fonte ao manifest: o pacote de release contém bibliotecas nativas e recursos necessários.

## Como continuar o desenvolvimento

1. Leia [CLAUDE.md](CLAUDE.md) para as regras permanentes do agente.
2. Leia o [Plano mestre de implementação](Documentation/IMPLEMENTATION_MASTERPLAN.md).
3. Siga [Documentação da integração MediaPipe](Documentation/MEDIAPIPE_INTEGRATION.md).
4. Use a [Matriz de QA](Documentation/QA_ACCEPTANCE_MATRIX.md) para registrar somente testes realmente executados.
5. Siga as regras de [privacidade e limites de medição](Documentation/PRIVACY_AND_MEASUREMENT.md).

## Começar

O repositório ainda precisa ser consolidado como um projeto Unity completo. Não presuma que basta abrir a pasta atual no Unity. A compilação iOS exige macOS e Xcode. Android requer Android Build Support e SDK/NDK compatíveis.

## Documentação

- [Arquitetura](Documentation/ARCHITECTURE.md)
- [Roadmap](Documentation/ROADMAP.md)
- [Decisões](Documentation/DECISIONS.md)
- [Plano mestre](Documentation/IMPLEMENTATION_MASTERPLAN.md)
- [Integração MediaPipe](Documentation/MEDIAPIPE_INTEGRATION.md)
- [Matriz de QA](Documentation/QA_ACCEPTANCE_MATRIX.md)
- [Privacidade e limites de medição](Documentation/PRIVACY_AND_MEASUREMENT.md)
- [Continuidade](CONTINUIDADE.md)

## Segurança e privacidade

Vídeo deve ser processado localmente por padrão. Não enviar nem armazenar vídeo sem consentimento explícito. O aplicativo não substitui supervisão profissional e não deve fazer diagnósticos médicos nem afirmar medições que a câmera não consegue sustentar.
