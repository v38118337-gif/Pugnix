# STRIKON LIFE — escopo, limites profissionais e arquitetura

## Decisões aprovadas — 2026-12-29

- Alcance: **both** — saúde esportiva no primeiro núcleo e expansão gradual para saúde integral.
- Alimentação: **both** — educação alimentar geral e, em fase posterior, planos individualizados elaborados por nutricionistas habilitados.
- Integração de profissionais no produto: **later** — não construir marketplace, teleconsulta ou painel profissional no MVP.
- A decisão de adiar a integração comercial não elimina a necessidade de revisão técnica e jurídica qualificada antes do lançamento de funcionalidades sensíveis.
- O fundador/desenvolvedor não precisa possuir registro profissional de saúde para desenvolver a plataforma. O produto não pode, porém, apresentar o fundador, a IA ou a empresa como substitutos de profissionais regulamentados.

## Objetivo do STRIKON LIFE

O STRIKON é, прежде de tudo, uma plataforma de bem-estar. Treinamento esportivo é uma das ferramentas disponíveis, não o propósito superior do produto. A prioridade é ajudar pessoas a construir hábitos sustentáveis, cuidar do corpo e da mente, melhorar a qualidade de vida e encontrar uma relação saudável com movimento, alimentação, descanso e autocuidado — sem assumir funções clínicas indevidas.

A experiência deve ser útil mesmo para quem não pratica boxe, não busca hipertrofia e não tem objetivo estético. Objetivos de bem-estar podem incluir mais disposição, mobilidade, equilíbrio, coordenação, sono regular, alimentação mais consciente, hidratação, redução do sedentarismo, saúde social e consistência. Nenhuma dessas metas deve ser subordinada a ranking, aparência física ou competição.\n\nA evolução será gradual:
1. Núcleo esportivo: treino, carga, pausas, recuperação percebida, sono, hidratação e educação de hábitos.
2. Saúde integral de bem-estar: educação alimentar, diário de refeições, receitas gerais, organização de compras, bem-estar e histórico voluntário.
3. Serviços profissionais: integração futura com nutricionistas, médicos e profissionais de Educação Física, com credenciais verificadas, escopo de atuação, consentimento e responsabilidade claramente definidos.

## Limites de funcionalidade por fase

### Permitido como produto de bem-estar, sujeito à revisão jurídica do escopo concreto

- Diário alimentar com registro manual ou assistido por imagem/voz, sempre permitindo correção pelo usuário.
- Conteúdo educativo geral sobre grupos alimentares, leitura de rótulos, variedade, cultura alimentar e hábitos.
- Receitas gerais e ideias de refeições não apresentadas como prescrição individual ou terapêutica.
- Organização de compras e preferências alimentares.
- Registro voluntário de água, sono, descanso, humor, esforço percebido e hábitos.
- Gráficos descritivos de dados inseridos pelo usuário, sem diagnóstico ou conclusão clínica.
- Informações gerais sobre recuperação, aquecimento, hidratação e prática segura.
- Programas de condicionamento/fitness baseados em objetivos de bem-estar, com escopo e revisão profissional apropriados.

### Exige profissional habilitado ou análise regulatória antes de disponibilizar

- Prescrição de dieta individualizada, dietoterapia ou assistência nutricional individual.
- Prescrição individualizada de suplementos.
- Avaliação nutricional ou orientação clínica apresentada como atendimento.
- Prescrição/avaliação profissional de exercício físico individualizado quando configurar exercício de atividade profissional regulamentada.
- Diagnóstico, prevenção, tratamento, reabilitação, triagem clínica ou monitoramento destinado a decisões clínicas.
- Recomendações de exercícios para tratar dor, lesão ou doença.
- Interpretação clínica de sinais vitais ou alertas de doença baseados em sensores.
- Qualquer funcionalidade cujo uso pretendido possa enquadrá-la como Software como Dispositivo Médico (SaMD).

A Lei nº 8.234/1991 reserva atividades profissionais de Nutrição, incluindo assistência e educação nutricional e planejamento dietético, a nutricionistas habilitados. A Lei nº 9.696/1998 regula o exercício profissional da Educação Física. O desenho de cada recurso deve ser revisado à luz da finalidade real, não apenas do nome ou de um aviso legal.

