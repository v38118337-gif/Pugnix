# CONTINUIDADE.md — STRIKON

> Arquivo obrigatório de retomada. Atualizar durante todo o desenvolvimento, não apenas ao encerrar uma sessão.

## Estado atual
- Projeto: STRIKON Mobile (nome provisório).
- Repositório: https://github.com/v38118337-gif/Pugnix
- Branch de trabalho: main.
- Último commit de implementação: `8306ab0fbedc7c59bef169f858bc737a01d1c453` — corrige o estado do runner quando a inicialização falha e emite evento de pose indisponível ao interromper uma sessão ativa. Unity/MediaPipe ainda não compilados ou testados em aparelho. Último commit de código antes da auditoria: 88c5345ceee0bc70bb6be96c9b455e6a298f2761.
- Fase atual: primeira cena e UI mobile preparadas; integração MediaPipe codificada; compilação e validação no Unity/aparelho pendentes.
- Situação: mapper de 33 pontos, adapter, runner concreto condicionado ao plugin, installer, tela de treino e ferramenta Editor de criação da cena publicados. Inferência real ainda não foi compilada nem executada; não há APK validado.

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
- [x] Auditoria estática remota dos contratos de câmera, sessão, UI, mapper, runner, installer, assemblies e manifest.
- [x] Metadado mínimo do projeto Unity criado e versão de referência fixada em 6000.3.25f1.
- [ ] Projeto Unity completo e reproduzível.
- [x] Primeira tela mobile (preview, timer, estado, seleção de base e controles de sessão) e ferramenta Editor para gerar cena.
- [x] Preferência por câmera frontal e transformação de orientação/espelhamento na apresentação.
- [x] Runner MediaPipe atualizado para usar ImageTransformationOptions.Build oficial com orientação da câmera.
- [x] Detector temporal experimental adicionado ao núcleo (ainda sem pose real validada).
- [ ] Inferência real de pose compilada e executada em aparelho.
- [ ] Análise temporal de golpes, treino e avaliação.
- [ ] Histórico local, testes e builds móveis.

## Último ponto seguro de retomada
Começar lendo CLAUDE.md, README.md, Documentation/IMPLEMENTATION_MASTERPLAN.md, Documentation/CLAUDE_CODE_EXECUTION_PROMPT.md, Documentation/MEDIAPIPE_INTEGRATION.md, Documentation/MOBILE_SCENE_SETUP.md e este arquivo. Em seguida, inspecionar git status, branch, últimos commits, estrutura completa do repositório e ambiente instalado. Não presumir que o último trabalho foi concluído apenas porque existe código ou documentação.

## Próxima ação exata
1. Importar o release MediaPipeUnityPlugin v0.16.3 completo em projeto Unity 2022.3+.
2. Adicionar STRIKON_MEDIAPIPE_PLUGIN em Scripting Define Symbols.
3. Atribuir o modelo Pose Landmarker Lite no Inspector e configurar runner/installer na cena.
4. Compilar; corrigir erros de API/assemblies e rodar EditMode tests.
5. Executar sample oficial e runner STRIKON em Android ARM64; medir FPS, latência e temperatura.
6. Atualizar este arquivo com logs, evidências, SHA e próximo passo.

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
- Auditoria estática remota dos arquivos de integração concluída; sem Unity Editor/compilador nesta sessão. O manifest contém apenas Test Framework e uGUI; o pacote MediaPipe prebuilt e o modelo continuam externos e não foram importados. A cena ainda é gerada pelo menu Editor e não está commitada. Não há evidência de compilação ou teste de execução.


## Sessão adicional — 2026-12-29
- Estado: IN PROGRESS.
- Auditoria remota: revisados CLAUDE.md, README, continuidade, plano, QA, privacidade, arquitetura, roadmap, contratos de pose, detector antigo, câmera, controlador de sessão e assemblies.
- Implementação: criado `Assets/STRIKON/Runtime/PunchMotionDetector.cs`; criado `Assets/STRIKON/Tests/PunchMotionDetectorTests.cs`; controlador de sessão alterado para usar o detector temporal e reinicializá-lo ao trocar a base.
- Comportamentos cobertos por testes escritos: ciclo extensão/retorno, baixa confiança, timestamps duplicados/fora de ordem, gaps longos e extensão sem retorno. Matriz QA atualizada; todos NOT RUN.
- Testes: NOT RUN. Não há Unity Editor/compilador Unity disponível nesta sessão; não declarar PASS. Nenhum workflow GitHub Actions foi retornado para o commit consultado.
- Builds Android/iOS e teste em aparelho: NOT RUN.
- Limitação principal: detector usa ângulo 2D; não existe provedor real de pose conectado, cenas Unity, UI ou build instalável.
- Próxima ação exata: abrir o projeto em ambiente Unity, rodar EditMode tests e corrigir erros; depois consolidar cenas/UI e integrar MediaPipe com validação de licença/suporte.


