# Integração MediaPipe — STRIKON

## Decisão técnica

Usar o **MediaPipeUnityPlugin v0.16.3** como candidato de integração Unity, isolado atrás de `IMediaPipePoseRunner`. A página de releases consultada em 2026-12-29 identifica v0.16.3 como release mais recente disponível na consulta. O README do projeto declara Unity 2022.3 ou superior, MediaPipe 0.10.22 e suporte a Pose Landmarker em Android e iOS.

- Repositório: https://github.com/homuler/MediaPipeUnityPlugin
- Release pin inicial: https://github.com/homuler/MediaPipeUnityPlugin/releases/tag/v0.16.3
- Licença declarada pelo projeto: MIT (confirmar também avisos/licenças dos artefatos e modelos distribuídos no pacote antes da distribuição).
- Não adicionar dependência Git URL ao manifest: o repositório fonte não inclui as bibliotecas nativas e modelos necessários.
- Para dispositivos, usar o pacote de release `MediaPipeUnityPlugin-all.zip` ou `MediaPipeUnityPlugin-all-stripped.zip`, não apenas clonar o código-fonte.
- O sample oficial deve ser executado antes de conectar o plugin ao app.
- A documentação do plugin alerta que Android precisa incluir `libstdc++_shared.so` no APK.
- Verificar o conteúdo do release escolhido para iOS. Releases anteriores registraram framework iOS ausente no unitypackage; preferir o pacote completo/tarball e inspecionar os binários antes de assumir suporte.
- GPU não é suportada em Windows/macOS segundo a tabela do plugin. O desenvolvimento deve começar em CPU e medir latência/temperatura no aparelho Android real.

## Arquitetura adicionada

`CameraPreviewController` fornece a `WebCamTexture`.
Um runner concreto do plugin implementará `IMediaPipePoseRunner` e retornará os 33 landmarks.
`MediaPipePoseSource` converte os resultados em `PoseFrame` e implementa `IManagedPoseSource`.
`MediaPipePoseMapper` converte os índices anatômicos do MediaPipe para o esquema estável do STRIKON.
`TrainingSessionController` inicia e encerra provedores gerenciados junto com a sessão.

O núcleo não importa namespaces do MediaPipe. Isso permite trocar a biblioteca ou implementar outra fonte de pose sem alterar o detector e a camada de treino.

## Mapeamento

MediaPipe Pose usa 33 landmarks. O mapper usa a ordem oficial 0–32 e preserva a identidade anatômica esquerda/direita. O esquema STRIKON mantém os oito ordinais originais no início para não quebrar o detector existente e acrescenta os 25 pontos restantes.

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

Os demais pontos de face e mão também são preservados pelo mapper. A coordenada X/Y é mantida normalizada; Z não é usada pelo detector 2D atual. Não espelhar coordenadas na camada anatômica. Espelhamento é apenas apresentação do preview.

A confiança do ponto é o menor valor disponível entre visibility e presence. Se o tipo de resultado não expuser nenhum dos dois, o ponto recebe confiança zero até que o runner implemente uma política explícita e documentada. Não inventar confiança a partir de coordenadas.

## Próxima etapa bloqueada pelo pacote nativo

O repositório atual não contém o projeto Unity completo, o pacote MediaPipe, os modelos, nem os binários nativos. Portanto esta entrega prepara e testa a fronteira e o mapeamento, mas **não é ainda inferência MediaPipe em execução**. Para finalizar o runner concreto:

1. Criar/abrir o projeto em Unity 2022.3+.
2. Baixar o release v0.16.3 completo do repositório oficial e verificar checksums/conteúdo/licenças.
3. Importar o pacote e executar o sample Pose Landmarker em CPU no Editor e em Android.
4. Inspecionar a assinatura exata da API Tasks incluída no pacote e implementar `IMediaPipePoseRunner` com `RunningMode.VIDEO`, timestamp monotônico e descarte de frames antigos.
5. Colocar o modelo licenciado em StreamingAssets e validar o carregamento em dispositivo.
6. Verificar `libstdc++_shared.so`, ARM64, permissões, orientação, rotação e espelhamento.
7. Só então marcar inferência real como integrada e medir FPS, latência, memória e temperatura.

## Privacidade

Frames são enviados apenas ao runner local em memória. Não persistir nem enviar vídeo ou landmarks para rede. O runner deve liberar imagens, texturas e recursos nativos ao parar, e limitar a fila a um frame pendente para evitar latência crescente.

## Validação pendente

- EditMode tests do mapper: escritos, NOT RUN.
- Runner nativo MediaPipe: BLOCKED até importar pacote de release e inspecionar a API concreta.
- Android sample/build/aparelho: NOT RUN.
- iOS/Xcode: NOT RUN; requer macOS/Xcode.
