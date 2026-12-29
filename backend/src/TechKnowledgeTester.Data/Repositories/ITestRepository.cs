namespace TechKnowledgeTester.Data.Repositories;

public interface ITestRepository
{
    /// <summary>Deletes a test with its questions and attempts. Returns false when there is no such test.</summary>
    Task<bool> DeleteAsync(int testId, CancellationToken cancellationToken);
}
