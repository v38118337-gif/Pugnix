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
