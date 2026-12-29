# Integração MediaPipe — STRIKON

## Decisão técnica

Usar o **MediaPipeUnityPlugin v0.16.3** como integração Unity, isolado atrás de `IMediaPipePoseRunner`. A documentação oficial do plugin declara Unity 2022.3 ou superior, MediaPipe 0.10.22 e suporte a Pose Landmarker em Android e iOS.

- Repositório: https://github.com/homuler/MediaPipeUnityPlugin
- Release pin: https://github.com/homuler/MediaPipeUnityPlugin/releases/tag/v0.16.3
- O README do plugin declara licença MIT para o projeto, mas também informa que alguns arquivos de terceiros têm outras licenças. Verificar os avisos de terceiros e a licença do modelo antes da distribuição.
- Não adicionar o repositório-fonte como dependência UPM simples: o código-fonte não inclui todas as bibliotecas nativas e modelos.
- Para dispositivos, baixar `MediaPipeUnityPlugin-all.zip` ou `MediaPipeUnityPlugin-all-stripped.zip`; o README recomenda o pacote completo para testar as cenas em dispositivos.
- O sample oficial deve ser executado antes de qualquer build de produção.
- Android precisa incluir `libstdc++_shared.so` no APK (o README do plugin alerta para `DllNotFoundException` caso falte).
- O plugin requer NDK >= 23 para o procedimento documentado de inclusão da biblioteca compartilhada.
- O pacote Android prebuilt v0.16.3 consultado contém binários ARM64; não assumir compatibilidade com aparelhos Android somente 32-bit (armeabi-v7a). O MVP Android deve usar ARM64.
- GPU não é suportada em Windows/macOS segundo a tabela do plugin. O STRIKON começa em CPU para reduzir variáveis e medir desempenho real no Android.

## Código já publicado no STRIKON

- `Assets/STRIKON/Runtime/MediaPipePoseMapper.cs`: mapeia os 33 landmarks MediaPipe para o schema anatômico interno.
- `Assets/STRIKON/Runtime/MediaPipePoseSource.cs`: adapter de resultados para `IPoseSource`.
- `Assets/STRIKON/MediaPipe/MediaPipePoseRunner.cs`: runner concreto para a API Tasks do plugin v0.16.3. Usa `PoseLandmarker` em modo VIDEO, CPU, `TextureFrame.ReadTextureOnCPU`, `TryDetectForVideo` e os 33 landmarks normalizados. Limita a inferência a 15 FPS por padrão, configurável no Inspector.
- `Assets/STRIKON/MediaPipe/MediaPipePoseSourceInstaller.cs`: conecta o runner ao controlador de sessão.
- `Assets/STRIKON/MediaPipe/STRIKON.MediaPipe.asmdef`: mantém a referência ao assembly `Mediapipe.Runtime` isolada e condicionada ao símbolo `STRIKON_MEDIAPIPE_PLUGIN`.

O runner fica em uma assembly separada. Sem o símbolo `STRIKON_MEDIAPIPE_PLUGIN`, o núcleo STRIKON não depende do pacote MediaPipe. Depois de importar o pacote, adicionar esse símbolo em **Project Settings → Player → Scripting Define Symbols** para cada plataforma que será compilada.

## Configuração após importar o pacote

1. Criar/abrir o projeto em Unity 2022.3+.
2. Baixar e importar o release completo v0.16.3; conferir bibliotecas nativas e avisos de licença.
3. Adicionar `STRIKON_MEDIAPIPE_PLUGIN` em Scripting Define Symbols.
4. Colocar o modelo oficial `pose_landmarker_lite.bytes` ou `pose_landmarker_full.bytes` em `Assets` e atribuí-lo ao campo **Model Asset** de `MediaPipePoseRunner`. Para a primeira execução mobile, começar com o modelo Lite em CPU e comparar Full após medir desempenho.
5. Adicionar `MediaPipePoseRunner` a um GameObject e atribuir o modelo no Inspector.
6. Adicionar `MediaPipePoseSourceInstaller` à cena e atribuir `TrainingSessionController` e `MediaPipePoseRunner`.
7. Executar primeiro a cena sample oficial Pose Landmarker em CPU; depois testar o runner STRIKON em Android.
8. Verificar `libstdc++_shared.so`, ARM64, permissões, rotação, orientação, espelhamento, liberação de recursos e estabilidade térmica.

