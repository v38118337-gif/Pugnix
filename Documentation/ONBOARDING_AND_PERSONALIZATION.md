# STRIKON — Onboarding e personalização da jornada

## Status
- Estado: DECISÃO DE PRODUTO APROVADA; implementação de telas e lógica ainda pendente.
- Escopo: questionário inicial como mecanismo que configura a experiência inteira, e não como cadastro isolado.
- Regra: não fixar avatar, físico-alvo, tom do treinador, bateria de testes ou plano antes de interpretar as respostas do atleta.

## Princípio central

O onboarding é o motor de personalização do STRIKON:

`Respostas → AthleteProfile → GoalProfile → SafetyProfile → CoachProfile → VisualProfile → AssessmentPlan → TrainingPlan → RPGProgression`

Cada decisão deve ter origem rastreável: resposta explícita, observação validada, preferência editável ou recomendação do sistema. O aplicativo não deve transformar suposições em fatos.

## Etapas da experiência

1. Apresentação do STRIKON e explicação do que o sistema pode e não pode avaliar.
2. Questionário adaptativo: perguntas aparecem conforme as respostas anteriores; não sobrecarregar com perguntas irrelevantes.
3. Resumo do perfil: apresentar o que foi entendido e permitir corrigir respostas.
4. Definição de objetivos e prioridades.
5. Configuração do treinador por voz e do estilo de comunicação.
6. Criação do avatar RPG e escolha da visualização física aspiracional.
7. Avaliação inicial sem máquinas ou equipamentos, com versões adaptadas e possibilidade de pular/adiar tarefas.
8. Geração do plano inicial e apresentação da primeira missão.

## Domínios do questionário

### A. Contexto e experiência
- Faixa etária adequada ao uso do produto; se menor, aplicar salvaguardas e consentimentos apropriados.
- Experiência com exercícios e boxe (nenhuma, iniciante, intermediária, avançada).
- Rotina atual, frequência disponível e duração realista das sessões.
- Espaço disponível e condições para posicionar o celular.
- Preferência por instruções visuais, faladas, textuais ou combinadas.

### B. Objetivos
Permitir múltiplos objetivos e ordenação de prioridades:
- aprender boxe do zero;
- melhorar técnica, defesa, movimentação e coordenação;
- melhorar resistência e condicionamento;
- desenvolver força e resistência muscular usando peso corporal;
- melhorar mobilidade, equilíbrio e controle corporal;
- criar consistência e estabelecer uma rotina;
- objetivo estético/visual pessoal, descrito pelo próprio atleta.

Perguntar o que é mais importante agora e o que pode ficar para uma fase posterior. Não pressupor que todos querem emagrecer, ganhar massa ou competir.

### C. Segurança, acessibilidade e adaptação
Perguntar de forma clara e não diagnóstica sobre limitações atuais relevantes para escolher movimentos: dor durante movimento, lesão em recuperação, restrições orientadas por profissional, dificuldade de equilíbrio, mobilidade limitada, necessidades de acessibilidade e movimentos que a pessoa não consegue ou não deseja executar. Permitir informar "prefiro não responder" e atualizar o perfil depois.

As respostas servem para excluir/adaptar exercícios e recomendar avaliação profissional quando apropriado; não produzir diagnóstico nem classificar risco médico. Se houver dor, tontura, falta de ar incomum ou mal-estar durante o treino, orientar parar.

### D. Preferências de treino
- Modalidades de interesse: movimento de cabeça, footwork, técnica de golpes, defesa, cardio, força/calistenia, mobilidade e coordenação.
- Treino curto ou longo; ritmo gradual ou desafiador.
- Preferência por sessões guiadas, livres, missões ou combinação.
- Dias e frequência desejados.
- Exercícios que gosta, não gosta ou precisa adaptar.

### E. Treinador por voz
Perguntar como a pessoa prefere ser orientada: calmo, encorajador, direto, exigente, técnico, descontraído ou combinação. Perguntar também frequência de falas, nome/apelido opcional e se prefere voz mais/menos expressiva.

A personalidade final é adaptativa: usa a preferência declarada como base e ajusta a intervenção ao contexto da sessão. Nunca humilhar, culpabilizar, pressionar a ignorar dor ou interpretar silêncio como consentimento.

### F. Visualização e motivação
Oferecer duas visualizações complementares:
1. Avatar RPG humanoide, que evolui visualmente com marcos reais e itens/conquistas desbloqueados.
2. Representação física aspiracional, configurada a partir do objetivo que o atleta descreve e das preferências visuais que seleciona.

Perguntar que tipo de resultado visual deseja representar, sem exigir foto corporal. A imagem é referência motivacional, não previsão, promessa ou padrão obrigatório. Não inferir composição corporal, peso, percentual de gordura ou aparência futura por câmera. Não usar manipulação que envergonhe o corpo atual. Permitir editar, ocultar ou remover a visualização a qualquer momento.

## Como as respostas moldam o produto

