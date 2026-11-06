using Microsoft.EntityFrameworkCore;
using PurchasesApi.Data;
using PurchasesApi.Dtos;

namespace PurchasesApi;

// Video 3: the N+1 problem and its fixes, side by side.
// Every response has an "X-Sql-Queries" header with the number of SQL queries it took.
public static class N1Endpoints
{
    public static void MapN1Endpoints(this WebApplication app)
    {
        var n1 = app.MapGroup("/api/n1");

        // ❌ N+1: one query for the users, then one more per user (6 for 5 users).
        n1.MapGet("/loop", async (AppDbContext db) =>
        {
            var users = await db.Users.OrderBy(u => u.Id).ToListAsync();
            var result = new List<UserPurchasesDto>();

            foreach (var user in users)
            {
                var purchases = await db.Purchases
                    .Where(p => p.UserId == user.Id)
                    .Select(p => new PurchaseDto(p.Id, p.Product, p.Amount))
                    .ToListAsync();
                result.Add(new UserPurchasesDto(user.Id, user.Name, purchases));
            }
            return result;
        });

        // ✅ Fix 1: Include loads the users and their purchases in one LEFT JOIN.
        n1.MapGet("/include", async (AppDbContext db) =>
        {
            var users = await db.Users
                .Include(u => u.Purchases)
                .OrderBy(u => u.Id)
                .ToListAsync();

            return users.Select(u => new UserPurchasesDto(
                u.Id,
                u.Name,
                u.Purchases.Select(p => new PurchaseDto(p.Id, p.Product, p.Amount)).ToList()));
        });

        // ✅ Fix 2: Select reads only the columns the DTOs need, also in one query
        // (the same query as GET /api/users/purchases from video 1).
        n1.MapGet("/select", async (AppDbContext db) =>
            await db.Users
                .OrderBy(u => u.Id)
                .Select(u => new UserPurchasesDto(
                    u.Id,
                    u.Name,
                    u.Purchases.Select(p => new PurchaseDto(p.Id, p.Product, p.Amount)).ToList()))
                .ToListAsync());

        // Change tracking: how many entities EF Core keeps a snapshot of after each query.
        n1.MapGet("/tracking", async (AppDbContext db) =>
        {
            await db.Users.Include(u => u.Purchases).ToListAsync();
            var include = db.ChangeTracker.Entries().Count(); // 9: 5 users + 4 purchases
            db.ChangeTracker.Clear();

            await db.Users.AsNoTracking().Include(u => u.Purchases).ToListAsync();
            var noTracking = db.ChangeTracker.Entries().Count(); // 0

            await db.Users.Select(u => new { u.Name, Count = u.Purchases.Count }).ToListAsync();
            var select = db.ChangeTracker.Entries().Count(); // 0: projections are never tracked

            return new { include, noTracking, select };
        });

        // ❌ CountAsync in a loop: 1 + 5 COUNT queries.
        n1.MapGet("/count-loop", async (AppDbContext db) =>
        {
            var users = await db.Users.OrderBy(u => u.Id).ToListAsync();
            var counts = new Dictionary<string, int>();

            foreach (var user in users)
                counts[user.Name] = await db.Purchases.CountAsync(p => p.UserId == user.Id);

            return counts;
        });

        // ✅ Count inside Select: one query with a COUNT subquery.
        n1.MapGet("/count-select", async (AppDbContext db) =>
            await db.Users
                .OrderBy(u => u.Id)
                .Select(u => new { u.Name, Count = u.Purchases.Count() })
                .ToListAsync());

        // For the React request waterfall: the list of users, then one user's purchases.
        app.MapGet("/api/users", async (AppDbContext db) =>
            await db.Users.OrderBy(u => u.Id).Select(u => new { u.Id, u.Name }).ToListAsync());

        // Video 4 challenge: a user that doesn't exist is a 404; a user with no purchases is 200 with [].
        app.MapGet("/api/users/{id:int}/purchases", async (int id, AppDbContext db) =>
        {
            if (!await db.Users.AnyAsync(u => u.Id == id))
                return Results.NotFound();

            var purchases = await db.Purchases
                .Where(p => p.UserId == id)
                .OrderBy(p => p.Id)
                .Select(p => new PurchaseDto(p.Id, p.Product, p.Amount))
                .ToListAsync();
            return Results.Ok(purchases);
        });
    }
}