## Sessão adicional — 2026-12-29 — Preparação da integração MediaPipe
- Estado: IN PROGRESS; runner nativo ainda BLOCKED.
- Auditoria: conferidos contratos `PoseFrame/IPoseSource`, `TrainingSessionController`, `CameraPreviewController`, detector temporal, assemblies, manifest, documentação e testes existentes.
- Pesquisa técnica: release consultado do `homuler/MediaPipeUnityPlugin`; v0.16.3 selecionado como candidato. README do plugin informa Unity >= 2022.3, MediaPipe 0.10.22, Pose Landmarker para Android/iOS, necessidade de pacote prebuilt completo para bibliotecas/modelos e inclusão de `libstdc++_shared.so` no APK Android.
- Criado `Assets/STRIKON/Runtime/MediaPipePoseMapper.cs`: tabela de 33 índices MediaPipe e conversão para o schema STRIKON; preserva os oito ordinais originais do detector e não espelha a anatomia.
- Criado `Assets/STRIKON/Runtime/MediaPipePoseSource.cs`: interfaces `IMediaPipePoseRunner` / `IManagedPoseSource` e adapter que converte resultados para `PoseFrame`. O runner concreto dependente do pacote nativo ainda não existe.
- Criado `Assets/STRIKON/Tests/MediaPipePoseMapperTests.cs`: cinco casos de teste escritos (índices anatômicos, timestamp, confidence, dados inválidos e não espelhamento).
- Atualizado `PoseFrame.cs` com 33 landmarks, mantendo os primeiros oito índices estáveis.
- Atualizado `TrainingSessionController.cs` para iniciar/parar provedores gerenciados junto com a câmera e tratar falha de inicialização sem fingir que a pose está disponível.
- Atualizados `Documentation/MEDIAPIPE_INTEGRATION.md`, arquitetura, README, roadmap e matriz QA.
- Commits publicados na branch `main`: mapper `7bef7b830d4d081e0a27c409e52f40040f26c26e`; source adapter `470707f129c3057ee75d506c2cafc626c8029632`; testes `05c3904ba11b06a6fda54b7a99ded53540a0a9ec`; guia `d002a404e3578c9a2a20e3e09ec391b0794d0915`; schema `32fe0092da0c2dc654aca3afe94bb179edbc2199`; ciclo de sessão `74f10b7110d4abb7c96c437954cb8da0743ae6ae`; arquitetura `e6da4a652e7450e892266f6514e3c9f883af448d`; README `0a0e5dbaa43cba9d4e7f9f2cfdc1a1aad3b65054`; roadmap `2eb5f06d096ea54019d4f6600994d98b54078cf6`; QA `9df1d2249fe1665225a48d5b7ea9366bb16882e0`.
- Testes: mapper e detector NOT RUN; nenhum Unity Editor/compilador Unity disponível nesta sessão.
- Builds Android/iOS e teste em aparelho: NOT RUN.
- Limitação: o repositório ainda não contém projeto Unity completo, pacote prebuilt MediaPipe, modelo, binários nativos nem implementação concreta de `IMediaPipePoseRunner`. Portanto esta fase entregou schema, mapeamento, adapter e documentação; não inferência real.
- Próxima ação exata: obter/importar o release v0.16.3 completo em projeto Unity 2022.3+, executar primeiro o sample Pose Landmarker oficial, inspecionar as assinaturas da API Tasks e implementar o runner concreto; em seguida rodar EditMode tests e build Android ARM64.