| Resposta/perfil | Decisão derivada |
|---|---|
| Sem experiência | Linguagem introdutória, demonstrações lentas, vocabulário explicado e movimentos básicos |
| Experiência avançada | Avaliação técnica mais detalhada, sem presumir capacidade física |
| Objetivo principal boxe | Priorizar guarda, base, jab/cross, defesa, cabeça e footwork |
| Objetivo principal condicionamento | Priorizar testes submáximos e progressão gradual de cardio |
| Objetivo força/calistenia | Selecionar exercícios de peso corporal e variações acessíveis |
| Mobilidade/equilíbrio limitados ou adaptação solicitada | Filtrar movimentos, oferecer alternativas e reduzir exigência de amplitude/apoio |
| Pouco tempo disponível | Sessões curtas e missões compatíveis |
| Preferência por poucas falas | Cues breves e conversação concentrada no início/final |
| Preferência por treinador exigente | Tom mais direto, mantendo respeito, segurança e limites |
| Objetivo visual escolhido | Configurar referência visual e marcos realistas, sem prometer resultado |
| Nenhum acessório | Experiência integral com celular e peso corporal; acessórios nunca são requisito |

As regras são recomendações iniciais e devem ser revisáveis pelo atleta. A avaliação real pode ajustar o plano, mas não sobrescrever preferências e restrições silenciosamente.

## Avaliação inicial derivada do perfil

O plano de avaliação é gerado após o questionário. Todos os testes básicos devem ser sem máquinas, pesos ou acessórios, usando apenas o corpo, espaço seguro e celular. O sistema escolhe uma bateria curta e progressiva, com alternativas em pé, sentado ou com apoio quando apropriado.

Capacidades que podem ser avaliadas com protocolos adequados:
- mobilidade observável;
- equilíbrio e controle corporal;
- coordenação;
- resistência muscular submáxima por movimentos apropriados;
- tolerância ao esforço por protocolo leve e progressivo, combinando tempo/repetições e percepção relatada;
- fundamentos técnicos de boxe.

Não inferir força máxima, VO2 máximo, composição corporal, massa muscular, gordura corporal ou potência de impacto pela câmera. Não transformar velocidade aparente em condicionamento cardiovascular. Resultados devem ser rotulados Observado, Estimado, Dados insuficientes ou Não mensurável; informar confiança e limitações. Testes máximos não são requisito de onboarding.

## Ritual de início e encerramento

### Primeiro treino
O discurso inicial deve ser composto com o objetivo, experiência, disponibilidade e estilo de comunicação declarados pelo atleta. Explicar que o STRIKON acompanha a jornada, que progresso é individual e que consistência e segurança importam mais que comparação.

### Todo encerramento
O coach pergunta por voz como o atleta está se sentindo. O relatório combina:
- resposta subjetiva pós-treino;
- dados efetivamente observados na sessão;
- comparação válida com sessões anteriores;
- pontos fortes e uma ou duas prioridades de melhoria;
- XP, missão e progresso RPG;
- próximo passo sugerido.

Se não houver dados suficientes ou comparação confiável, dizer isso explicitamente. Não inventar elogios, métricas, recordes ou correções.

Ao final, reapresentar a visualização aspiracional e o avatar como lembrete do objetivo escolhido, com discurso adaptado. O ritual pode ser reduzido, silenciado ou desativado pelo atleta.

## Arquitetura lógica sugerida

- `OnboardingOrchestrator`: fluxo condicional de perguntas e etapas.
- `QuestionDefinition`: ID estável, tipo, opções, condição de exibição, domínio, validade e versão.
- `AthleteProfile`: respostas explícitas e preferências.
- `GoalProfile`: objetivos priorizados e critérios definidos pelo atleta.
- `SafetyAdaptationProfile`: restrições declaradas e adaptações permitidas.
- `CoachPersonaProfile`: tom base, frequência, estilo de feedback e regras de segurança.
- `AthleteVisualProfile`: configuração do avatar e da referência aspiracional, consentimentos e visibilidade.
- `AssessmentPlanGenerator`: seleciona somente testes compatíveis com o perfil.
- `TrainingPlanGenerator`: organiza modalidades, nível inicial, duração e progressão.
- `SessionConversationManager`: coordena fala, escuta e relatórios de início/fim.
- `ProgressionEngine`: atualiza XP, níveis e atributos apenas com eventos validados.

Persistir versões do questionário e a origem de cada atributo derivado. Permitir editar respostas e recalcular apenas decisões afetadas. Dados pessoais e de treino ficam local-first; áudio bruto não é armazenado por padrão. Processamento em nuvem, se houver, exige consentimento claro e controles próprios.

## Critérios de aceitação

- O atleta consegue concluir onboarding sem equipamento e sem fornecer foto corporal.
- Perguntas condicionais não exibem questões irrelevantes.
- Antes de iniciar testes, o atleta pode revisar e corrigir seu perfil.
- O plano muda de forma verificável quando objetivos, disponibilidade ou adaptações mudam.
- O avatar e a referência física são distintos e ambos opcionais/editáveis.
- O tom do treinador respeita a preferência declarada e se adapta sem humilhar ou pressionar.
- Todo treino pode ser pausado e encerrado por voz ou controle visual.
- Relatórios só mencionam dados medidos ou informados; incerteza é explícita.
- Nenhum teste exige máquina, peso, luva, saco ou sensor externo.
- Questionário, perfil e plano funcionam offline; recursos de voz e visão informam claramente eventuais dependências de plataforma.

## Próxima implementação
Criar os modelos de domínio e o fluxo de onboarding versionado antes de desenhar todas as telas. Em seguida, implementar telas de apresentação, perguntas condicionais, revisão do perfil, configuração visual/coach e geração de plano inicial. Integrar cada tela à UI Unity existente depois de confirmar o projeto e executar testes automatizados.
