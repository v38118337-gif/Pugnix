# STRIKON — PUGNIX\n\n**Plataforma de bem-estar em primeiro lugar.** Treinamento, boxe e RPG são ferramentas opcionais dentro de uma jornada mais ampla de saúde cotidiana, hábitos sustentáveis, movimento acessível, alimentação educativa, sono, hidratação, recuperação e qualidade de vida. Segurança, autonomia e conformidade vêm antes de desempenho, estética ou engajamento.

Aplicativo multiplataforma de treinamento de boxe com análise corporal por câmera. Nome do produto provisório: **STRIKON**. Repositório: **Pugnix**.

## Estado atual

O núcleo contém contrato de pose, preview de câmera, controle de sessão, pipeline experimental de candidatos Jab/Cross para ambas as mãos e combinações Jab-Cross/Cross-Jab, mapper dos 33 landmarks MediaPipe, adapter e runner concreto condicionado à importação do plugin. A primeira UI também exibe o estado de corpo detectado/não detectado. O runner já usa a API Tasks do homuler v0.16.3 em modo VIDEO/CPU e consome uma textura da câmera. **Ainda não foi compilado nem executado**, pois o pacote nativo, o modelo e o ambiente Unity não estão no repositório/sessão. A primeira tela mobile e um utilitário de criação de cena também foram adicionados. O projeto Unity completo, compilação e builds móveis ainda permanecem pendentes.

**Não conte golpes nem atribua notas técnicas sem inferência real validada.** A heurística atual é experimental e não substitui avaliação de treinador.

## Decisões do produto

- Android e iOS.
- Unity 2022.3 ou superior como requisito mínimo do plugin MediaPipe candidato; versão exata do Editor ainda deve ser fixada no projeto.
- Câmera frontal como fluxo principal; avaliação lateral complementar com reposicionamento do mesmo celular.
- Suporte a ortodoxa, southpaw e switch.
- Processamento local por padrão; sem upload ou persistência de vídeo bruto sem consentimento.
- O celular é a plataforma básica. **Bodyweight-first:** nenhum equipamento, máquina, peso ou acessório é obrigatório para onboarding, avaliação ou treino básico.
- O questionário inicial personaliza toda a jornada; ver Documentation/ONBOARDING_AND_PERSONALIZATION.md.
- Coach por voz com personalidade adaptativa, dois visuais (avatar RPG e referência física aspiracional) e rituais personalizados de início/fim.
- Kinect, luvas, roupas e sensores externos ficam fora do MVP.

## Onboarding e personalização

O questionário adaptativo configura objetivos, adaptações, coach, visualizações, bateria de avaliação e plano de treino. O atleta revisa seu perfil antes dos testes. A referência física é motivacional, não previsão ou promessa corporal. Consulte [Onboarding e personalização](Documentation/ONBOARDING_AND_PERSONALIZATION.md).

## STRIKON LIFE\n\nO produto evoluirá para saúde esportiva e saúde integral, com educação alimentar geral, diário de hábitos, sono, hidratação e recuperação. Prescrição nutricional individualizada e recursos clínicos não fazem parte do MVP. A integração com profissionais ficará para fase posterior, sem dispensar revisão qualificada antes do lançamento. Consulte [STRIKON LIFE — escopo, limites profissionais e arquitetura](Documentation/STRIKON_LIFE.md).\n\n## Integração MediaPipe

A decisão, configuração e validação estão em [Documentação da integração MediaPipe](Documentation/MEDIAPIPE_INTEGRATION.md). Versão pinada: homuler MediaPipeUnityPlugin v0.16.3. Após importar o pacote completo, adicionar o símbolo STRIKON_MEDIAPIPE_PLUGIN, atribuir o modelo no Inspector e conectar os componentes de cena descritos no guia.

## Como continuar o desenvolvimento

1. Leia CLAUDE.md para as regras permanentes do agente.
2. Leia o Plano mestre de implementação.
3. Siga Onboarding e personalização para a experiência inicial.
4. Siga Documentação da integração MediaPipe.
5. No Unity, use STRIKON → Setup Training Scene para gerar a primeira cena de treino; instruções em MOBILE_SCENE_SETUP.md.
6. Use a Matriz de QA para registrar somente testes realmente executados.
7. Siga as regras de privacidade e limites de medição.

## Começar

O projeto está fixado em Unity 6.3 LTS 6000.3.25f1. Consulte Documentation/UNITY_ENVIRONMENT.md para módulos e abertura. A primeira cena pode ser gerada pelo menu STRIKON → Setup Training Scene dentro do Unity; consulte Documentation/MOBILE_SCENE_SETUP.md. O restante das configurações de plataforma e a primeira compilação ainda precisam ser validados. Não presuma que basta abrir a pasta atual no Unity. A compilação iOS exige macOS e Xcode. Android requer Android Build Support e SDK/NDK compatíveis.

## Documentação

- Arquitetura: Documentation/ARCHITECTURE.md
- Roadmap: Documentation/ROADMAP.md
- Decisões: Documentation/DECISIONS.md
- Plano mestre: Documentation/IMPLEMENTATION_MASTERPLAN.md
- Onboarding e personalização: Documentation/ONBOARDING_AND_PERSONALIZATION.md
- Ambiente Unity: Documentation/UNITY_ENVIRONMENT.md
- Setup da primeira cena mobile: Documentation/MOBILE_SCENE_SETUP.md
- Integração MediaPipe: Documentation/MEDIAPIPE_INTEGRATION.md
- Matriz de QA: Documentation/QA_ACCEPTANCE_MATRIX.md
- Privacidade e limites de medição: Documentation/PRIVACY_AND_MEASUREMENT.md
- Continuidade: CONTINUIDADE.md

## Segurança e privacidade

Vídeo deve ser processado localmente por padrão. Não enviar nem armazenar vídeo sem consentimento explícito. Não persistir áudio bruto de conversas por padrão. O aplicativo não substitui supervisão profissional e não deve fazer diagnósticos médicos nem afirmar medições que a câmera não consegue sustentar.

## Cobertura de reconhecimento atual — 29/12/2026
- TrainingSessionController conecta detectores independentes para mão dianteira (Jab) e traseira (Cross), conforme Orthodox/Southpaw.
- PunchRecognitionPipeline identifica sequências candidatas Jab-Cross/Cross-Jab dentro de 1,2 s; são candidatos geométricos, não confirmação de golpe ou impacto.
- Orthodox e Southpaw são selecionados e alternados manualmente; Switch significa alternância manual, não uma terceira base nem detecção automática.
- A heurística usa ângulo 2D de ombro-cotovelo-punho e ciclo de extensão/retorno. Não mede potência, velocidade real do punho, impacto ou qualidade técnica.
- O ajuste de ciclo de vida do runner MediaPipe está no commit 8306ab0fbedc7c59bef169f858bc737a01d1c453; compilação Unity, EditMode e teste físico ainda não foram executados.
