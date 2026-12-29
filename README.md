# STRIKON — PUGNIX

Aplicativo multiplataforma de treinamento de boxe com treinador 3D e análise corporal por câmera. Nome do produto provisório: **STRIKON**. Repositório: **Pugnix**.

## Estado atual

Este repositório começa com o scaffold do MVP. O primeiro incremento entrega os contratos de pose, um detector experimental de jab, ciclo de sessão e testes unitários. A integração real de pose (MediaPipe), avatar 3D, feedback técnico validado e builds móveis ainda são etapas seguintes.

**Não conte golpes nem atribua notas técnicas sem um provedor de pose conectado.** A heurística incluída é experimental e não substitui avaliação de um treinador.

## Stack

- Unity 6 LTS / C#
- Captura de câmera inicial: Unity WebCamTexture
- Visão computacional planejada: MediaPipe Pose Landmarker atrás de `IPoseSource`
- Persistência local planejada: SQLite
- Android e iOS desde o início

## Começar

1. Instale Unity Hub e uma versão Unity 6 LTS.
2. Crie/abra um projeto Unity 3D e copie `Assets/STRIKON` e `Packages/manifest.json`.
3. Adicione o pacote Unity Test Framework.
4. Configure a descrição de uso da câmera em Player Settings para iOS e revise as permissões Android.
5. Execute em dispositivo real; o Editor pode não ter câmera disponível.

A compilação iOS exige macOS e Xcode. Android requer Android Build Support.

## Documentação

- [Arquitetura](Documentation/ARCHITECTURE.md)
- [Roadmap](Documentation/ROADMAP.md)
- [Decisões](Documentation/DECISIONS.md)

## Privacidade e segurança

Vídeo deve ser processado localmente por padrão. Não enviar nem armazenar vídeo sem consentimento explícito. Os treinos devem priorizar técnica, aquecimento e segurança; o app não substitui supervisão profissional.
