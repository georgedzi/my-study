namespace TechKnowledgeTester.Data;

/// <summary>
/// Runs one business operation as one transaction, opened before the operation reads anything (research R17).
/// Repositories never save; changes are saved here, once, at the end. An exception undoes everything.
/// </summary>
public interface IUnitOfWork
{
    Task RunAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken);

    /// <summary>
    /// Runs an operation that can fail without an exception. When <paramref name="shouldSave"/> refuses
    /// its result, everything is undone, and the result is still returned.
    /// </summary>
    Task<T> RunAsync<T>(Func<CancellationToken, Task<T>> operation, Func<T, bool> shouldSave, CancellationToken cancellationToken);
}
