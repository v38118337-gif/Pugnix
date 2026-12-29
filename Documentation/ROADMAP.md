# Roadmap

O plano detalhado e os critérios de saída estão em [IMPLEMENTATION_MASTERPLAN.md](IMPLEMENTATION_MASTERPLAN.md). A execução autônoma deve seguir [CLAUDE_CODE_EXECUTION_PROMPT.md](CLAUDE_CODE_EXECUTION_PROMPT.md). Testes e evidências devem ser registrados em [QA_ACCEPTANCE_MATRIX.md](QA_ACCEPTANCE_MATRIX.md).

## MVP 0 — fundação existente
- [x] Repositório e documentação inicial
- [x] Contrato independente de landmarks
- [x] Detector temporal experimental
- [x] Controlador de sessão e preview de câmera
- [x] Mapper de 33 landmarks MediaPipe
- [x] Adapter IPoseSource / IMediaPipePoseRunner
- [x] Runner Pose Landmarker v0.16.3 condicionado ao pacote e símbolo
- [x] Instalador de cena para conectar runner e sessão
- [x] Testes de lateralidade e casos de borda do mapper escritos
- [ ] Executar testes de detector, mapper e lateralidade no Unity Editor
- [x] Primeira tela mobile funcional gerada por script e ferramenta Editor para montar cena
- [x] Fixar versão de referência Unity 6.3 LTS 6000.3.25f1 e documentar ambiente
- [ ] Consolidar projeto Unity completo e reproduzível

## MVP 1 — aplicativo e câmera
- [ ] Estrutura completa do projeto Unity e cenas funcionais
- [x] Primeira interface de treino: preview, status, timer, base e controles de sessão
- [ ] Interface final de treino com feedback não obstrutivo
- [ ] Navegação mobile, onboarding e perfil local
- [ ] Permissões, preview, orientação e ciclo de vida da câmera
- [ ] Calibração frontal e lateral guiada
- [ ] Overlay corporal e estados de enquadramento

## MVP 2 — visão computacional
- [x] Selecionar MediaPipeUnityPlugin v0.16.3
- [x] Documentar requisitos de binários, modelo e plataformas
- [x] Implementar runner concreto contra a API Tasks v0.16.3
- [ ] Importar pacote de release e verificar licenças/artefatos
- [ ] Executar sample oficial Pose Landmarker
- [ ] Compilar assembly STRIKON.MediaPipe com o símbolo habilitado
- [ ] Integrar e validar inferência real no dispositivo
- [x] Mapeamento dos 33 landmarks e confiança para contrato interno
- [ ] Normalização validada de coordenadas, rotação e espelhamento
- [ ] Testes de oclusão, baixa confiança e frames perdidos
- [ ] Relatório de precisão/recall com vídeos anotados

## MVP 3 — análise e treinamento
- [ ] Suporte ortodoxa, southpaw e switch validado
- [ ] Detecção temporal de jab por mão anatômica validada
- [ ] Separar movimento detectado de técnica validada
- [ ] Máquina de estados, cooldown e um cue por vez
- [ ] Feedback não obstrutivo
- [ ] Avaliação inicial conservadora

## MVP 4 — histórico e qualidade
- [ ] Perfil e histórico local com migrações
- [ ] Testes automatizados EditMode/PlayMode
- [ ] Build Android ARM64
- [ ] Workflow iOS/Xcode
- [ ] Testes em aparelhos reais
- [ ] Desempenho, bateria e temperatura
- [ ] Privacidade, acessibilidade e checklist de distribuição

## Fora do MVP atual

Kinect, luvas inteligentes, roupas com sensores, saco inteligente, sensores distribuídos, cloud, contas e upload de vídeo. Essas possibilidades devem permanecer como extensões futuras.
