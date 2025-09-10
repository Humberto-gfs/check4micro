# SessionApiMvcMySql — ASP.NET Core Web API (Controllers/Models) + MySQL + Redis

Abra no Visual Studio (`SessionApiMvcMySql.sln`) e use com **MySQL Workbench**.

## Endpoints (Swagger disponível)
- `GET /api/users/health`
- `POST /api/users/login/{usuarioId}` — usa Redis com fallback MySQL e TTL de 15 min
- `DELETE /api/users/logout/{usuarioId}` — remove chave do cache

## Variáveis de ambiente (padrões)
- `MYSQL_HOST=127.0.0.1`
- `MYSQL_PORT=3306`
- `MYSQL_DB=ecommerce`
- `MYSQL_USER=root`
- `MYSQL_PASSWORD=root`
- `REDIS_CONN=localhost:6379`
- `SESSION_TTL_MINUTES=15`

## Rodar
```bash
dotnet restore
dotnet run
```
Swagger: `http://localhost:5255/swagger`

## Banco de dados
Execute `sql/schema.sql` no MySQL Workbench para criar o banco e a tabela `usuarios` com um registro de exemplo (`u1`).
