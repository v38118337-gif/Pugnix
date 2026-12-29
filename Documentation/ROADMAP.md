# Roadmap

O plano detalhado e os critérios de saída estão em [IMPLEMENTATION_MASTERPLAN.md](IMPLEMENTATION_MASTERPLAN.md). A execução autônoma deve seguir [CLAUDE_CODE_EXECUTION_PROMPT.md](CLAUDE_CODE_EXECUTION_PROMPT.md). Testes e evidências devem ser registrados em [QA_ACCEPTANCE_MATRIX.md](QA_ACCEPTANCE_MATRIX.md).

## MVP 0 — fundação existente
- [x] Repositório e documentação inicial
- [x] Contrato independente de landmarks
- [x] Detector heurístico experimental de jab
- [x] Controlador de sessão e preview de câmera
- [x] Testes unitários básicos\n- [x] Detector temporal experimental com filtros de confiança, timestamps, gap e cooldown\n- [ ] Executar novos testes do detector no Unity Editor
- [ ] Executar testes no Unity Editor
- [ ] Consolidar projeto Unity completo e reproduzível

## MVP 1 — aplicativo e câmera
- [ ] Estrutura completa do projeto Unity e cenas funcionais\n- [ ] Interface de treino com feedback não obstrutivo
- [ ] Navegação mobile, onboarding e perfil local
- [ ] Permissões, preview, orientação e ciclo de vida da câmera
- [ ] Calibração frontal e lateral guiada
- [ ] Overlay corporal e estados de enquadramento

## MVP 2 — visão computacional
- [ ] Escolher runtime de pose com licença e suporte mobile verificados
- [ ] Integrar inferência real no dispositivo
- [ ] Landmarks de corpo inteiro, timestamps e confiança
- [ ] Normalização de coordenadas e espelhamento
- [ ] Testes de oclusão, baixa confiança e frames perdidos
- [ ] Relatório de precisão/recall com vídeos anotados

## MVP 3 — análise e treinamento
- [ ] Suporte ortodoxa, southpaw e switch validado
- [ ] Detecção temporal de jab por mão anatômica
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
