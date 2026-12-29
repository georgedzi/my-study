using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;

namespace TechKnowledgeTester.Data;

/// <summary>Database steps that are only correct inside a unit of work.</summary>
public static class TransactionExtensions
{
    /// <summary>
    /// Reads a row before its status is changed. A second writer waits here until the first has finished,
    /// and then sees the new status (research R17).
    /// </summary>
    public static Task<TEntity?> FindForUpdateAsync<TEntity>(this AppDbContext context, int id, CancellationToken cancellationToken)
        where TEntity : class
    {
        context.RequireTransaction();
        var table = context.Model.FindEntityType(typeof(TEntity))?.GetTableName()
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} has no table.");

        // The table name comes from the model, never from input. The id is sent as a parameter.
        var sql = FormattableStringFactory.Create($"SELECT * FROM [{table}] WITH (UPDLOCK, ROWLOCK) WHERE [Id] = {{0}}", id);
        return context.Set<TEntity>().FromSql(sql).SingleOrDefaultAsync(cancellationToken);
    }

    /// <summary>Refuses work in several steps that could be left half done.</summary>
    public static void RequireTransaction(this AppDbContext context)
    {
        if (context.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException($"Run this inside {nameof(IUnitOfWork)}.");
        }
    }
}