## Continuação — runner MediaPipe concreto preparado
- Estado: IN PROGRESS; integração codificada, compilação e execução ainda BLOCKED pelo ambiente/pacote.
- Pesquisa adicional no código-fonte tagueado v0.16.3 confirmou as APIs exatas usadas: `PoseLandmarker.CreateFromOptions`, `TryDetectForVideo`, `PoseLandmarkerResult.poseLandmarks`, `NormalizedLandmark.visibility/presence`, `TextureFrame.ReadTextureOnCPU` e `BuildCPUImage`.
- Criado `Assets/STRIKON/MediaPipe/STRIKON.MediaPipe.asmdef`, separado do runtime e condicionado ao símbolo `STRIKON_MEDIAPIPE_PLUGIN`; referencia `STRIKON.Runtime` e `Mediapipe.Runtime`.
- Criado `Assets/STRIKON/MediaPipe/MediaPipePoseRunner.cs`: runner CPU em modo VIDEO, usa WebCamTexture recebida do controlador, aplica flip vertical descrito no tutorial do plugin, usa timestamp monotônico, processa até 15 FPS por padrão, lê 33 landmarks e emite resultado na thread principal. Modelo Lite/Full deve ser atribuído como TextAsset no Inspector.
- Criado `Assets/STRIKON/MediaPipe/MediaPipePoseSourceInstaller.cs`: conecta runner e sessão via Inspector.
- Atualizados README, roadmap, QA e guia de integração com passos de importação, símbolo de compilação, modelo e limites.
- Novos commits: assembly `fbde3b155d2626031fa701a021f191311511a6ea`; runner `4ac0575a59d956897c9d86de20fda16de472d821`; installer `8fe6fc0516eba67210b519eaed61799c39754ce7`; throttling `bcc16a443357e25c657e25a7a27dce5cb170a6d8`; guia técnico `8b711e1204710fd4c9aa89c0396ffdefe119093f`; comentário adapter `145603dccb86031ac59024bc7d3ad4cc93cf1df8`; README `88cfe2d7d8f21ffa4a78b1ce4bdb76bd6e46ccb5`; roadmap `43b2a64e8f16ea4dad7ab4756efaa2db344b414e`; QA `638a81d325ceeeb57832b6f81199ec1f4a38883f`.
- Testes: todos NOT RUN; não existe Unity Editor/compilador disponível nesta sessão.
- Limites conhecidos do runner atual: CPU síncrono pode afetar FPS/temperatura; 15 FPS é valor inicial e não benchmark; rotação de câmera e espelhamento do sensor ainda precisam validação física. Modelo e pacote binário não estão no repositório. iOS e Android ainda não compilados.
- Próxima ação exata: importar o pacote v0.16.3 completo em um projeto Unity 2022.3+, ativar `STRIKON_MEDIAPIPE_PLUGIN`, atribuir o modelo Lite no Inspector, compilar a assembly, executar o sample oficial e o runner STRIKON em Android; corrigir erros reais antes de avançar para overlay e calibração.


