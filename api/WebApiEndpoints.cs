using Microsoft.EntityFrameworkCore;
using PurchasesApi.Data;
using PurchasesApi.Dtos;

namespace PurchasesApi;

// Video 4: four errors every beginner hits in an ASP.NET Core Web API, and their fixes.
// Error 1 (the DbContext isn't registered) lives in Program.cs: remove AddDbContext and every request
// fails with "Body was inferred but the method does not allow inferred body parameters".
public static class WebApiEndpoints
{
    public static void MapWebApiEndpoints(this WebApplication app)
    {
        // ✅ The endpoint from the video: one user with their purchases, or 404.
        app.MapGet("/api/users/{id}", async (int id, AppDbContext db) =>
        {
            var user = await db.Users
                .Where(u => u.Id == id)
                .Select(u => new UserPurchasesDto(
                    u.Id,
                    u.Name,
                    u.Purchases.Select(p => new PurchaseDto(p.Id, p.Product, p.Amount)).ToList()))
                .FirstOrDefaultAsync();

            return user is null ? Results.NotFound() : Results.Ok(user);
        });

        // The mistakes, so you can see them happen (run the API in Development to read the errors).
        var mistakes = app.MapGroup("/api/v4/mistakes");

        // ❌ Error 2: FindAsync loads the user but not the purchases → James comes back with "purchases": [].
        mistakes.MapGet("/find/{id}", async (int id, AppDbContext db) => await db.Users.FindAsync(id));

        // ❌ Error 3: Include + returning the entity → each purchase points back to its user:
        // "A possible object cycle was detected" (500).
        mistakes.MapGet("/entity/{id}", async (int id, AppDbContext db) =>
            await db.Users.Include(u => u.Purchases).FirstOrDefaultAsync(u => u.Id == id));

        // ❌ Error 4: a missing user → 200 OK with the body null, instead of 404.
        mistakes.MapGet("/null/{id}", async (int id, AppDbContext db) =>
            await db.Users
                .Where(u => u.Id == id)
                .Select(u => new UserPurchasesDto(
                    u.Id,
                    u.Name,
                    u.Purchases.Select(p => new PurchaseDto(p.Id, p.Product, p.Amount)).ToList()))
                .FirstOrDefaultAsync());
    }
}
