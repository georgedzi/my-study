namespace TechKnowledgeTester.Data.Repositories;

public interface ITopicRepository
{
    /// <summary>Deletes a topic and everything below it. Returns false when there is no such topic.</summary>
    Task<bool> DeleteAsync(int topicId, CancellationToken cancellationToken);
}