## Continuação — primeira cena mobile e correção de transformação da câmera
- Estado: IN PROGRESS; código e ferramentas publicados, Unity ainda não executado.
- Criado `Assets/STRIKON/Runtime/STRIKONMobileUI.cs`: interface uGUI com preview, estado, timer, contagem de movimentos candidatos, seleção explícita ortodoxa/southpaw, alternância de base e iniciar/encerrar sessão.
- Criado `Assets/STRIKON/Editor/STRIKONSceneSetupWindow.cs`: menu Unity **STRIKON → Setup Training Scene**, cria `Assets/Scenes/STRIKONTraining.unity`, adiciona câmera/sessão/UI, adiciona runner e installer MediaPipe quando a assembly condicionada está carregada, atribui o modelo selecionado e inclui a cena nos Build Settings.
- Criado `Documentation/MOBILE_SCENE_SETUP.md` com instruções e limites.
- Corrigida uma lacuna na interface: agora o usuário consegue selecionar a base inicial; alternar só fica disponível após uma base ser selecionada.
- Corrigido status inicial da UI: controlador mantém `CurrentStatus`; a interface mostra o estado inicial mesmo que o evento tenha ocorrido antes de sua inscrição. Removido evento de UI por frame; timer atualiza localmente.
- `CameraPreviewController` agora prefere a câmera frontal e usa o primeiro dispositivo como fallback.
- `STRIKONMobileUI` aplica rotação e espelhamento somente ao preview; não altera identidade anatômica.
- Pesquisa no tutorial oficial v0.16.3 revelou que flip/rotação precisam ser calculados com `ImageTransformationOptions.Build`, não apenas flip vertical. Runner agora recebe o indicador de câmera frontal, usa esse helper, aplica flips na textura e rotação em `ImageProcessingOptions`. Interface `IManagedPoseSource` e `IMediaPipePoseRunner` atualizadas para transportar esse metadado.
- O pacote Android prebuilt consultado tem binários ARM64; não prometer suporte a Android somente 32-bit (armeabi-v7a). Requisito anotado no guia e QA.
- Commits recentes: UI `78e3a983ea1c395e5e3c439a92e076abc4d53fc0`; ferramenta de cena `6866047f3f00b3fd20966585fa6bc4583b2c8990`; guia de cena `1b30d122dc3898398dcadd27e157b62933f6865e`; seleção de base `46c32e739f1c78e70aae6cd66e8afd5c17fdb1e6`; câmera frontal `9b79ab7a8470e39d7228c5f03a4618d7d2e7f1f1`; preview orientation `39298cd7cb8cbe00c7aa5f1e325d02edd7a80b15`; interface do provedor `258e6e4833c433c632b0da1fd406442577d2a462`; controlador `3bb85328d7eee36db065cfbd94a818c0a6bf04b6`; runner `1754686d73528aad4ef3a45366608b335dcec74b`; contrato atualizado `d57382e2c96870b220a89403e6aa56ffe54b08d6`; status inicial `6264faf80648591888d8213be56841168e7d1f31` e UI `d67c0dfca28f8daf314fc6370df1319aa0e85823`; docs atualizados `ec3257f04af9bb684d6c243f670d595272607804`, `84cad0c68fabb32784ad6e7fbef765f140709df1`, `edd2c9bd8b9f44763cb8727d871ea62d05633522`, `d4966058be3af785145cf6d1e61c4326fcf763d8`.
- Verificação estática remota: revisada assinatura de `IManagedPoseSource.Start`, `IMediaPipePoseRunner.Start`, `MediaPipePoseSource`, `TrainingSessionController` e runner; contrato de orientação propagado.
- Testes, compilação e builds: NOT RUN. Sem Unity Editor e sem aparelho Android/iOS disponíveis nesta sessão.
- Próxima ação: abrir projeto no Unity 2022.3+, importar pacote completo v0.16.3, definir `STRIKON_MEDIAPIPE_PLUGIN`, gerar cena via menu, selecionar modelo Lite, compilar e executar sample oficial e cena STRIKON; registrar logs e corrigir qualquer erro real.


## Continuação — base do projeto Unity e testes adicionais
- Estado: IN PROGRESS; Unity project metadata, UI e código publicados; compilação ainda NOT RUN.
- Criado `ProjectSettings/ProjectVersion.txt` com Unity 6.3 LTS 6000.3.25f1. Motivo: LTS atual de referência e compatível com requisito mínimo Unity 2022.3 declarado pelo plugin. Módulos Android Build Support/SDK/NDK/OpenJDK devem ser instalados pelo Unity Hub. iOS requer macOS/Xcode.
- Criado `Documentation/UNITY_ENVIRONMENT.md` com a versão de referência e instruções de abertura.
- Criados quatro testes em `Assets/STRIKON/Tests/BoxingStanceRulesTests.cs`: orthodox, southpaw, alternância e estado não configurado.
- Expandido `MediaPipePoseMapperTests.cs` com rejeição de coordenadas não finitas e clamp de confiança. Todos os testes continuam NOT RUN.
- Atualizados README, roadmap e matriz QA.
- Commits: `ProjectVersion.txt` `fb5d1f8cd657514538b1bc31f92c8f846e2b2fbb`; ambiente `9044bfbd598f24b89c1e6770101c71fcff727550`; testes de base `b317762068df930356a49c24aad5530d0919c6a6`; mapper edge tests `0b065e1b8761a320f4c95b2eeb9ce0004cef62bd`; docs `ad138b34011db29d196ab08a8c7a08bc43a86de1`, `93fa51cf74a9975237f419d34c3002fe70c11ea4`, `81d470ad24401c1772bfeeae8529f95182d2ddcb`.
- Nenhum build, EditMode/PlayMode ou teste em aparelho executado. O repositório ainda depende de importação do pacote prebuilt MediaPipe v0.16.3 e modelo.
- Próxima ação exata: abrir raiz no Unity 6000.3.25f1, confirmar importação limpa, importar plugin completo, ativar símbolo, gerar cena pelo menu e executar os testes; registrar os primeiros erros do compilador e corrigi-los.


