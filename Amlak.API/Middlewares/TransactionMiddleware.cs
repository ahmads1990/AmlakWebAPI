using Microsoft.EntityFrameworkCore;
using Amlak.Application.Interfaces;
using Amlak.Infrastructure.Persistence;

namespace Amlak.API.Middlewares;

public class TransactionMiddleware
{
    private readonly RequestDelegate _next;

    public TransactionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
    {
        // Only wrap state-mutating requests (POST, PUT, DELETE, PATCH)
        var isMutatingMethod = HttpMethods.IsPost(context.Request.Method) ||
                               HttpMethods.IsPut(context.Request.Method) ||
                               HttpMethods.IsDelete(context.Request.Method) ||
                               HttpMethods.IsPatch(context.Request.Method);

        if (!isMutatingMethod)
        {
            await _next(context);
            return;
        }

        var executionStrategy = dbContext.Database.CreateExecutionStrategy();

        await executionStrategy.ExecuteAsync(async () =>
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                await _next(context);

                if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
                {
                    await transaction.CommitAsync();
                }
                else
                {
                    await transaction.RollbackAsync();
                }
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        });
    }
}
