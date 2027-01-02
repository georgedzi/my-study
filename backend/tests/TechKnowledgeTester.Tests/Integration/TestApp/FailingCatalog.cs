using TechKnowledgeTester.Business.QuestionTypes;

namespace TechKnowledgeTester.Tests.Integration.TestApp;

/// <summary>A service with a bug, for tests of unexpected errors.</summary>
internal sealed class FailingCatalog : IQuestionTypeCatalog
{
    public const string Message = @"Could not read C:\Users\someone\secret.txt";

    public IReadOnlyList<QuestionTypeInfo> All => throw new InvalidOperationException(Message);

    public QuestionTypeInfo? Find(string name) => throw new InvalidOperationException(Message);
}