## Anvisa e finalidade pretendida

A RDC Anvisa nº 657/2022 exclui softwares de bem-estar do escopo de regularização como SaMD, mas softwares destinados a finalidades médicas podem exigir regularização. A classificação depende da finalidade pretendida, entradas, saídas, alegações, fluxo decisório e impacto clínico.

Regras de produto:
- Descrever o STRIKON LIFE como plataforma de bem-estar/fitness apenas enquanto suas funções e alegações realmente permanecerem nesse escopo.
- Não usar disclaimers para tentar descaracterizar uma função que, na prática, diagnostica, trata, previne, reabilita ou apoia decisões clínicas.
- Antes de lançar funções de saúde que avaliem sintomas, interpretem sinais fisiológicos ou recomendem ações clínicas, realizar análise regulatória específica e consultar a Anvisa quando necessário.
- Não converter relatos de dor em diagnóstico nem gerar exercícios terapêuticos automaticamente.
- Registrar sintomas voluntariamente informados apenas para contexto/histórico, sem inferir doença; mensagens universais de emergência devem ser conservadoras e não diagnósticas.

## Segurança, recuperação e descanso

- O Recovery Lock é um mecanismo de planejamento de carga e descanso esportivo, não uma certificação de aptidão médica.
- Tempos de descanso devem ser configuráveis por modalidade, volume, intensidade e histórico, e validados por profissional de Educação Física antes do lançamento público.
- Não liberar automaticamente sessões intensas apenas porque um temporizador terminou.
- O sistema pode recomendar descanso adicional diante de fadiga relatada ou carga acumulada, mas não declarar que o usuário está clinicamente recuperado.
- Não bloquear acesso a orientações de emergência nem impedir o usuário de encerrar o treino.
- Sintomas graves exigem interrupção e orientação para buscar atendimento de emergência; o app não deve afirmar que detecta ou exclui emergências.

## Modelo de dados e módulos

- `LifeProfile`: preferências e metas gerais de bem-estar.
- `NutritionJournal`: registros alimentares declarados pelo usuário, origem e grau de incerteza.
- `FoodEducationLibrary`: conteúdo editorial geral com fontes, revisão e data.
- `RecipeCatalog`: receitas gerais, ingredientes, alergênicos conhecidos e ressalva de variação de porções.
- `HydrationJournal`: registro voluntário, sem prescrição clínica universal.
- `SleepJournal`: duração/qualidade autorrelatadas e tendências descritivas.
- `RecoveryProfile`: carga esportiva, descanso e fadiga percebida.
- `ProfessionalPlanAdapter` (futuro): recebe plano assinado/atribuído por profissional verificado; não gera prescrição por IA.
- `ProfessionalCredentialRegistry` (futuro): verificação de registro e escopo de atuação.
- `HealthDataConsentManager`: consentimentos específicos, finalidade, revogação e compartilhamento.
- `SafetyPolicyEngine`: regras de produto não clínicas, separadas do coach, avatar e gamificação.

Cada dado deve guardar origem (usuário, sensor, importação ou profissional), horário, unidade, confiança quando aplicável e se é relato ou medição. Estimativas de imagem devem ser identificadas como estimativas e nunca substituir confirmação do usuário.

## Privacidade e LGPD

Dados referentes à saúde são dados pessoais sensíveis. Aplicar:
- finalidade específica, necessidade e minimização;
- consentimento específico e destacado quando essa for a base legal aplicável;
- transparência sobre coleta, uso, retenção, compartilhamento e exclusão;
- criptografia em trânsito e em repouso, controle de acesso e trilha de auditoria;
- processamento local por padrão sempre que viável;
- separação entre dados de saúde, analytics, marketing e perfil comercial;
- não vender dados de saúde nem usá-los para publicidade comportamental;
- permitir acesso, correção, exportação e exclusão conforme direitos aplicáveis;
- retenção mínima e exclusão segura;
- avaliação de impacto à proteção de dados quando o risco justificar.

Consentimento não substitui outras obrigações legais, segurança técnica ou eventual necessidade de regularização.

## Governança de conteúdo e IA

