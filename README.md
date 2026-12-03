# ProjetoFinalDSIICrud – CRUD de Partida

API ASP.NET Core (net10.0) + EF Core + SQL Server.

## Como rodar no VS Code
1. Abra a pasta no VS Code (`File > Open Folder`).
2. No terminal:
   ```
   dotnet restore
   dotnet tool install --global dotnet-ef   # só na primeira vez
   dotnet ef migrations add MigracaoPartida
   dotnet ef database update
   dotnet run
   ```
3. Abra `ProjetoFinalDSIICrud.http` (extensão REST Client) e envie as requisições.

## Endpoints
| Método | Rota | Ação |
|---|---|---|
| GET | /api/partidas | Lista (filtros: idCampeonato, rodada, status) |
| GET | /api/partidas/{id} | Busca |
| POST | /api/partidas | Cria |
| PUT | /api/partidas/{id} | Atualiza |
| DELETE | /api/partidas/{id} | Exclui |
| PUT | /api/partidas/{id}/resultado | registrarResultado() |
| GET | /api/partidas/{id}/vencedor | definirVencedor() |

Status válidos: Agendada, EmAndamento, Finalizada, Cancelada.
