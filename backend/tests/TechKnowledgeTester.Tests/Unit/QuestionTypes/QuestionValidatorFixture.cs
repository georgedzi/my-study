using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using TechKnowledgeTester.Business;
using TechKnowledgeTester.Business.QuestionTypes;
using TechKnowledgeTester.Business.Results;
using TechKnowledgeTester.Models.Enums;

namespace TechKnowledgeTester.Tests.Unit.QuestionTypes;

/// <summary>The validator as the app registers it, and each schema's example to change and check.</summary>
public sealed class QuestionValidatorFixture : IDisposable
{
    private readonly ServiceProvider _services = new ServiceCollection()
        .AddBusinessServices()
        .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });

    public QuestionTypeCatalog Catalog => _services.GetRequiredService<QuestionTypeCatalog>();

    public JsonObject Example(QuestionType type) => JsonObject.Create(Catalog.Get(type).Example.Clone())!;

    public IReadOnlyList<ValidationError> Validate(JsonNode question) => Validate(JsonSerializer.SerializeToElement(question));

    public IReadOnlyList<ValidationError> Validate(JsonElement question) =>
        _services.GetRequiredService<IQuestionValidator>().Validate(question);

    public void Dispose() => _services.Dispose();
}
