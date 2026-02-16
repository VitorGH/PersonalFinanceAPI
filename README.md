# 💰 Personal Finance API

<div align="center">

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14.0-239120?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![Scalar](https://img.shields.io/badge/Scalar-API%20Docs-6366F1?style=for-the-badge)

**Uma API RESTful completa para gerenciamento de finanças pessoais, desenvolvida com as melhores práticas de arquitetura e segurança.**

[Funcionalidades](#-funcionalidades) •
[Tecnologias](#-tecnologias) •
[Arquitetura](#-arquitetura) •
[Instalação](#-instalação) •
[Endpoints](#-endpoints) •
[Autor](#-autor)

</div>

---

## 📋 Sobre o Projeto

A **Personal Finance API** é uma aplicação backend robusta que permite aos usuários gerenciar suas finanças pessoais de forma segura e eficiente. Com ela, é possível registrar receitas e despesas, organizá-las por categorias personalizadas e manter um controle completo das movimentações financeiras.

### 🎯 Objetivos do Projeto

- Demonstrar conhecimentos sólidos em desenvolvimento de APIs RESTful
- Aplicar padrões de arquitetura limpa e boas práticas de código
- Implementar autenticação e autorização seguras com JWT
- Utilizar Entity Framework Core com SQL Server
- Documentar a API de forma profissional com Scalar

---

## ✨ Funcionalidades

### 🔐 Autenticação & Autorização
- **Registro de usuários** com validação de email único
- **Login seguro** com geração de token JWT
- **Proteção de rotas** - todas as operações financeiras requerem autenticação
- **Hash de senhas** utilizando BCrypt para máxima segurança

### 💳 Gestão de Transações
- ✅ Criar novas transações (receitas ou despesas)
- ✅ Listar todas as transações do usuário autenticado
- ✅ Buscar transação específica por ID
- ✅ Atualizar transações com campos opcionais (PATCH-like behavior)
- ✅ Excluir transações

### 📁 Gestão de Categorias
- ✅ Criar categorias personalizadas
- ✅ Listar todas as categorias do usuário
- ✅ Atualizar nome de categorias
- ✅ Excluir categorias (com validação de transações vinculadas)

### 🛡️ Segurança & Isolamento de Dados
- Cada usuário tem acesso **apenas aos seus próprios dados**
- Validação de propriedade em todas as operações
- Proteção contra acesso não autorizado

---

## 🛠️ Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| **.NET** | 10.0 | Framework principal (versão mais recente) |
| **C#** | 14.0 | Linguagem de programação |
| **Entity Framework Core** | 10.0.3 | ORM para acesso a dados |
| **SQL Server** | - | Banco de dados relacional |
| **JWT Bearer** | 10.0.3 | Autenticação via tokens |
| **BCrypt.Net** | 4.1.0 | Hash seguro de senhas |
| **Scalar** | 2.12.40 | Documentação interativa da API |
| **OpenAPI** | 10.0.3 | Especificação da API |

---

## 🏗️ Arquitetura

O projeto segue uma arquitetura em camadas bem definida, facilitando manutenção e escalabilidade:

```
PersonalFinanceAPI/
│
├── 📂 Controllers/          # Camada de apresentação (endpoints)
│   ├── AuthController.cs        # Autenticação (login/registro)
│   ├── CategoryController.cs    # CRUD de categorias
│   └── TransactionController.cs # CRUD de transações
│
├── 📂 Models/               # Entidades do domínio
│   ├── User.cs                  # Modelo de usuário
│   ├── Category.cs              # Modelo de categoria
│   ├── Transaction.cs           # Modelo de transação
│   └── Enums/
│       └── TransactionType.cs   # Enum: Income/Expense
│
├── 📂 DTOs/                 # Data Transfer Objects
│   ├── Auth/
│   │   ├── LoginRequestDto.cs
│   │   └── RegisterRequestDto.cs
│   ├── Category/
│   │   ├── CategoryResponseDto.cs
│   │   └── CreateCategoryDto.cs
│   └── Transaction/
│       ├── CreateTransactionDto.cs
│       ├── UpdateTransactionDto.cs
│       └── TransactionResponseDto.cs
│
├── 📂 Repositories/         # Padrão Repository
│   ├── Interfaces/
│   │   ├── ICategoryRepository.cs
│   │   └── ITransactionRepository.cs
│   └── Implementations/
│       ├── CategoryRepository.cs
│       └── TransactionRepository.cs
│
├── 📂 Services/             # Serviços da aplicação
│   └── TokenService.cs          # Geração de tokens JWT
│
├── 📂 Data/                 # Camada de dados
│   └── AppDbContext.cs          # Contexto do Entity Framework
│
├── 📂 Extensions/           # Métodos de extensão
│   └── ClaimsExtensions.cs      # Helpers para claims do usuário
│
├── 📂 Migrations/           # Migrações do banco de dados
│
└── Program.cs               # Configuração e inicialização
```

### 📐 Padrões Utilizados

| Padrão | Aplicação |
|--------|-----------|
| **Repository Pattern** | Abstração do acesso a dados |
| **DTO Pattern** | Transferência de dados entre camadas |
| **Dependency Injection** | Inversão de controle nativa do .NET |
| **Code First** | Modelagem do banco via código |

---

## 🚀 Instalação

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) (ou SQL Server Express/LocalDB)
- IDE de sua preferência (Visual Studio 2022, VS Code, Rider)

### Passo a Passo

**1. Clone o repositório**
```bash
git clone https://github.com/seu-usuario/personal-finance-api.git
cd personal-finance-api
```

**2. Configure a Connection String**

Crie um arquivo `appsettings.Development.json` ou edite o `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PersonalFinanceDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "SuaChaveSecretaMuitoSeguraComPeloMenos32Caracteres",
    "Issuer": "PersonalFinanceAPI",
    "Audience": "PersonalFinanceAPI",
    "ExpiresInHours": "24"
  }
}
```

**3. Execute as migrações**
```bash
dotnet ef database update
```

**4. Inicie a aplicação**
```bash
dotnet run
```

**5. Acesse a documentação**
```
https://localhost:{porta}/scalar/v1
```

---

## 📚 Endpoints

### 🔑 Autenticação

| Método | Endpoint | Descrição | Autenticação |
|--------|----------|-----------|--------------|
| `POST` | `/api/Auth/register` | Registrar novo usuário | ❌ Não |
| `POST` | `/api/Auth/login` | Realizar login | ❌ Não |

#### Registro de Usuário
```http
POST /api/Auth/register
Content-Type: application/json

{
  "name": "João Silva",
  "email": "joao@email.com",
  "password": "MinhaS3nhaF0rt3!"
}
```

**Resposta de Sucesso (200):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

#### Login
```http
POST /api/Auth/login
Content-Type: application/json

{
  "email": "joao@email.com",
  "password": "MinhaS3nhaF0rt3!"
}
```

---

### 📁 Categorias

> ⚠️ **Todos os endpoints abaixo requerem autenticação JWT**

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| `GET` | `/api/Category` | Listar todas as categorias |
| `POST` | `/api/Category` | Criar nova categoria |
| `PUT` | `/api/Category/{id}` | Atualizar categoria |
| `DELETE` | `/api/Category/{id}` | Excluir categoria |

#### Criar Categoria
```http
POST /api/Category
Authorization: Bearer {seu_token}
Content-Type: application/json

{
  "name": "Alimentação"
}
```

**Resposta de Sucesso (201):**
```json
{
  "id": 1,
  "name": "Alimentação"
}
```

---

### 💳 Transações

> ⚠️ **Todos os endpoints abaixo requerem autenticação JWT**

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| `GET` | `/api/Transaction` | Listar todas as transações |
| `GET` | `/api/Transaction/{id}` | Buscar transação por ID |
| `POST` | `/api/Transaction` | Criar nova transação |
| `PUT` | `/api/Transaction/{id}` | Atualizar transação |
| `DELETE` | `/api/Transaction/{id}` | Excluir transação |

#### Criar Transação
```http
POST /api/Transaction
Authorization: Bearer {seu_token}
Content-Type: application/json

{
  "description": "Salário mensal",
  "amount": 5000.00,
  "date": "2024-01-15T00:00:00",
  "type": 0,
  "categoryId": 1
}
```

> 📝 **Tipos de Transação:** `0` = Income (Receita) | `1` = Expense (Despesa)

**Resposta de Sucesso (201):**
```json
{
  "id": 1,
  "description": "Salário mensal",
  "amount": 5000.00,
  "date": "2024-01-15T00:00:00",
  "type": "Income",
  "categoryName": "Salário"
}
```

#### Atualizar Transação (Parcial)
```http
PUT /api/Transaction/1
Authorization: Bearer {seu_token}
Content-Type: application/json

{
  "amount": 5500.00
}
```

> ✨ **Flexibilidade:** Apenas os campos enviados serão atualizados!

---

## 🔒 Autenticação

A API utiliza **JSON Web Tokens (JWT)** para autenticação. Após o login ou registro, você receberá um token que deve ser incluído no header de todas as requisições protegidas:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Estrutura do Token

O token JWT contém as seguintes claims:
- `NameIdentifier`: ID do usuário
- `Email`: Email do usuário
- `Name`: Nome do usuário

---

## 🗃️ Modelo de Dados

```
┌──────────────┐       ┌──────────────┐       ┌──────────────┐
│     User     │       │   Category   │       │  Transaction │
├──────────────┤       ├──────────────┤       ├──────────────┤
│ Id (PK)      │──────<│ Id (PK)      │──────<│ Id (PK)      │
│ Name         │       │ Name         │       │ Description  │
│ Email        │       │ UserId (FK)  │       │ Amount       │
│ PasswordHash │       └──────────────┘       │ Date         │
└──────────────┘                              │ Type         │
                                              │ CategoryId   │
                                              │ UserId (FK)  │
                                              └──────────────┘
```

### Relacionamentos
- **User** → **Category**: 1:N (Um usuário possui várias categorias)
- **User** → **Transaction**: 1:N (Um usuário possui várias transações)
- **Category** → **Transaction**: 1:N (Uma categoria pode ter várias transações)

---

## 📖 Documentação Interativa

A API utiliza o **Scalar** para documentação interativa. Com ele, você pode:

- 📄 Visualizar todos os endpoints disponíveis
- 🧪 Testar requisições diretamente no navegador
- 📋 Ver exemplos de request/response
- 🔐 Autenticar e testar endpoints protegidos

**Acesse:** `https://localhost:{porta}/scalar/v1`

![Scalar API Documentation](https://scalar.com/og-image.png)

---

## ✅ Validações Implementadas

| Validação | Descrição |
|-----------|-----------|
| Email único | Não permite registro com email já cadastrado |
| Senha com hash | Senhas nunca são armazenadas em texto plano |
| Valor positivo | Transações devem ter valor maior que zero |
| Categoria existente | Transação deve referenciar categoria válida do usuário |
| Categoria sem transações | Não permite excluir categoria com transações vinculadas |
| Campos obrigatórios | Validação de campos na criação de recursos |
| Propriedade de dados | Usuário só acessa seus próprios dados |

---

## 🧪 Testando a API

### Usando o Scalar (Recomendado)

1. Inicie a aplicação
2. Acesse `/scalar/v1`
3. Registre um usuário em `/api/Auth/register`
4. Copie o token retornado
5. Clique em "Authorize" e cole o token
6. Teste os demais endpoints

### Usando cURL

```bash
# Registrar usuário
curl -X POST https://localhost:7001/api/Auth/register \
  -H "Content-Type: application/json" \
  -d '{"name":"Teste","email":"teste@email.com","password":"Senha123!"}'

# Login
curl -X POST https://localhost:7001/api/Auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"teste@email.com","password":"Senha123!"}'

# Listar transações (autenticado)
curl -X GET https://localhost:7001/api/Transaction \
  -H "Authorization: Bearer SEU_TOKEN_AQUI"
```

---

## 📈 Possíveis Melhorias Futuras

- [ ] Filtros e paginação nas listagens
- [ ] Relatórios financeiros (totais por período, categoria)
- [ ] Metas de economia
- [ ] Transações recorrentes
- [ ] Exportação para CSV/Excel
- [ ] Testes unitários e de integração
- [ ] Deploy em cloud (Azure/AWS)
- [ ] Cache com Redis
- [ ] Rate limiting

---

## 👨‍💻 Autor

Desenvolvido como projeto de portfólio para demonstrar conhecimentos em:

- Desenvolvimento de APIs RESTful com .NET
- Arquitetura em camadas e padrões de projeto
- Autenticação e segurança com JWT
- Entity Framework Core e SQL Server
- Boas práticas de código limpo

---

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

---

<div align="center">

**⭐ Se este projeto foi útil para você, considere dar uma estrela!**

</div>
