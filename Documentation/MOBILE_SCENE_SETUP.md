# Primeira cena mobile do STRIKON

## O que o setup cria

O utilitário de Editor `Assets/STRIKON/Editor/STRIKONSceneSetupWindow.cs` adiciona o menu **STRIKON → Setup Training Scene**. Ele cria `Assets/Scenes/STRIKONTraining.unity` com:
- controlador de câmera;
- controlador de sessão;
- interface mobile gerada em runtime;
- botões para iniciar/encerrar e alternar ortodoxa/southpaw;
- preview da câmera;
- timer, status, estado de corpo detectado/não detectado e contagem de movimentos candidatos;
- configuração de build settings com a cena.

A interface é uma primeira fatia funcional, não o design final. Os movimentos são exibidos como candidatos experimentais, não como golpes validados.

## Como usar quando o projeto abrir no Unity

1. Importar o projeto no Unity Editor.
2. Se MediaPipe estiver instalado, ativar `STRIKON_MEDIAPIPE_PLUGIN` em Scripting Define Symbols e aguardar a compilação.
3. Abrir **STRIKON → Setup Training Scene**.
4. Selecionar o modelo Pose Landmarker `.bytes` Lite no campo de modelo.
5. Manter habilitado **Add MediaPipe runner if installed** e clicar **Create / Rebuild Training Scene**.
6. Abrir a cena criada e conferir os componentes e o modelo no Inspector.
7. Executar no Editor com webcam compatível; depois compilar Android ARM64 e testar em dispositivo real.

Se o assembly MediaPipe não estiver carregado, a cena ainda será criada com câmera e interface, mas sem inferência. Não confundir preview de câmera com reconhecimento corporal.

## Limites conhecidos

- O projeto ainda não foi aberto/compilado em Unity nesta sessão.
- A interface é construída com uGUI e usa fontes padrão do Unity.
- A câmera prefere o dispositivo frontal e usa o primeiro dispositivo como fallback. O preview aplica rotação e espelhamento de apresentação; a inferência usa o helper oficial de transformação do plugin. O alinhamento entre os dois ainda precisa ser testado em aparelho.
- A contagem é de candidatos geométricos, não uma pontuação de técnica.
- Modelo e binários nativos MediaPipe devem ser instalados separadamente conforme `MEDIAPIPE_INTEGRATION.md`.
