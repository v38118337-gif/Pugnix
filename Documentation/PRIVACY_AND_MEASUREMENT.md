# Privacidade e limites de medição — STRIKON

## Padrão de privacidade
- Processamento local por padrão.
- Não enviar vídeo, frames, landmarks ou perfil sem consentimento explícito, específico e revogável.
- Não persistir vídeo bruto por padrão.
- Pedir permissão de câmera somente quando necessária.
- Explicar a finalidade da câmera e manter funções não dependentes acessíveis se a permissão for negada.
- Não incluir analytics, rastreadores ou anúncios sem decisão explícita e documentação.
- Não registrar imagens, landmarks identificáveis ou dados pessoais em logs de produção.
- Permitir apagar perfil e histórico local.

## Categorias de resultados
1. Observado: detectado no vídeo com visibilidade suficiente.
2. Estimado: inferido por modelo, com incerteza declarada.
3. Dados insuficientes: confiança, visibilidade, amostras ou ângulo inadequados.
4. Não mensurável por câmera comum: não apresentar número ou conclusão.

## O que uma câmera RGB pode apoiar
- Posição 2D aparente de articulações visíveis.
- Ângulos articulares aproximados no plano da imagem, sujeitos à perspectiva.
- Trajetórias e tempos de movimento.
- Repetibilidade e consistência.
- Diferenças visíveis entre lados quando ambos estão enquadrados.
- Indicadores aproximados de postura, coordenação e estabilidade no plano observado.

## O que não pode afirmar diretamente
- Massa muscular ou composição corporal precisa.
- Força, potência ou energia de impacto.
- Percentual de gordura.
- VO2 máximo ou condicionamento cardiovascular.
- Diagnóstico, lesão, dor, doença ou risco clínico.
- Biomecânica 3D precisa a partir de uma câmera monocular.

## Segurança
- Incluir aquecimento e progressão gradual.
- Permitir pausar/encerrar imediatamente.
- Não incentivar golpes máximos, excesso de repetições ou treino com dor.
- Recomendar interromper o treino diante de dor, tontura, falta de ar incomum ou mal-estar.
- O app não substitui treinador qualificado ou profissional de saúde.
