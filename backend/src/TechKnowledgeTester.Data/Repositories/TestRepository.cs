using Microsoft.EntityFrameworkCore;

namespace TechKnowledgeTester.Data.Repositories;

public sealed class TestRepository(AppDbContext context) : ITestRepository
{
    public async Task<bool> DeleteAsync(int testId, CancellationToken cancellationToken)
    {
        context.RequireTransaction();

        // SQL Server cannot clear this link itself (see ClaudeRequestConfiguration).
        await context.ClaudeRequests
            .Where(request => request.TestId == testId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(request => request.TestId, (int?)null), cancellationToken);

        return await context.Tests.Where(test => test.Id == testId).ExecuteDeleteAsync(cancellationToken) > 0;
    }
}
