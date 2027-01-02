using Microsoft.Extensions.DependencyInjection;
using TechKnowledgeTester.Business.QuestionTypes;

namespace TechKnowledgeTester.Business;

public static class BusinessServiceRegistration
{
    /// <summary>Registers the Business layer. The question type services hold only fixed data, so they are shared.</summary>
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddSingleton<QuestionTypeCatalog>();
        services.AddSingleton<IQuestionTypeCatalog>(provider => provider.GetRequiredService<QuestionTypeCatalog>());
        services.AddSingleton<SchemaChecker>();
        services.AddSingleton<IQuestionValidator, QuestionValidator>();
        services.AddSingleton<ICrossFieldRule, MultipleChoiceRule>();
        services.AddSingleton<ICrossFieldRule, MultipleSelectRule>();
        services.AddSingleton<ICrossFieldRule, FillInCodeRule>();
        services.AddSingleton<ICrossFieldRule, SpotTheBugRule>();
        services.AddSingleton<ICrossFieldRule, OrderCodeRule>();
        services.AddSingleton<ICrossFieldRule, MatchingRule>();
        return services;
    }
}
