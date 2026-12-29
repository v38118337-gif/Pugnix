# Arquitetura inicial

## Princípio

Separar renderização/UX, captura, inferência de pose e avaliação de movimento. Unity é o runtime comum de Android e iOS. A lógica de análise não deve depender do avatar.

## Fluxo atual

`CameraPreviewController` captura vídeo → implementação concreta de `IMediaPipePoseRunner` recebe a textura → `MediaPipePoseSource` converte resultados em `PoseFrame` → `TrainingSessionController` encaminha os frames para `PunchMotionDetector` → a sessão atualiza os contadores e eventos.

O núcleo já contém o mapper de 33 landmarks e a fronteira do provedor gerenciado. O runner concreto que chama as APIs nativas do pacote homuler ainda não foi implementado: depende de importar e inspecionar o pacote de release, seus modelos e suas bibliotecas nativas. Portanto não existe inferência real conectada neste momento.

## Base de luta e lateralidade

`BoxingStance` representa a base ativa: `Orthodox`, `Southpaw` ou `Unconfigured`. A base ativa define a mão da frente:
- Ortodoxa: mão esquerda à frente; jab com a esquerda.
- Southpaw: mão direita à frente; jab com a direita.

`HandSide` representa a identidade anatômica (esquerda/direita), enquanto a base determina o papel (frente/trás). Não inferir a mão pelo lado da tela. O mapper MediaPipe preserva a identidade anatômica; espelhamento pertence apenas à apresentação do preview. Ao alternar a base, o detector é recriado para descartar estado anterior.

A sessão exige uma base selecionada antes de iniciar a análise. Para usuários switch, a UI deverá oferecer alternância explícita; não assumir que a troca pode ser inferida apenas pela câmera frontal.

## Contrato de pose

`PoseFrame` guarda coordenadas X/Y normalizadas, origem e transformações definidas pelo runner, e confiança [0,1]. O mapper mantém os primeiros oito índices originais do STRIKON estáveis e acrescenta os outros 25 pontos. MediaPipe tem 33 landmarks; a tabela completa está em `Documentation/MEDIAPIPE_INTEGRATION.md`.

A confiança mapeada é o menor valor disponível entre visibility e presence. Se ambos estiverem ausentes, confiança zero. Não espelhar os dados anatômicos no mapper.

## Detecção experimental

`PunchMotionDetector` identifica um ciclo de extensão e retorno usando o ângulo ombro-cotovelo-punho no plano 2D. Isso não mede potência, alinhamento 3D, rotação, guarda, transferência de peso nem qualidade técnica. Não apresentar candidatos como golpes confirmados.

Antes de liberar pontuação:
- conectar o runner Pose Landmarker real;
- filtrar landmarks por confiança e oclusão;
- normalizar por comprimento do braço e perspectiva;
- validar contra vídeos anotados por treinadores;
- medir precisão, recall e falsos positivos em diferentes corpos, roupas, luzes, bases e orientações de câmera.

## Ciclo de sessão

O controlador inicia o preview e, quando o provedor implementa `IManagedPoseSource`, inicia a inferência com a mesma `WebCamTexture` e informa se a câmera selecionada é frontal. O provedor emite frames de pose ou um frame nulo explícito quando perde o corpo; a apresentação pode mostrar o estado de tracking perdido. Ao encerrar a sessão, para primeiro o provedor e depois a câmera. Trocar provedor durante uma sessão encerra o anterior e inicia o novo. Falhas do provedor não devem ser interpretadas como ausência de golpes: a UI deve exibir estado de inferência indisponível.

## Integração MediaPipe

A decisão, versão candidata, requisitos de pacote nativo, modelo, Android/iOS e próximos passos estão em `Documentation/MEDIAPIPE_INTEGRATION.md`. A fronteira `IMediaPipePoseRunner` mantém namespaces e binários do plugin fora do núcleo. Não adicionar uma dependência UPM Git simples: o repositório fonte não contém todos os binários/modelos de runtime.

## Avatar 3D

Prefab humanoide independente, rig humanoide e Animator. Animações devem ser revisadas por profissional. O avatar demonstra movimentos; não é a fonte da avaliação técnica.
