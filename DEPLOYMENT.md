# Instruções para Deploy no Azure

Este documento contém as instruções passo a passo para fazer o deploy da aplicação no Microsoft Azure.

## 🔧 Pré-requisitos

- Conta ativa no Microsoft Azure
- Azure CLI instalado
- Visual Studio ou Visual Studio Code com extensão do Azure
- .NET 6 SDK instalado

## 📋 Recursos Azure Necessários

### 1. Resource Group
Primeiro, crie um Resource Group para organizar todos os recursos:

```bash
az group create --name rg-sistema-rh --location brazilsouth
```

### 2. SQL Database
Crie um SQL Server e Database:

```bash
# Criar SQL Server
az sql server create \
  --name sql-sistema-rh \
  --resource-group rg-sistema-rh \
  --location brazilsouth \
  --admin-user sqladmin \
  --admin-password SuaSenhaSegura123!

# Criar Database
az sql db create \
  --resource-group rg-sistema-rh \
  --server sql-sistema-rh \
  --name db-sistema-rh \
  --service-objective Basic
```

### 3. Storage Account
Crie uma Storage Account para o Table Storage:

```bash
az storage account create \
  --name stsistemarh \
  --resource-group rg-sistema-rh \
  --location brazilsouth \
  --sku Standard_LRS
```

### 4. App Service Plan
Crie um App Service Plan:

```bash
az appservice plan create \
  --name plan-sistema-rh \
  --resource-group rg-sistema-rh \
  --sku B1 \
  --is-linux
```

### 5. App Service
Crie o App Service:

```bash
az webapp create \
  --resource-group rg-sistema-rh \
  --plan plan-sistema-rh \
  --name app-sistema-rh \
  --runtime "DOTNETCORE|6.0"
```

## 🔑 Configuração das Strings de Conexão

### 1. SQL Database Connection String
Obtenha a string de conexão do SQL Database:

```bash
az sql db show-connection-string \
  --server sql-sistema-rh \
  --name db-sistema-rh \
  --client ado.net
```

### 2. Storage Account Connection String
Obtenha a string de conexão da Storage Account:

```bash
az storage account show-connection-string \
  --name stsistemarh \
  --resource-group rg-sistema-rh \
  --output tsv
```

### 3. Configurar no App Service
Configure as strings de conexão no App Service:

```bash
# SQL Connection String
az webapp config connection-string set \
  --resource-group rg-sistema-rh \
  --name app-sistema-rh \
  --connection-string-type SQLAzure \
  --settings ConexaoPadrao="SUA_SQL_CONNECTION_STRING"

# Storage Connection String
az webapp config connection-string set \
  --resource-group rg-sistema-rh \
  --name app-sistema-rh \
  --connection-string-type Custom \
  --settings SAConnectionString="SUA_STORAGE_CONNECTION_STRING"

# Table Name
az webapp config appsettings set \
  --resource-group rg-sistema-rh \
  --name app-sistema-rh \
  --settings AzureTableName="FuncionarioLog"
```

## 🚀 Deploy da Aplicação

### Opção 1: Deploy via Azure CLI

1. Compile e publique a aplicação:
```bash
dotnet publish -c Release -o ./publish
```

2. Crie um arquivo ZIP:
```bash
cd publish
zip -r ../app.zip .
cd ..
```

3. Deploy no App Service:
```bash
az webapp deployment source config-zip \
  --resource-group rg-sistema-rh \
  --name app-sistema-rh \
  --src app.zip
```

### Opção 2: Deploy via Visual Studio

1. Clique com o botão direito no projeto
2. Selecione "Publish"
3. Escolha "Azure" como target
4. Selecione "Azure App Service (Windows/Linux)"
5. Faça login na sua conta Azure
6. Selecione o App Service criado
7. Clique em "Publish"

### Opção 3: Deploy via GitHub Actions

Crie um arquivo `.github/workflows/deploy.yml`:

```yaml
name: Deploy to Azure

on:
  push:
    branches: [ main ]

jobs:
  deploy:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v2
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v1
      with:
        dotnet-version: 6.0.x
        
    - name: Restore dependencies
      run: dotnet restore
      
    - name: Build
      run: dotnet build --no-restore
      
    - name: Publish
      run: dotnet publish -c Release -o ./publish
      
    - name: Deploy to Azure
      uses: azure/webapps-deploy@v2
      with:
        app-name: 'app-sistema-rh'
        publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
        package: './publish'
```

## 🗄️ Executar Migrações

Após o deploy, execute as migrações no banco de dados:

### Opção 1: Via EF Bundle (Recomendado)

1. Crie um bundle das migrações:
```bash
dotnet ef migrations bundle -o efbundle.exe
```

2. Execute o bundle na máquina com acesso ao SQL Server:
```bash
./efbundle.exe --connection "SUA_CONNECTION_STRING"
```

### Opção 2: Via Package Manager Console

Se estiver usando Visual Studio:
```powershell
Update-Database -ConnectionString "SUA_CONNECTION_STRING"
```

## 🔒 Configurações de Segurança

### 1. Configurar Firewall do SQL Server
Permita conexões do App Service:

```bash
az sql server firewall-rule create \
  --resource-group rg-sistema-rh \
  --server sql-sistema-rh \
  --name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0
```

### 2. Habilitar HTTPS Only
```bash
az webapp update \
  --resource-group rg-sistema-rh \
  --name app-sistema-rh \
  --https-only true
```

## 📊 Monitoramento

### Application Insights
Adicione o Application Insights para monitoramento:

```bash
az monitor app-insights component create \
  --app insights-sistema-rh \
  --location brazilsouth \
  --resource-group rg-sistema-rh \
  --application-type web
```

Configure no App Service:
```bash
az webapp config appsettings set \
  --resource-group rg-sistema-rh \
  --name app-sistema-rh \
  --settings APPINSIGHTS_INSTRUMENTATIONKEY="SUA_INSTRUMENTATION_KEY"
```

## ✅ Verificação

Após o deploy:

1. Acesse o Swagger: `https://app-sistema-rh.azurewebsites.net/swagger`
2. Teste os endpoints da API
3. Verifique se os logs estão sendo gravados no Table Storage
4. Monitore a aplicação via Application Insights

## 🔧 Troubleshooting

### Problemas Comuns

1. **Erro de conexão com banco de dados**
   - Verifique se o firewall está configurado corretamente
   - Confirme se a string de conexão está correta

2. **Erro no Table Storage**
   - Verifique se a string de conexão da Storage Account está correta
   - Confirme se a conta tem as permissões necessárias

3. **Aplicação não inicia**
   - Verifique os logs no portal do Azure
   - Confirme se todas as configurações estão definidas

### Logs da Aplicação
Para visualizar os logs:

```bash
az webapp log tail \
  --resource-group rg-sistema-rh \
  --name app-sistema-rh
```

## 💰 Estimativa de Custos

Para uma aplicação básica no Brasil Sul:

- **App Service Plan B1**: ~R$ 50/mês
- **SQL Database Basic**: ~R$ 30/mês  
- **Storage Account**: ~R$ 5/mês
- **Total estimado**: ~R$ 85/mês

*Valores aproximados e podem variar conforme o uso.*
