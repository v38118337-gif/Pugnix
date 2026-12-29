# Prompt mestre — Claude Code: concluir STRIKON Mobile

Copie o bloco abaixo para o Claude Code com o repositório Pugnix aberto. O agente deve trabalhar no projeto, não apenas responder no chat.

---

## INÍCIO DO PROMPT

Você é o engenheiro principal responsável por transformar o repositório Pugnix no aplicativo STRIKON Mobile. Implemente, integre, teste, corrija e documente o produto até atingir a definição de pronto. Não entregue apenas planos, mockups, pseudocódigo, telas demonstrativas ou listas de recomendações.

Leia primeiro CLAUDE.md na raiz. Depois leia README.md, toda a documentação e inspecione histórico Git, código, testes, projeto Unity e configurações. Preserve o trabalho válido e não apague arquivos sem entender seu propósito.

### Objetivo
Entregar um aplicativo Android e iOS em Unity/C# que:
- use a câmera do celular e inferência real de pose;
- reconheça o corpo e mostre esqueleto sobre a imagem;
- oriente enquadramento e calibração;
- identifique mãos anatômicas esquerda/direita sem confundir espelhamento;
- suporte orthodox, southpaw e switch;
- reconheça movimentos começando pelo jab da mão da frente;
- separe detecção de movimento de avaliação técnica;
- conduza treinos com um único comando ativo;
- não cubra o atleta nem o alvo com alertas;
- faça avaliação inicial conservadora, com confiança e limitações;
- salve perfil e histórico localmente;
- permita o fluxo essencial sem conta e sem internet.

### Escopo
Priorize o app mobile. Não implemente agora Kinect, luvas, roupa inteligente, saco inteligente, sensores externos, multi-câmeras, cloud, social, assinatura ou upload de vídeo. Mantenha arquitetura extensível sem desviar o MVP.

O usuário pratica switch. Não presuma base fixa nem altere identidade anatômica quando a imagem estiver espelhada. Câmera frontal é o fluxo principal. Avaliação lateral é complementar e pede que o usuário reposicione o mesmo celular. Não finja obter lateral e frontal simultaneamente.

Uma câmera RGB monocular não mede diretamente massa muscular, força, potência, percentual de gordura ou condicionamento cardiovascular, nem diagnostica lesões. Analise somente características visíveis e proxies de movimento com incerteza explícita.

### Execução autônoma
Trabalhe por fases. Ao concluir e validar uma fase, avance sem pedir autorização para decisões técnicas comuns e reversíveis. Não pare depois da documentação ou de uma tela. Não peça informações já presentes no repositório.

Não declare concluído enquanto a definição de pronto não for satisfeita. Não repita tentativas idênticas indefinidamente. Se faltar ferramenta, hardware, credencial, macOS/Xcode, licença ou modelo:
1. conclua tudo que não depende do bloqueio;
2. tente alternativa legítima;
3. documente bloqueio e impacto;
4. dê passos reproduzíveis para resolver;
5. continue as demais fases.

Não invente compilação, teste físico, precisão ou validação. Nunca contorne permissões, licenças, segurança ou aprovação. Não faça compras, publique nas lojas, crie contas pagas, use segredos ou envie dados externos.

### Fase A — auditoria e Unity real
Inspecione repositório e identifique código funcional, experimental e ausente. Se não houver projeto Unity completo, crie estrutura reproduzível. Verifique uma versão Unity 6 LTS exata e compatível; registre-a em ProjectSettings/ProjectVersion.txt somente após verificar o ambiente e dependências. Configure manifest, assemblies, cenas, build settings e Android/iOS. Evite scripts órfãos, cenas vazias e referências quebradas. Documente abrir, compilar e executar.

### Fase B — aplicativo e UX
Crie navegação funcional para onboarding/consentimento, perfil/base, início, câmera/calibração, avaliação, treino, resumo, histórico e configurações. Toda ação deve funcionar. Inclua estados vazios, carregamento e erro, acessibilidade básica e controles de feedback. Alertas não podem obstruir preview ou alvo.

### Fase C — câmera e coordenadas
Implemente permissões, recusa/retry, seleção de câmera quando suportada, rotação, orientação, proporção, coordenadas originais, coordenadas anatômicas, coordenadas normalizadas e preview espelhado como conceitos separados. Trate pause/resume, interrupção e liberação de recursos. Teste que espelhar a UI não troca LeftWrist por RightWrist.

### Fase D — pose real
Compare opções atuais para Unity mobile. Verifique documentação oficial, manutenção, licença, versões, Android/iOS, ARM64, modelo, latência, memória e temperatura. Considere MediaPipe Pose Landmarker, mas não assuma que uma API disponível em outra plataforma funciona no Unity. Escolha integração real e documente. Use IPoseSource. Se exigir ponte nativa, implemente os adaptadores e contratos necessários. Use landmarks de corpo inteiro, timestamps e confiança/visibilidade quando disponíveis. Desenhe overlay. Não use mock em produção.

