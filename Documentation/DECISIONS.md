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
