using Microsoft.EntityFrameworkCore;

namespace TechKnowledgeTester.Data.Repositories;

public sealed class TopicRepository(AppDbContext context) : ITopicRepository
{
    public async Task<bool> DeleteAsync(int topicId, CancellationToken cancellationToken)
    {
        context.RequireTransaction();

        // SQL Server cannot cascade to these tables from Topic (see their configurations), so they go first.
        await context.DraftQuestions
            .Where(draft => context.Imports.Any(import => import.Id == draft.ImportId && import.TopicId == topicId)
                || context.ClaudeRequests.Any(request => request.Id == draft.RequestId && request.TopicId == topicId))
            .ExecuteDeleteAsync(cancellationToken);
        await context.ClaudeRequests.Where(request => request.TopicId == topicId).ExecuteDeleteAsync(cancellationToken);
        await context.Tests.Where(test => test.TopicId == topicId).ExecuteDeleteAsync(cancellationToken);

        return await context.Topics.Where(topic => topic.Id == topicId).ExecuteDeleteAsync(cancellationToken) > 0;
    }
}
