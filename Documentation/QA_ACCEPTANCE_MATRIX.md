# STRIKON Mobile — QA e critérios de aceitação

Marque PASS somente após executar e registrar ambiente, versão e evidência. Use BLOCKED quando faltar ambiente/dispositivo; nunca converta bloqueio em aprovação.

| Área | Cenário | Critério | Estado |
|---|---|---|---|
| Projeto | Abrir Unity limpo | Unity 6.3 LTS 6000.3.25f1 importa sem erros | NOT RUN |
| Cena | STRIKON → Setup Training Scene | Cena salva e adicionada ao Build Settings | NOT RUN |
| UI | Base | Ortodoxa/southpaw selecionáveis; alternância explícita | NOT RUN |
| UI | Sessão | Start/stop, timer e status atualizam | NOT RUN |
| UI | Reconhecimento | Contadores Jab/Cross/combinações e status de candidato atualizam | NOT RUN |
| UI | Preview | Textura da câmera exibida sem bloquear controles | NOT RUN |
| Android | Build ARM64 | APK/AAB compila; MediaPipe release atual requer ARM64 | NOT RUN |
| Android | 32-bit ARM | Não prometer suporte armeabi-v7a com pacote prebuilt atual | BLOCKED |
| iOS | Gerar Xcode | Exportação e build documentados | NOT RUN |
| Câmera | Permissão concedida | Preview inicia/encerra | NOT RUN |
| Câmera | Permissão negada | Explica e oferece retry | NOT RUN |
| Câmera | Background/resume | Libera e recupera recursos | NOT RUN |
| Câmera | Rotação | Preview e landmarks alinhados nos quatro ângulos | NOT RUN |
| Câmera | Frontal | Câmera frontal preferida; espelhamento só visual | NOT RUN |
| Câmera | Transformação MediaPipe | ImageTransformationOptions corresponde ao preview | NOT RUN |
| Espelhamento | Preview espelhado | Anatomia esquerda/direita invariável | NOT RUN |
| MediaPipe | Importação | Pacote v0.16.3 e bibliotecas verificadas | BLOCKED |
| MediaPipe | Assembly | STRIKON_MEDIAPIPE_PLUGIN compila com Mediapipe.Runtime | BLOCKED |
| MediaPipe | Sample Pose Landmarker | Sample oficial executa no Editor e Android | NOT RUN |
| MediaPipe | Runner | 33 landmarks reais alimentam IPoseSource | NOT RUN |
| MediaPipe | Modelo | Modelo Lite/Full carrega sem rede | NOT RUN |
| Pose | Corpo inteiro | Inferência real e confiança | NOT RUN |
| Pose | Corpo fora do quadro | UI informa que não detectou o corpo | NOT RUN |
| Pose | Tracking interrompido | Estado de pose é limpo sem manter falso positivo | NOT RUN |
| Pose | Oclusão | Métricas inconclusivas | NOT RUN |
| Mapper | Índices anatômicos | Ombros, cotovelos, punhos e quadris corretos | NOT RUN |
| Mapper | Confiança | Visibility/presence mapeados conservadoramente | NOT RUN |
| Base | Orthodox | Jab lead é mão esquerda | NOT RUN |
| Base | Southpaw | Jab lead é mão direita | NOT RUN |
| Base | Switch | Troca papel, não anatomia | NOT RUN |
| Jab | Extensão/retorno | Um movimento gera no máximo um evento | NOT RUN |
| Cross | Mão traseira | Candidato separado conforme base ativa | NOT RUN |
| Combinações | Jab-Cross/Cross-Jab | Dois candidatos alternados em até 1,2 s; sem inferir impacto | NOT RUN |
| Jab | Jitter/duplicatas | Não gera golpes falsos repetidos | NOT RUN |
| Jab | Mão fora do quadro | Não atribui golpe errado | NOT RUN |
| Treino | Sequências | No máximo um cue ativo | NOT RUN |
| Treino | Stop/restart | Provedor e câmera encerram sem recursos presos | NOT RUN |
| UX | Feedback | Não cobre atleta/alvo/preview | NOT RUN |
| Avaliação | Poucas amostras | Dados insuficientes, sem superestimar | NOT RUN |
| Avaliação | Lateral | Solicita reposicionamento e recalibração | NOT RUN |
| Relatório | Não mensurável | Não inventa massa/força/diagnóstico | NOT RUN |
| Histórico | Offline | Perfil e sessões acessíveis | NOT RUN |
| Histórico | Migração | Sem perda silenciosa | NOT RUN |
| Privacidade | Sessão padrão | Vídeo não enviado/persistido | NOT RUN |
| Desempenho | Sessão prolongada | FPS/latência/memória/temperatura registrados | NOT RUN |

## Testes automatizados escritos

- `PunchMotionDetectorTests.cs`: ciclo extensão/retorno, baixa confiança, timestamps duplicados/fora de ordem, gap longo e ausência de retorno. Todos NOT RUN.
- `PunchRecognitionPipelineTests.cs`: mapeamento lead/rear em orthodox/southpaw, Jab-Cross, Cross-Jab e rejeição de intervalo excessivo. Todos NOT RUN.
- `MediaPipePoseMapperTests.cs`: mapeamento anatômico, timestamp em milissegundos, confidence, landmarks ausentes, coordenadas não finitas, clamp e preservação de lateralidade. Todos NOT RUN.
- `BoxingStanceRulesTests.cs`: mão dianteira/traseira em orthodox/southpaw, alternância e base não configurada. Todos NOT RUN.

## Evidência mínima

- Data/hora e commit SHA.
- Unity Editor e pacote/modelo.
- Dispositivo, SO e arquitetura.
- Comando executado e resultado completo.
- Logs ou captura sem dados pessoais.
- Limitações observadas.
