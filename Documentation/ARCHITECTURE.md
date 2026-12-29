# Arquitetura inicial

## Princípio

Separar renderização/UX, captura, inferência de pose e avaliação de movimento. Unity é o runtime comum de Android e iOS, adequado ao treinador humano 3D. A lógica de análise não deve depender do avatar.

## Fluxo

`CameraPreviewController` captura vídeo → implementação concreta de `IPoseSource` produz `PoseFrame` → `TrainingSessionController.SetPoseSource` recebe os frames → `JabDetector` emite evento candidato → sessão atualiza os contadores e a UI.

A sessão aceita um provedor de pose por injeção em `Initialize(camera, source)` ou por `SetPoseSource(source)`. A assinatura do evento é removida ao trocar o provedor e quando o controlador é destruído. O contrato está pronto, mas ainda não existe uma implementação MediaPipe conectada ao repositório.

## Base de luta e lateralidade

`BoxingStance` representa a base ativa: `Orthodox`, `Southpaw` ou `Unconfigured`. O perfil pode alternar entre ortodoxa e southpaw durante a sessão. A base ativa define a mão da frente:
- Ortodoxa: mão esquerda à frente; jab com a esquerda.
- Southpaw: mão direita à frente; jab com a direita.

`HandSide` representa a identidade anatômica (esquerda/direita), enquanto a base determina o papel (frente/trás). Não inferir a mão pelo lado da tela. A integração MediaPipe deve preservar os nomes anatômicos dos landmarks e tratar o espelhamento apenas na renderização do preview. Ao alternar a base, o detector é reiniciado para não carregar uma extensão iniciada pela mão anterior.

A sessão exige uma base selecionada antes de iniciar a análise. Para usuários switch, a UI deverá oferecer alternância explícita e futuramente detecção assistida da base; não assumir que a troca pode ser inferida apenas pela câmera frontal.

## Contrato de pose

Landmarks 2D normalizados [0,1], origem superior esquerda, confiança [0,1]. A integração nativa deve normalizar orientação e espelhamento da câmera.

## Detecção experimental

O protótipo identifica uma extensão/retração do pulso em relação ao ombro. Isso não mede potência, alinhamento, rotação, guarda, transferência de peso nem qualidade técnica. Não apresentar os candidatos como golpes confirmados. A classificação de mão agora recebe a mão anatômica esperada pela base ativa, mas a heurística geométrica ainda é experimental e depende de normalização consistente dos landmarks.

Antes de liberar pontuação:
- conectar um Pose Landmarker real;
- filtrar landmarks por confiança e oclusão;
- normalizar por comprimento do braço e perspectiva;
- validar contra vídeos anotados por treinadores;
- medir precisão, recall e falsos positivos em diferentes corpos, roupas, luzes, bases e orientações/espelhamentos de câmera.

## Ciclo de sessão

O controlador impede inícios duplicados e permite cancelar uma inicialização em andamento. Se a câmera não iniciar, a sessão permanece inativa. Encerrar a sessão também interrompe a câmera.

## Integração de pose

Avaliar MediaPipe Tasks Pose Landmarker para Unity ou ponte nativa Android/iOS. Verificar versão suportada, licença, arquitetura ARM64, desempenho térmico e permissões antes de fixar dependência/binários.

## Avatar 3D

Prefab humanoide independente, rig humanoide e Animator. Animações de guarda, jab, direto, esquiva e retorno à guarda devem ser revisadas por profissional. O avatar demonstra movimentos; não é a fonte da avaliação técnica.
