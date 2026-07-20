# ✅ TodoApp API

API REST desenvolvida com **ASP.NET Core 8** para gerenciamento de tarefas (To-Do List), seguindo princípios de arquitetura limpa, separação de responsabilidades e boas práticas de desenvolvimento backend.

O projeto foi estruturado em camadas independentes para facilitar manutenção, escalabilidade e testes.

---

## 🚀 Funcionalidades

### Gerenciamento de Tarefas

- Criar tarefas
- Atualizar tarefas
- Excluir tarefas
- Buscar tarefa por ID
- Listar tarefas

### Filtros Avançados

- Filtrar por status
- Filtrar por prioridade
- Pesquisa por texto
- Ordenação dinâmica
- Paginação de resultados

### Tratamento de Erros

- Middleware global de exceções
- Respostas padronizadas
- Tratamento de validações
- Tratamento de recursos não encontrados

### Documentação

- Swagger UI
- OpenAPI

---

## 🏗️ Arquitetura

O projeto segue uma abordagem inspirada em Clean Architecture.

```text
src
│
├── TodoApp.Api
│   ├── Controllers
│   ├── Middleware
│   └── Configurações da API
│
├── TodoApp.Application
│   ├── DTOs
│   ├── Services
│   ├── Interfaces
│   └── Exceptions
│
├── TodoApp.Domain
│   ├── Entities
│   └── Enums
│
└── TodoApp.Infrastructure
    ├── Data
    ├── Repositories
    └── Dependency Injection
```

---

## 📋 Padrões Utilizados

### Repository Pattern

Responsável pela abstração da camada de acesso aos dados.

### Service Layer

Centraliza as regras de negócio da aplicação.

### Dependency Injection

Gerenciamento de dependências através do container nativo do ASP.NET Core.

### Global Exception Handling

Middleware responsável pelo tratamento centralizado de erros.

### DTO Pattern

Separação entre entidades de domínio e contratos expostos pela API.

---

## 🛠️ Tecnologias Utilizadas

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger / OpenAPI
- Dependency Injection
- LINQ
- C#

---

## 📂 Estrutura de Domínio

### Entidade Principal

**TodoTask**

Representa uma tarefa do sistema.

### Status

- Pending
- In Progress
- Completed

### Prioridades

- Low
- Medium
- High

---

## 🔍 Recursos da API

### Listagem com Paginação

```http
GET /api/tasks?page=1&pageSize=10
```

### Busca

```http
GET /api/tasks?search=estudar
```

### Filtro por Status

```http
GET /api/tasks?status=Pending
```

### Filtro por Prioridade

```http
GET /api/tasks?priority=High
```

### Ordenação

```http
GET /api/tasks?sortBy=title
```

---

## 🚀 Como Executar

### Clonar o Repositório

```bash
git clone https://github.com/SEU-USUARIO/TodoApp.git
```

### Restaurar Dependências

```bash
dotnet restore
```

### Executar API

```bash
dotnet run --project src/TodoApp.Api
```

---

## 📚 Swagger

Após iniciar a aplicação:

```text
https://localhost:xxxx/swagger
```

A documentação interativa será carregada automaticamente.

---

## 🗄️ Banco de Dados

O projeto utiliza SQLite para persistência dos dados.

O banco é criado automaticamente na primeira execução através do Entity Framework Core.

---

## 🎯 Objetivos do Projeto

- Demonstrar domínio em ASP.NET Core
- Aplicar princípios de Clean Architecture
- Utilizar boas práticas de API REST
- Implementar filtros, paginação e ordenação
- Estruturar aplicações escaláveis e de fácil manutenção

---

## 👨‍💻 Autor

**Felipe Pagnan**

Software Engineer | .NET Developer | Backend Developer

LinkedIn:
https://www.linkedin.com/in/SEU-PERFIL

---

## 📄 Licença

Este projeto está sob a licença MIT.
