namespace TechKnowledgeTester.Data;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task RunAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken) =>
        await RunAsync(
            async token =>
            {
                await operation(token);
                return true;
            },
            succeeded => succeeded,
            cancellationToken);

    public async Task<T> RunAsync<T>(Func<CancellationToken, Task<T>> operation, Func<T, bool> shouldSave, CancellationToken cancellationToken)
    {
        // Entities read or changed before this transaction could hold an old status or unsaved changes.
        context.ChangeTracker.Clear();

        // Leaving without a commit rolls the transaction back.
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        var result = await operation(cancellationToken);
        if (shouldSave(result))
        {
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return result;
    }
}
