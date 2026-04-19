
---

## `ai-journey/README.md`

```md
# AI Journey

## Objetivo

Documentar como a IA foi utilizada ao longo do desenvolvimento desta solução, deixando claro que ela foi usada como **apoio de produtividade e revisão**, e não como substituta de julgamento técnico.

## Como a IA foi utilizada

A IA foi utilizada principalmente para:

- acelerar a estruturação inicial da solução;
- revisar a organização em camadas;
- sugerir formas de modelar responsabilidades;
- levantar hipóteses para parsing, testes e documentação;
- melhorar a clareza textual do README;
- apoiar a identificação de inconsistências entre especificação e comportamento observado.

## Como a IA NÃO foi utilizada

A IA não foi usada de forma cega para:

- copiar solução pronta sem validação;
- tomar decisões de arquitetura sem revisão;
- assumir que a especificação estava sempre correta;
- substituir testes ou validação manual.

## Uso com senso crítico

Durante o desenvolvimento, as sugestões geradas foram tratadas como **hipóteses de trabalho**.  
Cada proposta foi validada com base em:

- comportamento real da aplicação;
- logs de execução;
- testes automatizados;
- aderência ao enunciado;
- simplicidade adequada ao escopo.

## Exemplos de ajustes feitos após validação

### 1. Ajuste de rota
A documentação do desafio indicava um caminho, enquanto a validação prática exigia compatibilidade com outro.  
A solução foi adaptada para responder em dois endpoints, evitando duplicação de lógica.

### 2. Ajuste do parsing do JSON
Foi necessário corrigir a interpretação da estrutura do JSON após observar falha real de desserialização durante o startup.

### 3. Ajuste da solução de testes
Foram corrigidas dependências e configurações necessárias para que os projetos de teste compilassem e executassem corretamente.

## Principais aprendizados

- IA acelera bastante a construção da base da solução;
- validação real continua sendo indispensável;
- logs e testes são o mecanismo que separa uma sugestão plausível de uma solução confiável;
- o melhor uso de IA em engenharia é como ampliador de produtividade, não como fonte única de verdade.

## Conclusão

O uso de IA agregou velocidade, organização e revisão.  
O resultado final, porém, foi guiado por validação técnica, observabilidade e correção iterativa baseada em evidência.