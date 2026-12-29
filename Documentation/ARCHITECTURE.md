# Arquitetura inicial

## Princípio

Separar renderização/UX, captura, inferência de pose e avaliação de movimento. Unity é o runtime comum de Android e iOS. A lógica de análise não deve depender do avatar.

## Fluxo atual

`CameraPreviewController` captura vídeo → implementação concreta de `IMediaPipePoseRunner` recebe a textura → `MediaPipePoseSource` converte resultados em `PoseFrame` → `TrainingSessionController` encaminha os frames para `PunchMotionDetector` → a sessão atualiza os contadores e eventos.

O núcleo já contém o mapper de 33 landmarks e a fronteira do provedor gerenciado. O runner concreto que chama as APIs nativas do pacote homuler ainda não foi implementado: depende de importar e inspecionar o pacote de release, seus modelos e suas bibliotecas nativas. Portanto não existe inferência real conectada neste momento.

## Base de luta e lateralidade

`BoxingStance` representa a base ativa: `Orthodox`, `Southpaw` ou `Unconfigured`. A base ativa define a mão da frente:
- Ortodoxa: mão esquerda à frente; jab com a esquerda.
- Southpaw: mão direita à frente; jab com a direita.

`HandSide` representa a identidade anatômica (esquerda/direita), enquanto a base determina o papel (frente/trás). Não inferir a mão pelo lado da tela. O mapper MediaPipe preserva a identidade anatômica; espelhamento pertence apenas à apresentação do preview. Ao alternar a base, o detector é recriado para descartar estado anterior.

A sessão exige uma base selecionada antes de iniciar a análise. Para usuários switch, a UI deverá oferecer alternância explícita; não assumir que a troca pode ser inferida apenas pela câmera frontal.

## Contrato de pose

`PoseFrame` guarda coordenadas X/Y normalizadas, origem e transformações definidas pelo runner, e confiança [0,1]. O mapper mantém os primeiros oito índices originais do STRIKON estáveis e acrescenta os outros 25 pontos. MediaPipe tem 33 landmarks; a tabela completa está em `Documentation/MEDIAPIPE_INTEGRATION.md`.

A confiança mapeada é o menor valor disponível entre visibility e presence. Se ambos estiverem ausentes, confiança zero. Não espelhar os dados anatômicos no mapper.

## Detecção experimental

`PunchMotionDetector` identifica um ciclo de extensão e retorno usando o ângulo ombro-cotovelo-punho no plano 2D. Isso não mede potência, alinhamento 3D, rotação, guarda, transferência de peso nem qualidade técnica. Não apresentar candidatos como golpes confirmados.

Antes de liberar pontuação:
- conectar o runner Pose Landmarker real;
- filtrar landmarks por confiança e oclusão;
- normalizar por comprimento do braço e perspectiva;
- validar contra vídeos anotados por treinadores;
- medir precisão, recall e falsos positivos em diferentes corpos, roupas, luzes, bases e orientações de câmera.

## Ciclo de sessão

O controlador inicia o preview e, quando o provedor implementa `IManagedPoseSource`, inicia a inferência com a mesma `WebCamTexture` e informa se a câmera selecionada é frontal. O provedor emite frames de pose ou um frame nulo explícito quando perde o corpo; a apresentação pode mostrar o estado de tracking perdido. Ao encerrar a sessão, para primeiro o provedor e depois a câmera. Trocar provedor durante uma sessão encerra o anterior e inicia o novo. Falhas do provedor não devem ser interpretadas como ausência de golpes: a UI deve exibir estado de inferência indisponível.

## Integração MediaPipe

A decisão, versão candidata, requisitos de pacote nativo, modelo, Android/iOS e próximos passos estão em `Documentation/MEDIAPIPE_INTEGRATION.md`. A fronteira `IMediaPipePoseRunner` mantém namespaces e binários do plugin fora do núcleo. Não adicionar uma dependência UPM Git simples: o repositório fonte não contém todos os binários/modelos de runtime.

## Avatar 3D

