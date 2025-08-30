# Sistema de RH - Trilha .NET Azure Desafio

Este é um sistema de RH desenvolvido em .NET 8 Web API que permite o gerenciamento de funcionários com operações CRUD completas e logging automático no Azure Table Storage.

## 🚀 Funcionalidades

- **CRUD Completo de Funcionários**: Criar, listar, obter por ID, atualizar e excluir funcionários
- **Logging Automático**: Todas as operações são registradas automaticamente no Azure Table Storage
- **Validação de Dados**: Validações robustas usando Data Annotations
- **Integração com Azure**: SQL Database para dados principais e Table Storage para logs
- **Swagger/OpenAPI**: Documentação interativa da API

## 📋 Endpoints Disponíveis

| Verbo  | Endpoint           | Parâmetro | Body               | Descrição                    |
|--------|-------------------|-----------|--------------------|-----------------------------|
| GET    | /Funcionario      | N/A       | N/A                | Lista todos os funcionários |
| GET    | /Funcionario/{id} | id        | N/A                | Obtém funcionário por ID    |
| POST   | /Funcionario      | N/A       | Schema Funcionario | Cria novo funcionário       |
| PUT    | /Funcionario/{id} | id        | Schema Funcionario | Atualiza funcionário        |
| DELETE | /Funcionario/{id} | id        | N/A                | Remove funcionário          |

## 📄 Schema do Funcionario

```json
{
  "nome": "Nome funcionario",
  "endereco": "Rua 1234",
  "ramal": "1234",
  "emailProfissional": "email@email.com",
  "departamento": "TI",
  "salario": 1000,
  "dataAdmissao": "2022-06-23T02:58:36.345Z"
}
```

## 🔧 Tecnologias Utilizadas

- **.NET 8**: Framework principal
- **Entity Framework Core**: ORM para acesso ao banco de dados
- **SQL Server**: Banco de dados principal
- **Azure Table Storage**: Armazenamento de logs
- **Swagger/OpenAPI**: Documentação da API
- **Data Annotations**: Validação de modelos

## 📦 Estrutura do Projeto

```
trilha-net-azure-desafio/
├── Controllers/
│   └── FuncionarioController.cs    # Controller principal com CRUD
├── Models/
│   ├── Funcionario.cs              # Modelo principal
│   ├── FuncionarioLog.cs           # Modelo para logs
│   └── TipoAcao.cs                 # Enum para tipos de ação
├── Context/
│   └── RHContext.cs                # Contexto do Entity Framework
├── Migrations/                     # Migrações do banco de dados
├── appsettings.json               # Configurações da aplicação
└── Program.cs                     # Ponto de entrada da aplicação
```

## ⚙️ Configuração

### 1. Banco de Dados (SQL Server)

Configure a string de conexão no `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "ConexaoPadrao": "Server=seu-servidor;Database=TrilhaNetAzureDesafio;Trusted_Connection=true;",
    "SAConnectionString": "DefaultEndpointsProtocol=https;AccountName=sua-conta;AccountKey=sua-chave;EndpointSuffix=core.windows.net",
    "AzureTableName": "FuncionarioLog"
  }
}
```

### 2. Azure Table Storage

Para desenvolvimento local, você pode usar o Azure Storage Emulator:

```json
{
  "ConnectionStrings": {
    "SAConnectionString": "UseDevelopmentStorage=true"
  }
}
```

### 3. Executar Migrações

```bash
dotnet ef database update
```

## 🚀 Como Executar

1. **Clone o repositório**:
   ```bash
   git clone <url-do-repositorio>
   cd trilha-net-azure-desafio
   ```

2. **Configure as strings de conexão** no `appsettings.json`

3. **Execute as migrações**:
   ```bash
   dotnet ef database update
   ```

4. **Execute a aplicação**:
   ```bash
   dotnet run
   ```

5. **Acesse o Swagger**:
   - HTTP: http://localhost:5234/swagger
   - HTTPS: https://localhost:7090/swagger

## 🔍 Validações Implementadas

O modelo Funcionario possui as seguintes validações:

- **Nome**: Obrigatório, máximo 100 caracteres
- **Endereço**: Obrigatório, máximo 200 caracteres
- **Ramal**: Obrigatório, máximo 10 caracteres
- **Email Profissional**: Obrigatório, formato de email válido, máximo 100 caracteres
- **Departamento**: Obrigatório, máximo 50 caracteres
- **Salário**: Obrigatório, deve ser maior que zero
- **Data de Admissão**: Opcional

## 📊 Logging

Todas as operações (Inclusão, Atualização, Remoção) são automaticamente registradas no Azure Table Storage com as seguintes informações:

- Dados completos do funcionário
- Tipo de ação realizada
- JSON serializado do objeto
- Timestamp da operação

## 🏗️ Arquitetura Azure

O sistema foi projetado para ser implantado no Microsoft Azure usando:

- **App Service**: Para hospedar a Web API
- **SQL Database**: Para armazenar os dados dos funcionários
- **Table Storage**: Para armazenar os logs de auditoria

## 🔐 Tratamento de Erros

A API implementa tratamento robusto de erros com:

- Validação de modelo automática
- Tratamento de exceções com try-catch
- Retorno de códigos HTTP apropriados
- Mensagens de erro descritivas

## 📝 Próximos Passos

Para implantar no Azure:

1. Criar recursos no Azure Portal
2. Configurar as strings de conexão para produção
3. Publicar a aplicação no App Service
4. Executar migrações no SQL Database de produção

## 🤝 Contribuição

Este projeto foi desenvolvido como parte da Trilha .NET da DIO (Digital Innovation One) focando em integração com Microsoft Azure.