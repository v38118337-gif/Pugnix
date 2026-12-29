# Decisões técnicas

- Produto: STRIKON (nome provisório).
- Repositório: Pugnix.
- Plataformas: Android e iOS desde o início.
- Motor: Unity 6 LTS + C#.
- Captura inicial: WebCamTexture; poderá ser substituída por adaptadores nativos.
- Visão computacional: interface IPoseSource; MediaPipe será avaliado e integrado em etapa própria.
- Dados: local-first; sincronização opcional em fase posterior.
- Privacidade: vídeo processado localmente por padrão, sem upload sem consentimento explícito.
- Qualidade: não apresentar nota técnica como confiável antes de validação com treinadores e dados anotados.


## Decisões de experiência — 2026-12-29
- O questionário inicial molda a experiência inteira: objetivos, nível, adaptações, avaliação, plano de treino, coach por voz, visualização e progressão RPG.
- O questionário será adaptativo/condicional; o atleta revisa e pode corrigir o perfil antes de iniciar testes.
- Avaliação e treinamento básicos são bodyweight-first: nenhum equipamento, máquina, peso ou acessório é requisito.
- A experiência visual inclui duas representações distintas: avatar RPG evolutivo e referência física aspiracional configurada a partir do objetivo declarado pelo atleta. A referência é motivacional, não promessa ou previsão corporal, e não exige foto.
- O treinador por voz tem personalidade adaptativa, respeitando a preferência declarada, o contexto e limites de segurança.
- Discurso inicial e conversa de encerramento são personalizados pelo perfil; o encerramento pergunta como o atleta se sente e usa apenas métricas observadas/relatadas válidas.
- Nenhuma resposta ou inferência pode criar diagnóstico médico ou medições que a câmera não sustenta. Dados insuficientes devem ser apresentados como tais.
- Especificação: Documentation/ONBOARDING_AND_PERSONALIZATION.md.


## STRIKON LIFE — decisões aprovadas em 2026-12-29
- Escopo aprovado: **both** — saúde esportiva e, com expansão gradual, saúde integral.
- Alimentação aprovada: **both** — educação alimentar geral no produto e planos individualizados profissionais em fase posterior.
- Integração com médicos, nutricionistas e profissionais de Educação Física: **later** — não construir marketplace, teleconsulta ou painel profissional no MVP.
- O fundador não precisa ter registro profissional para desenvolver a plataforma; o produto não poderá oferecer como serviço próprio atos profissionais regulamentados sem profissionais habilitados.
- MVP pode incluir diário alimentar, receitas gerais, educação alimentar, hidratação, sono e hábitos, sem prescrição dietética, dietoterapia ou suplementação individualizada.
- Conteúdos e programas de exercício precisam de revisão profissional adequada antes do lançamento; integração profissional dentro do app fica para fase posterior.
- Funções de bem-estar devem permanecer claramente separadas de diagnóstico, tratamento, reabilitação, prevenção clínica e monitoramento médico. Qualquer função potencialmente SaMD exige análise regulatória prévia.
- Dados de saúde são sensíveis pela LGPD; aplicar minimização, consentimento e controles adequados, local-first, segurança e direitos do titular.
- Especificação e limites: `Documentation/STRIKON_LIFE.md`.


## Princípio central — bem-estar acima de desempenho
- O STRIKON é uma plataforma de bem-estar; esporte e treinamento são meios opcionais, não o objetivo superior.
- A experiência deve apoiar qualidade de vida, hábitos sustentáveis, movimento acessível, alimentação educativa, sono, hidratação, recuperação, mobilidade e bem-estar mental não clínico.
- Não condicionar valor ou progressão à estética, perda de peso, calorias, competição ou volume de treino.
- Descanso, pausas e redução de intensidade são comportamentos positivos; nunca punir o usuário por cuidar de si.
- Segurança, autonomia, acessibilidade, privacidade e conformidade legal prevalecem sobre gamificação e retenção.
- Escopo e limites profissionais: `Documentation/STRIKON_LIFE.md`.
