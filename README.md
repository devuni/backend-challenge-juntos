# Backend Challenge – Juntos Somos Mais

Solução desenvolvida em **.NET 8** para o challenge backend da Juntos Somos Mais, com foco em:

- arquitetura limpa e objetiva;
- separação de responsabilidades;
- observabilidade;
- testabilidade;
- execução via Docker;
- uso criterioso de IA no processo de desenvolvimento.

---

## Visão geral

A aplicação realiza a ingestão de dois datasets externos, um em **CSV** e outro em **JSON**, durante o startup da API.

Após a carga, os dados são:

- normalizados para um modelo único;
- enriquecidos com regras de negócio;
- mantidos **em memória**;
- expostos por uma API HTTP com:
  - paginação;
  - filtro por `region`;
  - filtro por `type`.

Além disso, a solução inclui:

- logs estruturados com Serilog;
- health checks de liveness e readiness;
- testes unitários e de integração;
- Docker;
- documentação do uso de IA no diretório `ai-journey`.

---

## Arquitetura

A solução foi organizada em camadas para manter clareza e boa separação de responsabilidades, sem adicionar complexidade desnecessária ao escopo do challenge.

```mermaid
flowchart LR
    A[API] --> B[Application]
    B --> C[Domain]
    A --> D[Infrastructure]
    D --> B
    D --> C
```

### Estrutura da solução

```text
src/
  BackendChallenge.Api
  BackendChallenge.Application
  BackendChallenge.Domain
  BackendChallenge.Infrastructure

tests/
  BackendChallenge.UnitTests
  BackendChallenge.IntegrationTests

ai-journey/
  README.md
  prompts.md
  learnings.md
```

### Responsabilidade de cada projeto

#### `BackendChallenge.Api`
Responsável por:
- exposição dos endpoints HTTP;
- configuração do pipeline da aplicação;
- logging;
- health checks;
- composição das dependências.

#### `BackendChallenge.Application`
Responsável por:
- contratos;
- casos de uso;
- regras de orquestração;
- transformação de dados;
- consulta com filtros e paginação.

#### `BackendChallenge.Domain`
Responsável por:
- modelos centrais da solução;
- estruturas de domínio;
- representação dos dados já normalizados.

#### `BackendChallenge.Infrastructure`
Responsável por:
- acesso HTTP aos datasets externos;
- parsing de CSV e JSON;
- persistência em memória;
- bootstrap de carga inicial;
- integrações com bibliotecas externas.

---

## Decisões de arquitetura

### 1. Dados em memória
Os registros são mantidos em memória porque esse é o comportamento esperado pelo challenge.  
Essa decisão reduz complexidade, simplifica a execução e mantém a solução aderente ao escopo.

### 2. Carga no startup
A carga inicial é realizada por um `HostedService`.  
A API só é considerada pronta quando os datasets foram carregados com sucesso.

### 3. Readiness separado de liveness
A solução expõe endpoints distintos para indicar:
- que o processo está de pé;
- que a aplicação realmente está pronta para atender consultas com os dados carregados.

### 4. Dois caminhos para o endpoint principal
A API responde em:

- `/users`
- `/api/v1/users`

Essa decisão foi adotada para manter compatibilidade tanto com a descrição do desafio quanto com o comportamento esperado na validação prática.

### 5. Sem deduplicação automática
A solução preserva todos os registros ingeridos das fontes externas e **não realiza deduplicação automática**.

Essa escolha foi intencional para:
- manter rastreabilidade da ingestão;
- evitar regras arbitrárias de consolidação;
- não remover registros potencialmente válidos com base em critérios incompletos.

---

## Stack utilizada

- .NET 8
- ASP.NET Core Minimal API
- Serilog
- Health Checks
- CsvHelper
- System.Text.Json
- libphonenumber-csharp
- xUnit
- FluentAssertions
- Docker

---

## Regras implementadas

A solução contempla:

- carga de datasets CSV e JSON por HTTP;
- transformação para um modelo unificado;
- definição de `nationality = BR`;
- normalização de `gender` para `M` e `F`;
- renomeação de campos de data;
- conversão de números telefônicos para formato E.164;
- cálculo de `region` a partir do estado;
- classificação de `type` em:
  - `special`
  - `normal`
  - `laborious`

---

## Como executar localmente

### Pré-requisitos

- .NET 8 SDK
- Docker

