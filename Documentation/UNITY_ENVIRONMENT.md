# Ambiente Unity do STRIKON

## Versão de referência

O projeto está fixado em **Unity 6.3 LTS — 6000.3.25f1** em `ProjectSettings/ProjectVersion.txt`.

Motivos:
- Linha LTS indicada pela Unity para projetos que precisam de estabilidade e suporte de longo prazo.
- O Unity 6.3 LTS tem suporte anunciado até dezembro de 2027.
- O MediaPipeUnityPlugin v0.16.3 declara Unity 2022.3 ou superior; Unity 6.3 atende ao requisito mínimo declarado.

Fontes:
- https://unity.com/releases/unity-6/support
- https://unity.com/releases/editor/whats-new/6000.3.25f1
- https://github.com/homuler/MediaPipeUnityPlugin

## Módulos necessários no Unity Hub

Instalar para o Editor 6000.3.25f1:
- Android Build Support
  - Android SDK & NDK Tools
  - OpenJDK
- Windows Build Support (IL2CPP), para builds desktop de diagnóstico quando úteis.

iOS:
- Build Support e Xcode só podem ser concluídos em macOS com Xcode instalado.

## Abrir o projeto

1. Clonar o repositório `https://github.com/v38118337-gif/Pugnix`.
2. No Unity Hub, escolher **Add → Add project from disk** e selecionar a raiz do repositório.
3. Abrir com Unity 6000.3.25f1.
4. Aguardar a importação inicial e resolver qualquer erro de Package Manager antes de continuar.
5. Importar o release prebuilt completo MediaPipeUnityPlugin v0.16.3 conforme `MEDIAPIPE_INTEGRATION.md`.
6. Executar **STRIKON → Setup Training Scene**.

Apenas `ProjectVersion.txt` foi adicionado nesta fase. O restante das configurações de Player, Android e iOS deve ser gerado/ajustado no Editor e confirmado por build; não inventar configurações não testadas.
