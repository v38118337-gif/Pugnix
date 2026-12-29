# Arquitetura inicial

## Princípio

Separar renderização/UX, captura, inferência de pose e avaliação de movimento. Unity é o runtime comum de Android e iOS, adequado ao treinador humano 3D. A lógica de análise não deve depender do avatar.

## Fluxo

`CameraPreviewController` captura vídeo → implementação concreta de `IPoseSource` produz `PoseFrame` → `TrainingSessionController.SetPoseSource` recebe os frames → `JabDetector` emite evento candidato → sessão atualiza os contadores e a UI.

A sessão aceita um provedor de pose por injeção em `Initialize(camera, source)` ou por `SetPoseSource(source)`. A assinatura do evento é removida ao trocar o provedor e quando o controlador é destruído. O contrato está pronto, mas ainda não existe uma implementação MediaPipe conectada ao repositório.

## Contrato de pose

Landmarks 2D normalizados [0,1], origem superior esquerda, confiança [0,1]. A integração nativa deve normalizar orientação e espelhamento da câmera.

## Detecção experimental

O protótipo identifica uma extensão/retração do pulso em relação ao ombro. Isso não mede potência, alinhamento, rotação, guarda, transferência de peso nem qualidade técnica. Não apresentar os candidatos como golpes confirmados. Antes de liberar pontuação:
- conectar um Pose Landmarker real;
- filtrar landmarks por confiança e oclusão;
- normalizar por comprimento do braço e perspectiva;
- validar contra vídeos anotados por treinadores;
- medir precisão, recall e falsos positivos em diferentes corpos, roupas, luzes e aparelhos.

## Ciclo de sessão

O controlador impede inícios duplicados e permite cancelar uma inicialização em andamento. Se a câmera não iniciar, a sessão permanece inativa. Encerrar a sessão também interrompe a câmera.

## Integração de pose

Avaliar MediaPipe Tasks Pose Landmarker para Unity ou ponte nativa Android/iOS. Verificar versão suportada, licença, arquitetura ARM64, desempenho térmico e permissões antes de fixar dependência/binários.

## Avatar 3D

Prefab humanoide independente, rig humanoide e Animator. Animações de guarda, jab, direto, esquiva e retorno à guarda devem ser revisadas por profissional. O avatar demonstra movimentos; não é a fonte da avaliação técnica.
