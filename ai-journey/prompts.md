# Prompts utilizados

Abaixo estão exemplos representativos dos prompts usados ao longo do desenvolvimento.

---

## 1. Estrutura inicial da solução

**Prompt:**

> Monte uma solução .NET 8 para um challenge backend com foco em senioridade, com projetos separados em API, Application, Domain e Infrastructure, mantendo a solução enxuta, testável e aderente ao escopo.

**Como foi útil:**
Ajudou a acelerar o desenho inicial da estrutura da solution e a distribuir responsabilidades sem cair em overengineering.

---

## 2. Estratégia para ingestão e warmup

**Prompt:**

> Sugira uma estratégia para carregar dois datasets externos, um CSV e um JSON, no startup de uma API ASP.NET Core, mantendo os dados em memória e expondo readiness health check.

**Como foi útil:**
Ajudou a consolidar a abordagem com `HostedService`, repositório em memória e separação entre readiness e liveness.

---

## 3. Parsing robusto do JSON

**Prompt:**

> Como tornar o parsing de JSON mais robusto em .NET quando o payload pode vir ora como array na raiz, ora como objeto envelopado com propriedade `results`?

**Como foi útil:**
Foi relevante para ajustar o parser após a falha real observada em runtime.

---

## 4. Regras de classificação geográfica

**Prompt:**

> Proponha uma implementação segura para classificação por bounding boxes geográficos, evitando bugs causados por inversão de limites mínimo e máximo.

**Como foi útil:**
Ajudou a reforçar a implementação com normalização dos limites usando `Math.Min` e `Math.Max`.

---

## 5. Conversão de telefones para E.164

**Prompt:**

> Qual a melhor abordagem em .NET para converter números telefônicos brasileiros para E.164 com confiabilidade maior do que regex manual?

**Como foi útil:**
Reforçou a decisão de usar biblioteca especializada em vez de solução caseira frágil.

---

## 6. Estratégia de testes

**Prompt:**

> Liste os testes unitários e de integração mais importantes para uma API que carrega dados no startup, mantém registros em memória e expõe paginação com filtros.

**Como foi útil:**
Ajudou a priorizar testes relevantes sem inflar a suíte com cenários de baixo valor.

---

## 7. README em tom sênior

**Prompt:**

> Reescreva a documentação técnica de uma API backend em tom profissional, claro e objetivo, evidenciando trade-offs, arquitetura, operação e decisões técnicas.

**Como foi útil:**
Foi usado para melhorar a qualidade editorial da documentação final.

---

## Observação final

Os prompts acima foram usados como apoio de raciocínio e produtividade.  
Todas as decisões relevantes foram revistas manualmente e validadas por execução, logs e testes.