## Mapeamento anatômico

MediaPipe Pose usa 33 landmarks. O mapper usa a ordem oficial 0–32 e preserva a identidade anatômica esquerda/direita. O schema STRIKON mantém os oito ordinais originais no início para não quebrar o detector existente e acrescenta os 25 pontos restantes.

| STRIKON | Índice MediaPipe |
|---|---:|
| LeftShoulder / RightShoulder | 11 / 12 |
| LeftElbow / RightElbow | 13 / 14 |
| LeftWrist / RightWrist | 15 / 16 |
| LeftHip / RightHip | 23 / 24 |
| Nose | 0 |
| LeftKnee / RightKnee | 25 / 26 |
| LeftAnkle / RightAnkle | 27 / 28 |
| LeftHeel / RightHeel | 29 / 30 |
| LeftFootIndex / RightFootIndex | 31 / 32 |

Os demais pontos de face e mão também são preservados. A coordenada X/Y é mantida normalizada; Z é preservada apenas no sample intermediário, pois o detector atual é 2D. Não espelhar coordenadas na camada anatômica. Espelhamento é apenas apresentação do preview.

A confiança do ponto é o menor valor disponível entre visibility e presence. Se ambos estiverem ausentes, confiança zero. O runner consome o primeiro corpo detectado (configuração numPoses=1).

## Limitações ainda não validadas

- O runner usa leitura CPU da textura e inferência síncrona; pode causar queda de FPS ou aquecimento. O limite padrão de 15 inferências/s é apenas um controle inicial, não um benchmark.
- O runner agora usa o helper oficial `ImageTransformationOptions.Build` do plugin com a orientação e o espelhamento vertical reportados pela câmera e com o indicador de câmera frontal. Aplica flips na textura e rotação em `ImageProcessingOptions`, seguindo o tutorial oficial. Ainda precisa validação física em Android/iOS; não considerar a transformação calibrada até comparar landmarks com o preview.
- O modelo deve estar atribuído no Inspector. O arquivo do modelo não foi copiado para o repositório.
- O projeto atual ainda não contém o pacote prebuilt, o modelo nem os binários nativos.
- Não há confirmação de compilação Unity ou execução em aparelho nesta sessão.

## Privacidade

Frames são processados localmente em memória. Não persistir nem enviar vídeo ou landmarks para rede. O runner não grava vídeo. Recursos nativos, textura e cronômetro são liberados ao parar a sessão. Os eventos de pose são emitidos na thread principal do Unity.

## Validação pendente

- EditMode tests do mapper: escritos, NOT RUN.
- Preview: seleciona câmera frontal quando disponível e aplica rotação/espelhamento apenas à apresentação; teste de alinhamento com landmarks ainda NOT RUN.
- Compilação da assembly `STRIKON.MediaPipe`: BLOCKED até importar o pacote e definir o símbolo.
- Sample Pose Landmarker oficial: NOT RUN.
- Android build e teste em aparelho: NOT RUN.
- iOS/Xcode: NOT RUN; requer macOS/Xcode.


## Atualização de ciclo de vida — 29/12/2026
- Falha durante `Start` agora redefine `running` e `processingRoutine` antes de liberar recursos, evitando que `IsRunning` permaneça verdadeiro após inicialização incompleta.
- `Stop` em sessão ativa emite resultado nulo antes de liberar o landmarker/textura, permitindo invalidar o último frame no consumidor.
- Commit: `8306ab0fbedc7c59bef169f858bc737a01d1c453`.
- Ainda não validado por compilação Unity, EditMode ou dispositivo; a integração depende da importação do MediaPipeUnityPlugin v0.16.3 e do modelo Pose Landmarker.


## Escopo funcional atual — 29/12/2026
- O `TrainingSessionController` ainda conecta apenas a mão líder ao `PunchMotionDetector`; o resultado atual é um candidato de jab.
- O detector aceita ambas as mãos, mas a mão traseira/cross e combinações ainda não foram conectadas ao fluxo de sessão.
- Orthodox/Southpaw são selecionados e alternados manualmente; não há detecção automática de stance.
- O próximo marco de reconhecimento deve adicionar lead/rear independentes e um rastreador de combinações, mantendo a saída como candidato até validação com dados reais.