## Continuação — estado de rastreamento corporal
- Estado: IN PROGRESS; código publicado, execução no Unity ainda pendente.
- `MediaPipePoseRunner` agora emite resultado vazio quando nenhum corpo é detectado e emite limpeza de tracking quando o loop termina.
- `MediaPipePoseSource` converte resultado ausente/inválido em evento de pose nulo; `TrainingSessionController` encaminha frames válidos e perda de tracking à camada de apresentação.
- `STRIKONMobileUI` mostra mensagens distintas de corpo detectado e não detectado, com instruções para distância, iluminação e enquadramento. O estado é limpo quando o runner encerra.
- Atualizados QA, arquitetura, guia da primeira cena e README.
- Testes continuam NOT RUN; não existe Unity Editor disponível nesta sessão. Não declarar a UI ou inferência como executadas.
- Commits desta etapa: adapter `e31856b1c1ddd7761bd4060f249a3b09fba8dbf9`; evento do controlador `cb0b2fc0712deb89648a7e6414a2a4c21b803440`; emissão de perda de pose `b0ea394b47ccfbc71693cf60faabb5cb97d65773`; UI de tracking `10cb9ea939d6dc81df23785db53b1a0a46d77bc4`; limpeza ao encerrar `95e627ca872a599d1bde8a85449985baebba49f7`; docs `832e175632c2399b525056275149a5518d9695fc`, `f15eb6997fbd385efef72b2e4b185823cd918c7d`, `24d9271345d67fa376a19a93c89480f5dc01143a`, `cc13f760b127b08c4b0caa9f4202394275a1290f`.
- Próxima ação exata: importar MediaPipe v0.16.3 e executar a cena gerada no Unity 6000.3.25f1. Primeiro confirmar compilação; depois validar frontal/vertical/rotação, detecção e perda de tracking com webcam e Android ARM64.


## Continuação — auditoria estática de integração (2026-12-29)
- Estado: IN PROGRESS; revisão de código remoto concluída, execução Unity ainda BLOCKED.
- HEAD de código confirmado antes da atualização documental: `88c5345ceee0bc70bb6be96c9b455e6a298f2761`; atualização deste registro publicada em `4a3d69b90499bba29c9e0e91734e8db5b36e71c2`.
- Arquivos revisados nesta passagem: `MediaPipePoseRunner.cs`, `MediaPipePoseSource.cs`, `TrainingSessionController.cs`, `STRIKONMobileUI.cs`, `STRIKONSceneSetupWindow.cs`, `CameraPreviewController.cs`, `PoseFrame.cs`, `MediaPipePoseMapper.cs`, `MediaPipePoseSourceInstaller.cs`, os três asmdefs relevantes, `Packages/manifest.json`, guia MediaPipe e matriz QA.
- Verificações estáticas: assinatura de inicialização gerenciada propaga a informação de câmera frontal; source faz subscribe/unsubscribe do runner; sessão inicia/paralisa câmera e source gerenciado; mapper conserva a identidade anatômica dos 33 landmarks; installer conecta o runner ao controlador depois do Start da UI; cena é criada pelo menu Editor.
- Limitações confirmadas: `Packages/manifest.json` só declara Test Framework e uGUI; o pacote MediaPipe e o modelo não estão presentes no repositório. A assembly `STRIKON.MediaPipe` só compila quando o pacote e o símbolo `STRIKON_MEDIAPIPE_PLUGIN` estiverem disponíveis. A cena ainda não existe no Git até ser gerada no Unity Editor.
- Nenhum erro de compilação pode ser confirmado ou descartado por esta auditoria textual. EditMode, PlayMode, Android, iOS e teste físico permanecem NOT RUN.
- Decisão: não implementar overlay de esqueleto ainda. Sem validação de rotação/espelhamento entre preview e landmarks, um overlay poderia parecer correto em uma orientação e ficar anatomicamente desalinhado em outra.
- Próxima ação exata: abrir no Unity 6000.3.25f1, importar o pacote prebuilt v0.16.3 completo, ativar `STRIKON_MEDIAPIPE_PLUGIN`, gerar a cena e executar primeiro o sample oficial Pose Landmarker; então compilar o STRIKON e registrar erros reais antes de adicionar overlay.


