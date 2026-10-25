# SQL → C# API → React Dashboard

Source code for the series. One small dataset, followed through every layer:

| Video | Topic | Code |
|---|---|---|
| 1 | [Why Your SQL JOIN Loses Users (INNER vs LEFT JOIN)](https://youtu.be/1piP7GzHq9U) | `sql/01–05`, `GET /api/users/purchases`, `PurchasesDashboard.jsx` |
| 2 | [Your SQL COUNT Is Lying to You (GROUP BY + NULL Bug)](https://youtu.be/nW5tvN4XKIE) | `sql/06–08`, `GET /api/users/summary`, `CustomerSpending.jsx` |
| 3 | N+1 Problem in EF Core: 6 SQL Queries Instead of 1 | `api/N1Endpoints.cs`, `api/Diagnostics/SqlQueryCounter.cs`, `RequestWaterfall.jsx` |
| 4 | ASP.NET Core Web API Tutorial: 4 Errors Every Beginner Hits (EF Core + SQL Server) | `api/WebApiEndpoints.cs`, `UserDetail.jsx` |

Users without purchases can silently disappear from your app. This repo follows one small dataset through every layer and keeps every user visible:

1. **SQL Server**: `INNER JOIN` vs `LEFT JOIN`, and why `NULL` isn't an error.
2. **ASP.NET Core minimal API**: EF Core projects users into DTOs, and a user with no purchases gets an empty array (`[]`), not `null`.
3. **React**: a dashboard with loading, error, and empty states.

## The data

| Users | | Purchases | | | |
|---|---|---|---|---|---|
| **Id** | **Name** | **Id** | **UserId** | **Product** | **Amount** |
| 1 | Emma | 101 | 2 | Keyboard | 79.99 |
| 2 | James | 102 | 1 | Mouse | 24.99 |
| 3 | Sophia | 103 | 2 | Monitor | 249.99 |
| 4 | Liam | 104 | 4 | Headphones | 59.99 |
| 5 | Olivia | | | | |

Sophia and Olivia have no purchases. They are the users to watch.

## Project structure

```
sql/    SQL scripts: tables, data, JOINs (video 1), GROUP BY / COUNT / HAVING (video 2)
api/    ASP.NET Core minimal API (.NET 10, EF Core): GET /api/users/purchases, GET /api/users/summary, /api/n1/* (video 3), GET /api/users/{id} (video 4)
web/    React + Vite: PurchasesDashboard.jsx (video 1), CustomerSpending.jsx (video 2), RequestWaterfall.jsx (video 3), UserDetail.jsx (video 4)
```

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and [Node.js](https://nodejs.org/) 20 or newer.

### 1. Start the API

**Option A: SQL Server (as in the video)**

```bash
docker compose up -d          # SQL Server on localhost:1433
cd api
dotnet run                    # http://localhost:5080
```

If you already have SQL Server, change `ConnectionStrings:SqlServer` in `api/appsettings.json` and skip Docker.

**Option B: no database to install (SQLite)**

```bash
cd api
dotnet run --Database:Provider=Sqlite
```

Either way, the API creates the tables and the demo data on first run. Check it at
<http://localhost:5080/api/users/purchases>:

```json
[
  { "id": 1, "name": "Emma",   "purchases": [ { "id": 102, "product": "Mouse", "amount": 24.99 } ] },
  { "id": 2, "name": "James",  "purchases": [ { "id": 101, "product": "Keyboard", "amount": 79.99 },
                                              { "id": 103, "product": "Monitor",  "amount": 249.99 } ] },
  { "id": 3, "name": "Sophia", "purchases": [] },
  { "id": 4, "name": "Liam",   "purchases": [ { "id": 104, "product": "Headphones", "amount": 59.99 } ] },
  { "id": 5, "name": "Olivia", "purchases": [] }
]
```

### 2. Start the dashboard

```bash
cd web
npm install
npm run dev                   # http://localhost:5173
```

Vite forwards `/api` to the API on port 5080 (see `web/vite.config.js`).

### 3. Try the SQL

Run the scripts in `sql/` with SSMS, Azure Data Studio, or the VS Code `mssql` extension (SQL Server), in order:

| File | What it shows |
|---|---|
| `01-create-tables.sql` | `Users` and `Purchases` tables |
| `02-seed-data.sql` | The demo data |
| `03-inner-join.sql` | 4 rows: Sophia and Olivia are excluded |
| `04-left-join.sql` | 6 rows: Sophia and Olivia appear with `NULL` |
| `05-challenge-solution.sql` | ⚠ Spoiler: the challenge from the end of video 1 |
| `06-count-per-user.sql` | Video 2: the `COUNT(*)` bug (Sophia and Olivia get 1) and the fix with `COUNT(p.Id)` and `COALESCE` |
| `07-where-vs-having.sql` | Video 2: `WHERE` filters rows, `HAVING` filters groups |
| `08-challenge-one-purchase.sql` | ⚠ Spoiler: the challenge from the end of video 2 |

## Challenges

- **Video 1:** find every user who has no purchases, using `LEFT JOIN` and `WHERE`. Solution: `sql/05-challenge-solution.sql`.
- **Video 2:** list the users who have exactly one purchase, using `LEFT JOIN`, `GROUP BY` and `HAVING`. Solution: `sql/08-challenge-one-purchase.sql`.

## Video 2: the summary endpoint

<http://localhost:5080/api/users/summary> returns one row per user:

```json
[
  { "id": 1, "name": "Emma",   "purchaseCount": 1, "totalSpent": 24.99 },
  { "id": 2, "name": "James",  "purchaseCount": 2, "totalSpent": 329.98 },
  { "id": 3, "name": "Sophia", "purchaseCount": 0, "totalSpent": 0 },
  { "id": 4, "name": "Liam",   "purchaseCount": 1, "totalSpent": 59.99 },
  { "id": 5, "name": "Olivia", "purchaseCount": 0, "totalSpent": 0 }
]
```

- EF Core translates `u.Purchases.Sum(p => p.Amount)` into `COALESCE(SUM(...), 0.0)`, so users without purchases get `0`, not `null`.
- The API doesn't sort: `CustomerSpending.jsx` sorts the cards with `toSorted` and formats money with `Intl.NumberFormat`.
- SQLite can't `SUM` decimal columns in the database, so in SQLite mode the endpoint adds the amounts up in C#. With SQL Server it runs as shown in the video.
- Run the SQL scripts on SQL Server, not on the SQLite file the API creates: SQLite stores the amounts as text there, so `WHERE p.Amount > 100` in `07-where-vs-having.sql` would match every purchase.

## Video 3: the N+1 problem

Every API response has an `X-Sql-Queries` header with the number of SQL queries EF Core sent for that request (`api/Diagnostics/SqlQueryCounter.cs`, a `DbCommandInterceptor`). Try it:

```bash
curl -i http://localhost:5080/api/n1/loop      # X-Sql-Queries: 6
curl -i http://localhost:5080/api/n1/include   # X-Sql-Queries: 1
```

| Endpoint | What it does | SQL queries |
|---|---|---|
| `GET /api/n1/loop` | ❌ Loads the users, then the purchases of each user in a `foreach` | 6 |
| `GET /api/n1/include` | ✅ `Include(u => u.Purchases)`: one `LEFT JOIN` with full entities | 1 |
| `GET /api/n1/select` | ✅ `Select` into DTOs: one `LEFT JOIN`, only the columns the DTOs need | 1 |
| `GET /api/n1/tracking` | Entities in the change tracker: `Include` 9, `AsNoTracking` 0, `Select` 0 | 3 |
| `GET /api/n1/count-loop` | ❌ `CountAsync` inside a `foreach` | 6 |
| `GET /api/n1/count-select` | ✅ `u.Purchases.Count()` inside `Select`: one query with a `COUNT` subquery | 1 |

- **See the SQL:** in development, ASP.NET Core already logs every command EF Core sends (`Microsoft.EntityFrameworkCore.Database.Command`). Outside ASP.NET Core, add `.LogTo(Console.WriteLine, LogLevel.Information)` to the `DbContext` options, as in the video. To see one query without running it, call `.ToQueryString()` on it.
- **Lazy loading** (shown in the video) isn't enabled in this repo: it needs the `Microsoft.EntityFrameworkCore.Proxies` package, `.UseLazyLoadingProxies()` and `virtual` navigation properties. With it on, `/api/n1/loop` would run 6 queries even without the second query in the code.
- **React:** `RequestWaterfall.jsx` is what *not* to do: one request for `GET /api/users`, then one per card to `GET /api/users/{id}/purchases`. Open the Network tab: 1 + 5 requests. The fix is `PurchasesDashboard.jsx`: one request to `/api/users/purchases`. In `npm run dev`, React's `StrictMode` runs every effect twice, so you'll see each request twice (the first one is cancelled); `npm run build` + `npm run preview` shows the real count.

<details>
<summary>⚠ Spoiler: the challenge from the end of video 3</summary>

A `foreach` over 5 users with `SumAsync` inside runs **6 queries** (1 for the users + 1 per user). In one query:

```csharp
var totals = await db.Users
    .Select(u => new { u.Name, Total = u.Purchases.Sum(p => p.Amount) })
    .ToListAsync(); // SQL Server: a COALESCE(SUM(...), 0.0) subquery
```

(On SQLite, `Sum` over a `decimal` column can't run in the database; see the video 2 notes.)
</details>

## Video 4: four Web API errors every beginner hits

`GET /api/users/{id}` returns one user with their purchases, or **404** (`api/WebApiEndpoints.cs`). The mistakes from the video are there too, so you can see them happen. Run the API in Development (`dotnet run` does) to read the full errors:

| Endpoint | What you get |
|---|---|
| `GET /api/users/2` | ✅ 200 · James with Keyboard and Monitor (`Select` into DTOs) |
| `GET /api/users/3` | ✅ 200 · Sophia with `[]` (she really has no purchases) |
| `GET /api/users/99` | ✅ 404 |
| `GET /api/v4/mistakes/find/2` | ❌ 200 · James with `"purchases": []` (`FindAsync` without `Include`) |
| `GET /api/v4/mistakes/entity/2` | ❌ 500 · `A possible object cycle was detected` (`Include` + returning the entity) |
| `GET /api/v4/mistakes/null/99` | ❌ 200 · `null` instead of 404 |

- **Error 1** lives in `Program.cs`: comment out `AddDbContext` and every request fails with `Body was inferred but the method does not allow inferred body parameters`. ASP.NET Core can't find `db` among the registered services, so it assumes it comes from the request body.
- **React:** `UserDetail.jsx` checks `res.status` before reading the JSON: 404 shows "User not found".

## Notes

- Run the API and look at the log: EF Core translates the endpoint into `FROM "Users" ... LEFT JOIN "Purchases"`. Starting the query from `Users` is the C# version of the `LEFT JOIN` from the SQL part.
- The endpoint adds `.OrderBy(u => u.Id)`, which isn't shown in the video, so the response order is stable.
- The SQL Server password in `appsettings.json` and `docker-compose.yml` is for local demos only.

---

## 🇪🇸 En español

Código de la serie **SQL → API en C# → dashboard en React**. Los videos están en inglés, con subtítulos en español.

- **Video 1 (JOINs):** `sql/01–05`, `GET /api/users/purchases` y `PurchasesDashboard.jsx`.
- **Video 2 (COUNT y GROUP BY):** `sql/06–08`, `GET /api/users/summary` y `CustomerSpending.jsx`.
- **Video 3 (el problema N+1 en EF Core):** `api/N1Endpoints.cs` (`/api/n1/loop` = 6 consultas, `/api/n1/include` y `/api/n1/select` = 1), el encabezado `X-Sql-Queries` en cada respuesta y `RequestWaterfall.jsx` (la cascada de peticiones en React).
- **Video 4 (4 errores de Web API en ASP.NET Core):** `api/WebApiEndpoints.cs` (`GET /api/users/{id}` con 404, y los errores en `/api/v4/mistakes/*`) y `UserDetail.jsx`.

- **`sql/`**: tablas, datos, `INNER JOIN` (4 filas), `LEFT JOIN` (6 filas, con `NULL` para Sophia y Olivia) y la solución del reto.
- **`api/`**: API mínima en ASP.NET Core con EF Core. Devuelve a cada usuario con su lista de compras; quien no tiene compras recibe `[]`.
- **`web/`**: dashboard en React con estados de carga, error y "No purchases yet".

**Ejecutar:**
1. **API:** `cd api` y luego `dotnet run --Database:Provider=Sqlite`. No necesitas instalar SQL Server. También puedes usar `docker compose up -d` + `dotnet run`.
2. **Dashboard:** `cd web`, `npm install` y `npm run dev`. Abre <http://localhost:5173>.

**Retos:** video 1, los usuarios sin compras (`sql/05-challenge-solution.sql`); video 2, los usuarios con exactamente una compra (`sql/08-challenge-one-purchase.sql`).

## License

[MIT](LICENSE)
