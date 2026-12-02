# Deploy no Azure (App Service + Azure SQL)

Passo a passo para publicar a API no plano gratuito do Azure. Os comandos rodam na sua máquina com a Azure CLI (`az`) instalada.

> Não coloque senhas no repositório. Use as variáveis abaixo só no seu terminal.

## 0. Variáveis

```bash
RG=galvan-forge-rg
LOC=brazilsouth
SQL_SERVER=galvan-forge-sql-$RANDOM      # nome precisa ser único no Azure
SQL_USER=sqladmin
SQL_PASS='TROQUE-por-uma-senha-forte!'
APP_NAME=galvan-forge-api-$RANDOM        # vira https://APP_NAME.azurewebsites.net
```

## 1. Login e grupo de recursos

```bash
az login
az group create --name $RG --location $LOC
```

## 2. Azure SQL (banco)

```bash
az sql server create --name $SQL_SERVER --resource-group $RG --location $LOC \
  --admin-user $SQL_USER --admin-password "$SQL_PASS"

# Permite que os serviços do Azure (o App Service) acessem o servidor
az sql server firewall-rule create --resource-group $RG --server $SQL_SERVER \
  --name AllowAzureServices --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0

# Banco com o free offer (serverless, pausa quando ocioso). Confira as opções com `az sql db create --help`.
az sql db create --resource-group $RG --server $SQL_SERVER --name GalvanForge \
  --edition GeneralPurpose --family Gen5 --compute-model Serverless \
  --capacity 1 --auto-pause-delay 60 \
  --use-free-limit true --free-limit-exhaustion-behavior AutoPause
```

Connection string para usar no App Service:

```
Server=tcp:SEU_SERVIDOR.database.windows.net,1433;Initial Catalog=GalvanForge;User ID=sqladmin;Password=SUA_SENHA;Encrypt=True;TrustServerCertificate=False;
```

## 3. App Service (API)

Confira a versão de .NET disponível antes de criar:

```bash
az webapp list-runtimes --os linux | grep -i dotnet
```

Crie o plano gratuito e o app:

```bash
az appservice plan create --name galvan-forge-plan --resource-group $RG --sku F1 --is-linux
az webapp create --resource-group $RG --plan galvan-forge-plan --name $APP_NAME --runtime "DOTNETCORE:10.0"
```

Configure a connection string como variável de ambiente (o ASP.NET Core lê `ConnectionStrings__GalvanForge`):

```bash
az webapp config appsettings set --resource-group $RG --name $APP_NAME \
  --settings "ConnectionStrings__GalvanForge=Server=tcp:$SQL_SERVER.database.windows.net,1433;Initial Catalog=GalvanForge;User ID=$SQL_USER;Password=$SQL_PASS;Encrypt=True;TrustServerCertificate=False;"
```

## 4. Publicar o código

Na raiz do repositório:

```bash
az webapp up --resource-group $RG --name $APP_NAME --runtime "DOTNETCORE:10.0" --sku F1
```

Alternativa com o Dockerfile do repo: criar um Azure Container Registry, dar `az acr build` e apontar o App Service para a imagem.

## 5. Migration

O banco novo está vazio. Gere a migration no seu computador e aplique no Azure apontando a connection string de produção:

```bash
dotnet ef migrations add InitialCreate --project GalvanForge.Api
dotnet ef database update --project GalvanForge.Api --connection "Server=tcp:$SQL_SERVER.database.windows.net,1433;Initial Catalog=GalvanForge;User ID=$SQL_USER;Password=$SQL_PASS;Encrypt=True;TrustServerCertificate=False;"
```

## 6. Conferir

- Swagger: `https://APP_NAME.azurewebsites.net/swagger`
- Raiz: `https://APP_NAME.azurewebsites.net/` redireciona para o Swagger.

## Custos e limites

- App Service F1 é gratuito, mas com cota de CPU e sem domínio customizado nem SLA.
- Azure SQL com free offer tem uma cota mensal gratuita. Ao esgotar, o banco pausa (AutoPause) em vez de cobrar.
- Confira o consumo em Cost Management depois de deployar.

## Limpeza

Para apagar tudo e parar qualquer cobrança:

```bash
az group delete --name $RG --yes --no-wait
```
