# Seguradora

API de uma seguradora em **.NET 8**, organizada com **Clean Architecture** e **DDD**. Ela cadastra clientes, emite e cancela apólices de seguro auto, residencial, saúde e vida, calcula o prêmio de cada uma e registra sinistros.

O código está em [`curso_claude_code/openroutercursoclaudecode`](curso_claude_code/openroutercursoclaudecode).

## O que a API faz

| Método | Rota | O que faz |
| --- | --- | --- |
| `POST` | `/api/customers` | Cadastra um cliente (com validação de CPF) |
| `POST` | `/api/policies` | Emite uma apólice e calcula o prêmio |
| `GET` | `/api/policies/{id}` | Consulta uma apólice |
| `POST` | `/api/policies/{id}/cancel` | Cancela uma apólice |
| `POST` | `/api/claims` | Registra um sinistro numa apólice |

## Cálculo do prêmio

Cada tipo de seguro tem a sua regra, aplicada sobre o valor segurado e o perfil de risco do cliente:

| Tipo | Taxa base | O que aumenta o prêmio |
| --- | --- | --- |
| Auto | 4% | Risco do cliente e idade abaixo de 25 anos (+30%) |
| Residencial | 1,5% | Risco do cliente |
| Saúde | 6% | Risco do cliente e cada ano acima de 30 anos (+1,5%) |
| Vida | 2% | Risco do cliente e cada ano acima de 40 anos (+1%) |

Uma apólice ativa entra na janela de **renovação** nos 30 dias antes do fim da vigência.

## Arquitetura

```
src/
  Seguradora.Domain          regras de negócio: entidades, objetos de valor, eventos e cálculo do prêmio
  Seguradora.Application     casos de uso (comandos e consultas), validação e log
  Seguradora.Infrastructure  banco de dados (Entity Framework Core + SQLite), repositórios e cache
  Seguradora.Api             controllers REST, tratamento de erros e Swagger
tests/
  Seguradora.Domain.Tests
  Seguradora.Application.Tests
```

O domínio não depende de nenhuma outra camada: banco de dados e API ficam nas bordas.

**Padrões usados:**

| Padrão | Onde |
| --- | --- |
| CQRS com MediatR | Comandos (emitir, cancelar, cadastrar, registrar sinistro) separados das consultas |
| Pipeline behaviors | Validação (FluentValidation) e log aplicados a todos os casos de uso |
| Strategy | Uma estratégia de cálculo de prêmio para cada tipo de seguro |
| Factory | Uma fábrica de apólice para cada tipo de seguro |
| Builder | Montagem da apólice com as suas coberturas |
| Specification | Regra de elegibilidade para renovação |
| Decorator | Cache na consulta de apólices, sem mudar o repositório |
| Repository e Unit of Work | Acesso ao banco e gravação numa única transação |
| Eventos de domínio | Apólice emitida e sinistro registrado |
| Objetos de valor | Dinheiro (`Money`) e documento (CPF) |

## Como executar

É preciso ter o [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.

```bash
cd curso_claude_code/openroutercursoclaudecode
dotnet run --project src/Seguradora.Api
```

O banco SQLite (`seguradora.db`) é criado sozinho na primeira execução. Em modo de desenvolvimento, a documentação interativa da API fica no Swagger, em `/swagger`, no endereço mostrado no terminal (por exemplo, http://localhost:5235/swagger).

O arquivo `src/Seguradora.Api/Seguradora.Api.http` tem requisições prontas para testar no VS Code ou no Visual Studio.

## Testes

```bash
cd curso_claude_code/openroutercursoclaudecode
dotnet test
```

Testes de unidade com xUnit, Moq e FluentAssertions, cobrindo o cálculo do prêmio, a montagem e as regras da apólice, a renovação e a emissão de apólices.

## Tecnologias

C# · .NET 8 · ASP.NET Core · Entity Framework Core · SQLite · MediatR · FluentValidation · Swagger · xUnit · Moq · FluentAssertions
