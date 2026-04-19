# Learnings

## 1. A especificação precisa ser validada contra o comportamento real

Um dos principais aprendizados foi que nem sempre a interpretação inicial do enunciado é suficiente.  
Alguns pontos precisaram ser confirmados na prática, especialmente ao comparar documentação, execução local e comportamento esperado pela validação.

## 2. Startup com ingestão externa exige observabilidade

Quando a carga depende de fontes HTTP externas, logs estruturados e health checks deixam de ser apenas “extras” e passam a ser parte essencial da solução.

Sem isso, diagnosticar erros de startup fica muito mais difícil.

## 3. Parsing robusto vale mais do que parsing otimista

A falha de desserialização do JSON mostrou a importância de tratar formatos de entrada com mais robustez.  
Uma solução confiável deve reagir bem a variações razoáveis do payload.

## 4. Testes ajudam a consolidar a arquitetura

Os testes não serviram apenas para validar comportamento.  
Eles também ajudaram a confirmar que a separação entre API, aplicação, domínio e infraestrutura estava adequada.

## 5. Nem toda melhoria técnica é boa para o escopo

Ao longo do desenvolvimento, surgiram ideias como:
- deduplicação automática;
- persistência em banco;
- cache;
- retries mais sofisticados.

Essas ideias podem fazer sentido em produção, mas não eram necessárias para o objetivo principal do challenge.  
O aprendizado aqui foi manter foco no que gera valor real para a avaliação.

## 6. IA ajuda mais quando existe senso crítico

A IA acelerou bastante:
- organização inicial;
- geração de boilerplate;
- revisão textual;
- levantamento de alternativas.

Mas os melhores resultados vieram quando as sugestões foram tratadas como hipótese, e não como verdade.

## 7. Qualidade percebida também vem da documentação

Uma solução funcional é o mínimo.  
Uma solução bem documentada comunica melhor:
- intenção;
- decisões;
- trade-offs;
- maturidade técnica.

## Conclusão

O principal aprendizado desta implementação foi equilibrar:
- velocidade;
- simplicidade;
- qualidade técnica;
- aderência ao escopo.

A combinação entre execução prática, testes, observabilidade e documentação foi o que tornou a entrega mais sólida.