- Conteúdo alimentar deve indicar fonte, data de revisão e responsável editorial.
- Conteúdo sobre saúde deve passar por revisão qualificada antes da publicação.
- IA pode resumir registros, explicar conteúdo aprovado e ajudar a organizar hábitos; não pode se apresentar como médico, nutricionista ou fisiologista.
- IA não deve inventar calorias, macros ou porções a partir de imagem sem indicar incerteza e solicitar confirmação.
- Não prescrever dietas restritivas, dietoterapia, suplementos ou estratégias de perda rápida de peso.
- Não usar culpa, vergonha corporal, competição ou punição por alimentação.
- O RPG não recompensa restrição alimentar, perda de peso rápida, desidratação ou treino excessivo.
- Recomendações devem respeitar idade, acessibilidade, cultura, orçamento e preferências, sem inferir condições clínicas.

## Integração profissional futura

A fase profissional será posterior ao MVP. Quando iniciada:
- verificar registro ativo no conselho competente e identidade do profissional;
- confirmar escopo de atuação e jurisdição;
- obter consentimento explícito para compartilhamento;
- distinguir claramente conteúdo do app, recomendações automatizadas e prescrição do profissional;
- preservar autoria, versão, data, validade e histórico do plano;
- criar fluxo de correção, revogação e encerramento do vínculo;
- avaliar requisitos de teleatendimento, responsabilidade técnica, prontuário e proteção de dados.

## Critérios de aceitação

- Nenhuma tela apresenta a IA como profissional de saúde.
- O diário alimentar não é rotulado como avaliação nutricional.
- Receitas e conteúdo geral não são apresentados como dieta individual prescrita.
- Não existe prescrição clínica ou de suplementos no MVP.
- Registros de saúde têm consentimento, finalidade, exportação e exclusão documentados.
- O usuário pode corrigir registros assistidos por IA.
- Funções potencialmente clínicas ficam bloqueadas até análise regulatória e revisão profissional.
- Os módulos de saúde não podem substituir nem sobrepor o Safety Controller.
- O produto não afirma que ausência de alertas significa ausência de risco.

## Fontes legais e regulatórias de referência

- Lei nº 8.234/1991 — profissão de nutricionista: https://www.planalto.gov.br/ccivil_03/leis/1989_1994/l8234.htm
- Lei nº 9.696/1998 — profissão de Educação Física: https://www.planalto.gov.br/ccivil_03/leis/l9696.htm
- Lei nº 13.709/2018 — LGPD: https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709.htm
- RDC Anvisa nº 657/2022 — software como dispositivo médico: https://www.gov.br/anvisa/pt-br/assuntos/produtosparasaude/temas-em-destaque/software-como-dispositivo-medico
- Perguntas e Respostas SaMD — Anvisa (consultar versão vigente): https://www.gov.br/anvisa/pt-br/assuntos/noticias-anvisa/2026/anvisa-publica-nova-versao-de-perguntas-e-respostas-sobre-software-como-dispositivo-medico

> Esta especificação é uma diretriz de produto e engenharia, não um parecer jurídico. O enquadramento final depende das funções implementadas, alegações, operação e modelo de negócio.


## Princípio central de produto — bem-estar primeiro

- O sucesso do STRIKON é medido pela capacidade de apoiar bem-estar sustentável e autonomia do usuário, não por volume de treino, calorias gastas, peso perdido ou tempo de uso.
- O app deve atender usuários com objetivos não esportivos e oferecer caminhos de baixo impacto, mobilidade, pausas, educação e hábitos, sem exigir boxe.
- A gamificação nunca recompensa excesso de treino, privação de sono, restrição alimentar, desidratação, dor ignorada ou metas estéticas extremas.
- O descanso e a escolha de não treinar são comportamentos válidos; o sistema não aplica culpa, punição ou perda de progresso por pausas justificadas.
- Alimentação é tratada com neutralidade e respeito cultural/econômico; sem moralizar alimentos, constranger o corpo ou estimular restrição.
- Bem-estar mental significa apoio a hábitos e autorrelato, não diagnóstico, psicoterapia ou tratamento de transtornos.
- Segurança, acessibilidade, privacidade, transparência e autonomia prevalecem sobre engajamento e retenção.
- Explorar toda funcionalidade compatível com o escopo de bem-estar e a legislação aplicável. Se uma ideia exigir habilitação, supervisão profissional ou regularização sanitária, manter fora do MVP até cumprir os requisitos.
