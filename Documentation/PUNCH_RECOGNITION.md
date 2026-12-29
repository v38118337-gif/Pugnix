# Reconhecimento experimental de golpes — STRIKON

## Estado

- Implementação: disponível no núcleo C#.
- Pipeline: dois detectores independentes para os lados anatômicos, classificados pelo papel lead/rear da base selecionada.
- Combinações: pares consecutivos de candidatos alternados Jab-Cross ou Cross-Jab dentro de uma janela padrão de 1,2 s.
- Validação Unity EditMode/PlayMode, MediaPipe real e aparelho físico: NOT RUN.
- Não usar os contadores como estatísticas esportivas validadas até concluir a validação.

## Fluxo

1. MediaPipe deve fornecer landmarks anatômicos esquerdo/direito e timestamps monotônicos.
2. PunchMotionDetector avalia confiança mínima (0,70), ângulo 2D ombro-cotovelo-punho e ciclo extensão/retorno.
3. PunchRecognitionPipeline atribui o evento ao papel da mão na base ativa:
   - Orthodox: esquerda lead/Jab candidate; direita rear/Cross candidate.
   - Southpaw: direita lead/Jab candidate; esquerda rear/Cross candidate.
4. PunchCombinationTracker identifica dois candidatos consecutivos de mãos opostas dentro de 1,2 s.

## Parâmetros atuais do detector

| Parâmetro | Padrão |
|---|---:|
| Confiança mínima | 0,70 |
| Ângulo de extensão | 155° |
| Ângulo de retorno | 125° |
| Duração mínima do ciclo | 0,08 s |
| Gap máximo entre frames | 0,20 s |
| Cooldown por mão | 0,35 s |
| Janela de combinação | 1,20 s |

São parâmetros experimentais iniciais, não resultados de calibração biomecânica. Devem ser ajustados com sequências anotadas e avaliados por precisão, recall e taxa de falsos positivos, incluindo diferentes distâncias, alturas de câmera, oclusões e biotipos.

## O que o sistema ainda não reconhece

A classificação Jab/Cross decorre do papel da mão (dianteira/traseira), não da trajetória completa do punho. O sistema ainda não distingue com confiabilidade direto, gancho, uppercut, golpe curto, finta, bloqueio ou movimento sem intenção de golpear. Um ciclo de extensão e retorno pode ocorrer sem golpe.

As combinações são apenas pares temporais de candidatos; não comprovam que houve contato, sequência intencional ou execução correta.

A câmera RGB monocular não fornece diretamente força, potência, impacto, massa, velocidade real do punho em 3D ou qualidade técnica validada. Não exibir essas grandezas como medições.

## Critérios mínimos antes de promoção a funcionalidade validada

- Executar todos os testes EditMode no Unity fixado em Documentation/UNITY_ENVIRONMENT.md.
- Validar os 33 landmarks MediaPipe reais e a invariância esquerda/direita com preview frontal espelhado.
- Criar conjunto de vídeos/poses anotadas com consentimento e processamento local.
- Medir precisão, recall, falsos positivos por minuto e latência em aparelho físico.
- Testar Orthodox, Southpaw, troca de base, mão fora do quadro, oclusão, câmera rotacionada, baixa luz, perda de tracking e pausas.
- Só então calibrar parâmetros e decidir se o classificador precisa de trajetória do punho, ombro/quadril, rotação de tronco e contexto temporal.

## Privacidade

O processamento deve permanecer local por padrão. Vídeo bruto não deve ser enviado ou persistido sem consentimento explícito. Logs e fixtures de QA não devem conter imagens identificáveis sem necessidade e consentimento.


## Interface
O HUD exibe contadores separados de Jab, Cross e combinações. O status usa explicitamente o termo candidato e informa que a heurística não confirma impacto ou técnica. A renderização e legibilidade ainda precisam de teste em aparelho.
