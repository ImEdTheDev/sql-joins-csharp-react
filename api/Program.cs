using Microsoft.EntityFrameworkCore;
using PurchasesApi;
using PurchasesApi.Data;
using PurchasesApi.Diagnostics;
using PurchasesApi.Dtos;

var builder = WebApplication.CreateBuilder(args);

// The video uses SQL Server. Set "Database:Provider" to "Sqlite" to run without installing SQL Server.
var provider = builder.Configuration["Database:Provider"] ?? "SqlServer";

// Video 3: counts the SQL queries of each request (X-Sql-Queries header).
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<SqlQueryCounter>();

builder.Services.AddDbContext<AppDbContext>((services, options) =>
{
    options.AddInterceptors(services.GetRequiredService<SqlQueryCounter>());

    if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
        options.UseSqlite(builder.Configuration.GetConnectionString("Sqlite"));
    else
        options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
});

var app = builder.Build();

// Video 3: adds the number of SQL queries of the request to the response.
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Sql-Queries"] = SqlQueryCounter.Count(context).ToString();
        return Task.CompletedTask;
    });
    await next();
});

// Creates the database with the demo data (5 users, 4 purchases) the first time it runs.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}

// The endpoint from the video.
app.MapGet("/api/users/purchases", async (AppDbContext db) =>
{
    var users = await db.Users
        .OrderBy(u => u.Id) // not shown in the video: keeps the output order stable
        .Select(u => new UserPurchasesDto(
            u.Id,
            u.Name,
            u.Purchases
                .Select(p => new PurchaseDto(
                    p.Id,
                    p.Product,
                    p.Amount))
                .ToList()
        ))
        .ToListAsync();

    return Results.Ok(users);
});

// Video 2: purchases and total spent per user.
app.MapGet("/api/users/summary", async (AppDbContext db) =>
{
    if (db.Database.IsSqlite())
    {
        // Not in the video: SQLite can't SUM decimal columns in the database,
        // so in SQLite mode the amounts are loaded and added up in C#.
        var rows = await db.Users
            .OrderBy(u => u.Id)
            .Select(u => new { u.Id, u.Name, Amounts = u.Purchases.Select(p => p.Amount).ToList() })
            .ToListAsync();

        return Results.Ok(rows.Select(r => new UserSummaryDto(r.Id, r.Name, r.Amounts.Count, r.Amounts.Sum())));
    }

    var users = await db.Users
        .OrderBy(u => u.Id) // not shown in the video: keeps the output order stable
        .Select(u => new UserSummaryDto(
            u.Id,
            u.Name,
            u.Purchases.Count(),
            u.Purchases.Sum(p => p.Amount))) // EF Core: COALESCE(SUM(...), 0.0)
        .ToListAsync();

    return Results.Ok(users);
});

// Video 3: the N+1 problem and its fixes (N1Endpoints.cs).
app.MapN1Endpoints();

// Video 4: the Web API errors every beginner hits (WebApiEndpoints.cs).
app.MapWebApiEndpoints();

app.Run();