Prefab humanoide independente, rig humanoide e Animator. Animações devem ser revisadas por profissional. O avatar demonstra movimentos; não é a fonte da avaliação técnica.


## Onboarding, personalização e jornada do atleta

O questionário inicial é o orquestrador das decisões de produto. Ele gera um perfil explícito e versionado antes de definir treinador, visualizações, avaliação e plano:

AthleteProfile → GoalProfile + SafetyAdaptationProfile → CoachPersonaProfile + AthleteVisualProfile → AssessmentPlanGenerator → TrainingPlanGenerator → ProgressionEngine.

As respostas condicionais determinam quais perguntas e testes são relevantes. O atleta revisa e corrige o resumo antes da avaliação. Preferências e restrições declaradas não podem ser sobrescritas silenciosamente por inferências. A especificação completa está em Documentation/ONBOARDING_AND_PERSONALIZATION.md.

O perfil visual mantém dois elementos separados: avatar humanoide RPG evolutivo e referência física aspiracional escolhida/configurada pelo atleta. A referência não é previsão corporal nem promessa de resultado; não requer foto e pode ser ocultada/editada.

A personalidade do coach é adaptativa, mas parte das preferências declaradas no onboarding. Frequência de falas, tom e nível de exigência devem respeitar o contexto e as regras de segurança. O ritual de início usa objetivos e experiência declarados; o encerramento pergunta como o atleta se sente e resume apenas dados válidos da sessão e do histórico. Sem dados confiáveis, declara insuficiência em vez de inventar progresso.

O onboarding também gera uma avaliação bodyweight-first: sem máquinas, pesos ou acessórios obrigatórios. Testes são selecionados conforme experiência, disponibilidade e adaptações declaradas. A câmera não pode ser usada para inferir massa muscular, gordura corporal, força máxima, VO2 ou diagnóstico.


## STRIKON LIFE — saúde esportiva e saúde integral

O STRIKON LIFE amplia o produto em duas frentes, com implantação gradual: saúde esportiva primeiro e saúde integral em seguida. A decisão de escopo, limites profissionais, privacidade e critérios de lançamento está em `Documentation/STRIKON_LIFE.md`.

Módulos iniciais de bem-estar: `LifeProfile`, `NutritionJournal`, `FoodEducationLibrary`, `RecipeCatalog`, `HydrationJournal`, `SleepJournal`, `RecoveryProfile` e `HealthDataConsentManager`. Eles registram dados declarados, apresentam educação geral e tendências descritivas; não fazem diagnóstico nem prescrição clínica.

Planos alimentares individualizados, dietoterapia e suplementação individualizada ficam fora do MVP e dependem de nutricionista habilitado. A integração profissional será fase posterior. O fato de a integração comercial ser posterior não dispensa revisão qualificada dos conteúdos e programas de exercício antes do lançamento.

O Recovery Lock é um mecanismo esportivo de gestão de carga e descanso, não uma avaliação médica de aptidão ou recuperação clínica. Não usar relatos de dor para diagnosticar ou prescrever exercícios terapêuticos. Funções com finalidade médica exigem análise regulatória específica antes de serem oferecidas.

Dados de saúde são sensíveis: local-first, minimização, consentimento específico quando aplicável, criptografia, transparência, exportação e exclusão. A IA pode organizar e explicar conteúdo revisado, mas não se apresenta como profissional de saúde. Consulte `Documentation/STRIKON_LIFE.md`.


## Princípio de produto: bem-estar primeiro

O STRIKON deve ser projetado como plataforma de bem-estar, não apenas como app de boxe/fitness. Treino é um módulo entre outros. A jornada deve oferecer valor a pessoas cujo objetivo seja qualidade de vida, mobilidade, equilíbrio, coordenação, sono, hidratação, alimentação educativa, recuperação, hábitos e bem-estar mental não clínico. A gamificação e o coach nunca podem incentivar excesso, restrição alimentar, desidratação, ignorar dor ou sacrificar descanso. A prioridade é autonomia e segurança, não engajamento a qualquer custo. Limites regulatórios detalhados em `Documentation/STRIKON_LIFE.md`.