## Correção do ciclo de vida MediaPipe — 29/12/2026
- `MediaPipePoseRunner.Start`: se a inicialização falhar após alocar recursos, `running` e `processingRoutine` são redefinidos antes da liberação.
- `MediaPipePoseRunner.Stop`: quando uma sessão estava ativa, emite `PoseResultReceived(timestamp, null)` antes de liberar os recursos; isso permite que a camada de pose invalide o frame anterior em vez de manter dados obsoletos.
- Commit: `8306ab0fbedc7c59bef169f858bc737a01d1c453`.
- Validação: inspeção do diff e da sequência de estados. Testes EditMode, compilação da assembly MediaPipe e teste físico continuam NOT RUN porque o pacote prebuilt/modelo não estão no repositório e não há Unity runner nesta sessão.


## Lacunas funcionais confirmadas — auditoria 29/12/2026
- `TrainingSessionController` instancia atualmente apenas o detector da mão líder; o contador/evento exposto é de candidatos a jab.
- `PunchMotionDetector` é genérico e aceita mão esquerda/direita, mas o detector da mão traseira ainda não está conectado à sessão; cross e sequências de combinações ainda não estão implementados.
- `SwitchStance()` alterna manualmente Orthodox ↔ Southpaw; não existe classificação automática de base nem um modo `Switch` autônomo.
- Os eventos representam candidatos geométricos de extensão/retorno do cotovelo, não validação de técnica, potência, velocidade do punho ou impacto.
- Próxima implementação segura: dois detectores independentes (lead/rear), classificação de candidatos jab/cross pela base ativa, rastreador temporal de combinações e testes EditMode. Só avançar após Unity/MediaPipe compilarem e os testes serem executados.


## Implementação de reconhecimento lead/rear — 29/12/2026
- Estado: IMPLEMENTED, NOT RUN. Adicionado PunchRecognitionPipeline com detectores independentes para mão dianteira e traseira. Orthodox mapeia esquerda=Jab/direita=Cross; Southpaw mapeia direita=Jab/esquerda=Cross; anatomia dos landmarks permanece inalterada.
- Adicionado PunchCombinationTracker: reconhece apenas a ordem temporal de dois candidatos alternados (Jab-Cross/Cross-Jab) dentro de 1,2 s. Não representa confirmação de impacto, técnica ou qualidade.
- TrainingSessionController expõe contadores separados para Jab, Cross e combinações, além de eventos tipados. O evento legado JabHandDetected permanece.
- Testes escritos em PunchRecognitionPipelineTests.cs: mapeamento orthodox, mapeamento southpaw, Jab-Cross e rejeição de sequência com intervalo excessivo. Testes Unity EditMode ainda NOT RUN; não há Unity Editor nesta sessão.
- Próxima ação: importar MediaPipe completo no Unity 6.3 LTS 6000.3.25f1, compilar, executar EditMode e testar com dados de pose anotados antes de promover candidatos a golpes confirmados.

- Teste adicional escrito para a ordem Cross-Jab (reverse combo); a suíte de pipeline cobre agora Jab-Cross, Cross-Jab, os dois mapas anatômicos e janela temporal. Ainda NOT RUN no Unity.
- Documento de escopo criado em Documentation/PUNCH_RECOGNITION.md para registrar parâmetros, limitações e critérios de validação. Commit anterior: c951be4ba0280d902568707c7baa1cfce47f6512.
- Commit mais recente de documentação e regressão: df2a8dbd951042d5d9e76515b84700cfeb6d7906. Inclui caso Cross-Jab reverso, documentação de escopo/limites e matriz QA atualizada.

- HUD atualizado para exibir contadores separados Jab/Cross/combinações e status tipado de candidatos/combinações; validação visual e funcional em aparelho permanece NOT RUN. Commit: 80bcc09a07e748cc39bea89a2d817f83dd711578.