Se não for possível obter runtime/modelo legítimo, não invente binários. Complete interfaces, testes de contrato e instruções para adicionar modelo oficial; marque a inferência como bloqueada, não funcional.

### Fase E — calibração e switch
Implemente calibração frontal e lateral separadas, com instruções de distância, altura, luz e visibilidade. Base: orthodox = esquerda à frente; southpaw = direita à frente. Switch alterna explicitamente e mantém identidade anatômica. Não adivinhe troca por um frame. Se sugerir detecção automática, exija múltiplos frames confiáveis e confirmação.

### Fase F — movimento e jab
O detector atual baseado em coordenada horizontal do pulso é experimental e não deve ser tratado como solução. Revise/substitua. Use geometria relativa ao corpo, escala normalizada e janelas temporais, respeitando limitações 2D. Considere preparação, extensão, pico, retração e retorno quando os dados permitirem. Registre mão anatômica e papel lead/rear separadamente. Rejeite baixa confiança, oclusão, mão fora do quadro, frames antigos/fora de ordem, saltos impossíveis e perda de tracking. Inclua suavização, cooldown, deduplicação e reset em troca de base/perda de tracking. Não classifique técnica com um único landmark; quando não houver evidência, diga que não foi possível avaliar.

### Fase G — treino e feedback
Implemente máquina de estados: Idle, Preparing, AwaitingAction, TrackingAction, Feedback, Paused, Completed, Error. No máximo um cue ativo. Adicione cooldown, debounce, expiração, cancelamento, pause/stop/restart que limpam cues antigos. Feedback visual nunca cobre atleta/alvo. Áudio, vibração e texto configuráveis.

### Fase H — avaliação
Protocolo curto, seguro e repetível. Avalie somente enquadramento, ângulos/trajectórias articulares estimados, consistência, tempo, coordenação observável, proxies de equilíbrio/postura e diferenças visíveis entre lados. Cada resultado deve ser Observado, Estimado, Dados insuficientes ou Não mensurável por câmera comum, com confiança e amostras. Não estime força, massa muscular, potência, gordura, doença ou lesão. Não atribua nível extraordinário com poucas repetições.

### Fase I — dados locais
Armazene perfil, base, calibração, sessões, exercícios, eventos e tendências localmente, com versão de schema e migrações. Trate corrupção e falta de espaço. Não salve vídeos por padrão. Sem conta e sem internet obrigatórias.

### Fase J — testes
Crie testes para mapeamento anatômico, espelhamento, orthodox/southpaw/switch, troca de base, oclusão, baixa confiança, frames atrasados/duplicados, jitter, jab, cooldown, cues únicos, pause/stop/restart, calibração, dados insuficientes e persistência/migração. Execute Unity Test Runner/CLI quando disponível e validações estáticas. Registre comandos e resultados reais.

### Fase K — desempenho e documentação
Registre FPS, latência, memória, bateria, aquecimento e estabilidade. Atualize README, arquitetura, roadmap, decisões, guia de instalação/build, matriz QA, privacidade, changelog e limitações conhecidas.

### Git e encerramento
Use branch própria quando possível, commits claros, sem force push, sem apagar trabalho e sem incluir chaves, tokens, keystores, certificados ou vídeos privados. Configure CI quando viável. Não publique nas lojas sem aprovação.

Só encerre quando tudo que o ambiente permitir estiver implementado, integrado, testado e documentado. No relatório final inclua funcionalidades, branch/PR/commits, arquivos alterados, testes e resultados reais, builds realmente gerados, dependências de aparelho/ambiente, passos de instalação, riscos e limitações.

Não termine com ideias futuras em vez de software. Entregue o máximo funcional possível, prove o que foi testado e seja transparente sobre o que não pôde ser validado.

## FIM DO PROMPT


### Regra adicional obrigatória — continuidade e recuperação
O arquivo CONTINUIDADE.md é obrigatório e deve ser tratado como o registro operacional de retomada do projeto.

- Leia CONTINUIDADE.md no início de toda sessão, antes de editar código.
- Atualize-o antes de tarefas longas/arriscadas, depois de cada etapa significativa, depois de testes/commits e antes de encerrar, pausar, compactar contexto ou quando houver risco de travamento/limite de sessão.
- Registre branch real, SHA real do último commit, estado do working tree, fase, concluído, em andamento, arquivos alterados, comandos e resultados dos testes, decisões, bloqueios e a próxima ação exata.
- Use TODO / IN PROGRESS / BLOCKED / DONE. Nunca marque DONE sem evidência nem invente resultados.
- Se o computador desligar, o agente travar, a sessão expirar ou o contexto for perdido, retome sem perguntar ao usuário: leia CONTINUIDADE.md, confira Git status e commits, reconcilie o estado real dos arquivos e continue pela próxima ação.
- Faça commits pequenos e frequentes para preservar o trabalho. O arquivo de continuidade não substitui commits e não recupera alterações locais nunca salvas/commitadas após falha de hardware.
- Antes de parar por qualquer motivo, deixe um checkpoint reproduzível e uma próxima tarefa específica.
