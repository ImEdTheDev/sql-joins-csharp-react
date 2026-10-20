using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace PurchasesApi.Diagnostics;

// Video 3: counts the SQL commands EF Core sends during each HTTP request
// and returns the number in the "X-Sql-Queries" response header.
public class SqlQueryCounter(IHttpContextAccessor http) : DbCommandInterceptor
{
    private const string Key = "SqlQueries";

    public static int Count(HttpContext context) =>
        context.Items.TryGetValue(Key, out var value) ? (int)value! : 0;

    private void Increment()
    {
        if (http.HttpContext is { } context)
            context.Items[Key] = Count(context) + 1;
    }

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        Increment();
        return result;
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        Increment();
        return ValueTask.FromResult(result);
    }

    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<object> result,
        CancellationToken cancellationToken = default)
    {
        Increment();
        return ValueTask.FromResult(result);
    }
}