## Sessão adicional — 2026-12-29 — Onboarding adaptativo e jornada personalizada
- Estado: DOCUMENTAÇÃO DE PRODUTO/ARQUITETURA ATUALIZADA; implementação de código e UI ainda pendente.
- Pedido confirmado pelo usuário: as perguntas iniciais devem moldar as decisões e toda a experiência do STRIKON.
- Decisões formalizadas: questionário adaptativo e condicional; perfil revisável; objetivos priorizados; adaptações e segurança; coach por voz com personalidade adaptativa; avatar RPG e referência física aspiracional em camadas separadas; discursos personalizados de início e encerramento; avaliação e treino bodyweight-first.
- Criado `Documentation/ONBOARDING_AND_PERSONALIZATION.md` com domínios de perguntas, regras de derivação, arquitetura lógica, privacidade, limites de medição e critérios de aceitação. Commit: `96c458a8236f9c3e01dc81d74f5c3835face24ec`.
- Atualizado `Documentation/ARCHITECTURE.md` para ligar onboarding, perfil, avaliação, coach, visuais, plano e RPG. Commit: `d69ab29d2978270a23e9d9431a5203d330ad5b28`.
- Atualizado `Documentation/DECISIONS.md` com as decisões aprovadas. Commit: `0c4b3d6ced540950d68676d7fa7fda9124d3279a`.
- Atualizado `README.md` com as regras e link para a especificação. Commit: `d8609eb809fa223c51ae2e8235c77981ce33d0fa`.
- Testes: nenhuma execução Unity nesta etapa; alterações são documentação. Unity EditMode/PlayMode, builds Android/iOS e testes em aparelho continuam NOT RUN conforme estado anterior.
- Próxima ação exata: implementar os modelos de domínio versionados (`AthleteProfile`, `GoalProfile`, `SafetyAdaptationProfile`, `CoachPersonaProfile`, `AthleteVisualProfile`) e o `OnboardingOrchestrator`; adicionar testes para lógica condicional e derivação do plano antes de construir as telas.


## Sessão adicional — 2026-12-29 — STRIKON LIFE e limites profissionais
- Estado: DECISÃO DE PRODUTO APROVADA; documentação arquitetural publicada. Implementação funcional ainda pendente.
- Decisões do usuário: alcance `both` (saúde esportiva + expansão para saúde integral); alimentação `both` (educação alimentar geral + planos individualizados profissionais em fase posterior); integração com profissionais `later` (fora do MVP).
- Criado `Documentation/STRIKON_LIFE.md`: escopo, limites entre bem-estar e atos profissionais, Anvisa/SaMD, LGPD, módulos, governança de IA, integração profissional futura e critérios de aceitação.
- Atualizados arquitetura, decisões, privacidade e README.
- Diretriz legal: fundador/desenvolvedor não precisa ser nutricionista ou médico para criar o app; não pode oferecer atos profissionais regulamentados como se estivesse habilitado. Prescrição dietética/dietoterapia e assistência nutricional individual exigem nutricionista habilitado. Atividades profissionais de Educação Física exigem análise conforme Lei 9.696/1998.
- Diretriz regulatória: manter MVP no escopo real de bem-estar; não diagnosticar, tratar, reabilitar, fazer triagem clínica ou recomendar exercícios terapêuticos a partir de dor. Funções com finalidade médica podem ser SaMD e exigem enquadramento/regularização antes do lançamento.
- LGPD: dados de saúde são sensíveis; local-first, minimização, finalidade clara, segurança, direitos do titular e consentimento quando aplicável.
- Integração de profissionais no app permanece futura; conteúdos e programas de exercício ainda precisam de revisão qualificada antes do lançamento público.
- Testes/builds Unity: sem alteração nesta sessão; estados permanecem NOT RUN conforme evidências anteriores.
- Próxima ação: implementar modelos de domínio de bem-estar e consentimento, separados do núcleo de treino; depois revisar a matriz de QA e os fluxos de onboarding. Antes de publicar, obter revisão jurídica/regulatória e validação profissional do escopo e conteúdos.


## Atualização de direção — 2026-12-29 — bem-estar como prioridade central
- Nova orientação do produto: o foco primário do STRIKON é o bem-estar da pessoa, mais do que performance, estética, competição ou treino. Boxe e treinamento são módulos opcionais dentro de uma plataforma mais ampla de bem-estar.
- O STRIKON deve oferecer tudo que for possível dentro das regras: hábitos sustentáveis, movimento acessível, mobilidade, equilíbrio, coordenação, alimentação educativa, diário alimentar, receitas gerais, hidratação, sono, recuperação, bem-estar mental não clínico e acompanhamento descritivo.
- A experiência deve servir também a quem não quer lutar, ganhar massa ou mudar a aparência física.
- Gamificação nunca recompensa excesso, privação de sono, desidratação, restrição alimentar, ignorar dor ou treinar além do planejado. Descanso e pausas são resultados saudáveis, não falhas.
- Atualizada a filosofia central em README, ARCHITECTURE, DECISIONS e STRIKON_LIFE. Nenhum código funcional ou teste foi alterado nesta etapa.
- Próxima etapa: refletir essa filosofia no onboarding e nos modelos de domínio, permitindo objetivos primários de bem-estar não esportivo e jornadas sem boxe.