### Executando com .NET

```bash
dotnet restore
dotnet build
dotnet run --project src/BackendChallenge.Api
```

---

## Como executar com Docker

### Build da imagem

```bash
docker build -t backend-challenge .
```

### Subida do container

```bash
docker run --rm -p 8080:8080 backend-challenge
```

---

## Endpoints

### Consultar usuários

#### Caminhos disponíveis

```http
GET /users
GET /api/v1/users
```

### Query params

| Parâmetro    | Tipo   | Obrigatório | Descrição |
|--------------|--------|-------------|-----------|
| `pageNumber` | int    | Sim         | Número da página |
| `pageSize`   | int    | Sim         | Quantidade de itens por página |
| `region`     | string | Não         | Filtro por região |
| `type`       | string | Não         | Filtro por tipo |

### Exemplo

```bash
curl "http://localhost:8080/api/v1/users?pageNumber=1&pageSize=10"
```

### Exemplo com filtro por região

```bash
curl "http://localhost:8080/api/v1/users?pageNumber=1&pageSize=10&region=norte"
```

### Exemplo com filtro por tipo

```bash
curl "http://localhost:8080/api/v1/users?pageNumber=1&pageSize=10&type=special"
```

---

## Health checks

### Health geral

```bash
curl http://localhost:8080/health
```

### Liveness

```bash
curl http://localhost:8080/health/live
```

### Readiness

```bash
curl http://localhost:8080/health/ready
```

---

## Observabilidade

A aplicação utiliza **Serilog** para logging estruturado.

Os logs cobrem eventos relevantes como:

- início da carga dos datasets;
- download das fontes externas;
- falhas de parsing ou startup;
- requests HTTP;
- tempo de resposta dos endpoints.

Essa abordagem facilita troubleshooting, visibilidade operacional e análise de comportamento em runtime.

---

## Testes

### Executar todos os testes

```bash
dotnet test
```

### Tipos de teste incluídos

#### Testes unitários
Cobrem regras críticas como:
- resolução de região;
- classificação por coordenadas;
- transformação de dados;
- paginação e filtragem.

#### Testes de integração
Cobrem:
- endpoints HTTP;
- health checks;
- resposta paginada;
- limites de paginação;
- rotas `/users` e `/api/v1/users`.

---

## Configuração

Os datasets são configurados via options.

Exemplo:

```json
{
  "ChallengeData": {
    "CsvUrl": "https://storage.googleapis.com/juntossomosmais-code-challenge/input-backend.csv",
    "JsonUrl": "https://storage.googleapis.com/juntossomosmais-code-challenge/input-backend.json"
  }
}
```

---

## Trade-offs

### O que foi priorizado
- legibilidade;
- aderência ao escopo;
- separação de responsabilidades;
- simplicidade operacional;
- previsibilidade de comportamento.

### O que foi evitado propositalmente
- banco de dados;
- mensageria;
- cache distribuído;
- arquitetura excessivamente sofisticada para o problema.

### O que poderia ser evoluído em um cenário real
- deduplicação com regra explícita de identidade;
- retry/backoff para chamadas HTTP externas;
- métricas com OpenTelemetry;
- cache de warmup entre reinícios;
- análise estática mais robusta em CI;
- versionamento de contrato;
- política de fallback mais sofisticada para indisponibilidade das fontes externas.

---

## CI/CD

Foi incluída uma base inicial de pipeline para reforçar a prontidão da solução.

Em um cenário real, eu evoluiria esse pipeline para incluir:

- build;
- testes unitários;
- testes de integração;
- análise estática;
- validação de cobertura;
- build da imagem Docker;
- publicação da imagem em registry.

---

## Uso de IA

A documentação detalhada do uso de IA está disponível em:

```text
ai-journey/
```

Esse diretório contém:
- como a IA foi utilizada;
- prompts relevantes;
- aprendizados;
- decisões aceitas, ajustadas ou rejeitadas.

---

## Considerações finais

Esta solução foi construída com foco em demonstrar:

- domínio de .NET e ASP.NET Core;
- capacidade de estruturar uma solução limpa;
- cuidado com operação e observabilidade;
- pragmatismo arquitetural;
- capacidade de usar IA com senso crítico e validação técnica.

O objetivo foi entregar uma solução funcional, clara, testável e coerente com o escopo do challenge, sem inflar a arquitetura além do necessário.
