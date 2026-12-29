# CONTINUIDADE.md — STRIKON

> Arquivo obrigatório de retomada. Atualizar durante todo o desenvolvimento, não apenas ao encerrar uma sessão.

## Estado atual
- Projeto: STRIKON Mobile (nome provisório).
- Repositório: https://github.com/v38118337-gif/Pugnix
- Branch de trabalho: confirmar com Git.
- Último commit confirmado: e6ae73580d4260b2097e7fdbfdc96c8ef1ce91b5 (branch main; checkpoint anterior).
- Fase atual: evolução do núcleo de análise; integração real de pose e app Unity completo ainda pendentes.
- Situação: fundação de câmera/sessão e detector temporal experimental publicados; ainda não há aplicativo instalável nem inferência real de pose.

## Objetivo e decisões fixas
- Aplicativo Android e iOS; foco atual exclusivamente mobile.
- Unity/C#; fixar versão exata somente após verificar o ambiente.
- Base do atleta: switch; suportar orthodox e southpaw, com alternância explícita.
- Câmera frontal como fluxo principal; avaliação lateral complementar após reposicionar o mesmo celular.
- Processamento local por padrão; não enviar nem armazenar vídeo bruto sem consentimento explícito.
- Kinect, luvas, roupas inteligentes, saco inteligente e sensores externos ficam para depois do MVP.
- Não afirmar medições que uma câmera RGB monocular não pode sustentar, como massa muscular, força, potência, gordura corporal, VO2 ou diagnóstico.

## Progresso confirmado
- [x] README e roadmap atualizados para o foco mobile.
- [x] CLAUDE.md criado com regras permanentes para o agente.
- [x] Plano mestre de implementação criado.
- [x] Prompt de execução autônoma criado.
- [x] Matriz de QA criada.
- [x] Regras de privacidade e limites de medição criadas.
- [x] Auditoria parcial do núcleo e dos documentos pelo assistente GitHub em 2026-12-29.
- [ ] Auditoria local completa do projeto e Git status pelo Claude Code.
- [ ] Projeto Unity completo e reproduzível.
- [ ] App mobile funcional, câmera e calibração.
- [x] Detector temporal experimental adicionado ao núcleo (ainda sem pose real).
- [ ] Inferência real de pose integrada.
- [ ] Análise temporal de golpes, treino e avaliação.
- [ ] Histórico local, testes e builds móveis.

## Último ponto seguro de retomada
Começar lendo CLAUDE.md, README.md, Documentation/IMPLEMENTATION_MASTERPLAN.md, Documentation/CLAUDE_CODE_EXECUTION_PROMPT.md e este arquivo. Em seguida, inspecionar git status, branch, últimos commits, estrutura completa do repositório e ambiente instalado. Não presumir que o último trabalho foi concluído apenas porque existe código ou documentação.

## Próxima ação exata
1. Auditar todos os arquivos e verificar alterações locais não commitadas.
2. Verificar Unity Hub/Editor, versão instalada, Android SDK/NDK e disponibilidade de macOS/Xcode para iOS.
3. Comparar o estado real do repositório com a definição de pronto.
4. Criar checklist com status TODO / IN PROGRESS / BLOCKED / DONE.
5. Executar a primeira tarefa possível; não parar no planejamento.
6. Atualizar este arquivo com evidências e próxima ação.

## Registro de sessões
| Data | Agente/ambiente | Trabalho concluído | Testes e resultado | Commit | Próxima ação |
|---|---|---|---|---|---|
| 2026-12-29 | Preparação do repositório | Documentação e requisitos mobile preparados | Nenhum teste Unity executado nesta preparação | Consultar Git para SHA atual | Auditoria e implementação no Claude Code |
| 2026-12-29 | Assistente GitHub | Detector temporal experimental, testes de regressão escritos e integração ao controlador de sessão | NOT RUN: Unity indisponível; workflows de CI não encontrados para o commit | 9f9050d874e05e9463437527b7f63298a5013b12 | Rodar EditMode tests no Unity; corrigir; criar projeto Unity completo e integrar inferência real |

## Estado de testes e builds
- Unity EditMode: NOT RUN nesta preparação.
- Unity PlayMode: NOT RUN nesta preparação.
- Android build: NOT RUN nesta preparação.
- iOS/Xcode build: NOT RUN nesta preparação.
- Testes em aparelho físico: NOT RUN nesta preparação.
- Não alterar esses estados para PASS sem execução real.

## Decisões e bloqueios
Registrar cada decisão técnica relevante, motivo e impacto. Para cada bloqueio, registrar recurso ausente, tentativas, impacto e passo exato para desbloquear. Não apagar bloqueios antigos; marcar como resolvidos com evidência.

## Protocolo obrigatório de atualização
1. No início de cada sessão: ler este arquivo e confirmar branch, commit e estado real com Git.
2. Antes de uma tarefa longa ou arriscada: atualizar a seção Em andamento.
3. Após cada fase/tarefa significativa: atualizar progresso, arquivos alterados, testes e commit.
4. Antes de compactação de contexto, limite de sessão, pausa, encerramento ou suspeita de travamento: gravar o estado imediatamente.
5. Ao concluir qualquer sessão: deixar a próxima ação específica e executável, sem depender da memória da conversa.
6. Manter este arquivo e os commits sincronizados. Se houver alterações não commitadas, listá-las explicitamente.
7. Nunca escrever feito sem evidência. Usar TODO, IN PROGRESS, BLOCKED ou DONE.
8. Se o agente reiniciar ou perder contexto, não perguntar ao usuário o que estava fazendo: ler este arquivo, verificar Git e retomar pela próxima ação.
9. Atualizar o registro com a data real do ambiente; não copiar a data de exemplo se estiver desatualizada.

## Em andamento
- Implementação remota concluída nesta sessão; sem alterações locais neste ambiente. Próxima ação: executar os testes no Unity Editor e continuar a integração de pose.


## Sessão adicional — 2026-12-29
- Estado: IN PROGRESS.
- Auditoria remota: revisados CLAUDE.md, README, continuidade, plano, QA, privacidade, arquitetura, roadmap, contratos de pose, detector antigo, câmera, controlador de sessão e assemblies.
- Implementação: criado `Assets/STRIKON/Runtime/PunchMotionDetector.cs`; criado `Assets/STRIKON/Tests/PunchMotionDetectorTests.cs`; controlador de sessão alterado para usar o detector temporal e reinicializá-lo ao trocar a base.
- Comportamentos cobertos por testes escritos: ciclo extensão/retorno, baixa confiança, timestamps duplicados/fora de ordem, gaps longos e extensão sem retorno. Matriz QA atualizada; todos NOT RUN.
- Testes: NOT RUN. Não há Unity Editor/compilador Unity disponível nesta sessão; não declarar PASS. Nenhum workflow GitHub Actions foi retornado para o commit consultado.
- Builds Android/iOS e teste em aparelho: NOT RUN.
- Limitação principal: detector usa ângulo 2D; não existe provedor real de pose conectado, cenas Unity, UI ou build instalável.
- Próxima ação exata: abrir o projeto em ambiente Unity, rodar EditMode tests e corrigir erros; depois consolidar cenas/UI e integrar MediaPipe com validação de licença/suporte.
