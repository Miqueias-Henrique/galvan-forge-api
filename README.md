# Galvan Forge API

API REST em ASP.NET Core para inventário de aliens e ranking de jogadores, com tema Ben 10 (Galvanianos e Mecamorfos).

> Projeto de estudo. Não é código de produção e não tem experiência profissional por trás. Foi feito para praticar C#/.NET, EF Core e SQL Server.

## Stack

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core com SQL Server
- Swagger (Swashbuckle)
- xUnit para testes de regra de negócio
- SQL Server 2022 via Docker Compose

## Como rodar

1. Crie um arquivo `.env` na raiz com a senha do SA (use uma senha forte):

   ```
   MSSQL_SA_PASSWORD=UmaSenhaForte!123
   ```

2. Suba o banco:

   ```
   docker compose up -d
   ```

3. Guarde a connection string fora do repositório com user-secrets:

   ```
   cd GalvanForge.Api
   dotnet user-secrets set "ConnectionStrings:GalvanForge" "Server=localhost,1433;Database=GalvanForge;User Id=sa;Password=UmaSenhaForte!123;TrustServerCertificate=True"
   ```

4. Gere e aplique a migration inicial:

   ```
   dotnet ef migrations add InitialCreate --project GalvanForge.Api
   dotnet ef database update --project GalvanForge.Api
   ```

5. Rode a API e abra o Swagger em `/swagger`:

   ```
   dotnet run --project GalvanForge.Api
   ```

6. Rode os testes:

   ```
   dotnet test GalvanForge.Tests
   ```

## Endpoints da v1

| Método | Rota | O que faz |
| --- | --- | --- |
| GET | `/api/aliens?page=1&pageSize=20` | Lista aliens paginados |
| GET | `/api/aliens/{id}` | Detalhe de um alien |
| POST | `/api/aliens` | Cria um alien |
| DELETE | `/api/aliens/{id}` | Remove um alien |
| POST | `/api/players` | Cria um jogador |
| GET | `/api/players/{id}` | Jogador com os aliens desbloqueados |
| POST | `/api/players/{id}/aliens/{alienId}` | Desbloqueia um alien (409 se já tiver) |
| POST | `/api/scores` | Registra a pontuação de uma missão |
| GET | `/api/leaderboard?top=10` | Ranking, agregado no SQL Server |

## Status

- [x] Modelos, DbContext com seed de aliens
- [x] Endpoints da v1
- [x] Regra de desbloqueio duplicado com teste
- [ ] Migration inicial (ainda não gerada, ver passo 4)
- [ ] Teste de integração com banco
- [ ] Deploy (fora da v1)
