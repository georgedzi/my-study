using System.Reflection;
using System.Text.RegularExpressions;

namespace TechKnowledgeTester.Tests.Architecture;

/// <summary>
/// Rules from the constitution that are checked by reading types or source text.
/// Each returns a list of problems, empty when the rule holds, so a failure names every offender.
/// </summary>
internal static partial class ArchitectureRules
{
    private const BindingFlags PublicMembers = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    /// <summary>
    /// Principle VII: one public type per file, named after the file. Relies on file-scoped namespaces,
    /// which .editorconfig enforces, so top-level types start at the beginning of a line.
    /// Generated migration files are named after their class with a timestamp in front.
    /// </summary>
    public static IReadOnlyList<string> FindFileTypeProblems(string fileName, string source)
    {
        var expectedName = MigrationTimestamp().Replace(Path.GetFileNameWithoutExtension(fileName), string.Empty);
        var names = PublicTopLevelType().Matches(source).Select(match => match.Groups["name"].Value).ToList();

        if (names.Count > 1)
        {
            return [$"{fileName} declares {names.Count} public types: {string.Join(", ", names)}"];
        }

        if (names.Count == 1 && names[0] != expectedName)
        {
            return [$"{fileName} declares public type {names[0]}, which belongs in {names[0]}.cs"];
        }

        return [];
    }

    /// <summary>
    /// Technology Standards: input and output calls accept a cancellation token.
    /// </summary>
    public static IReadOnlyList<string> FindAsyncMethodsWithoutCancellationToken(IEnumerable<Type> interfaces) =>
        interfaces
            .SelectMany(type => type.GetMethods(PublicMembers).Select(method => (type, method)))
            .Where(pair => IsAsync(pair.method.ReturnType))
            .Where(pair => !pair.method.GetParameters().Any(parameter => parameter.ParameterType == typeof(CancellationToken)))
            .Select(pair => $"{pair.type.FullName}.{pair.method.Name} is asynchronous but takes no CancellationToken")
            .ToList();

    /// <summary>
    /// Lists every type whose public surface uses a forbidden type, including inside generic
    /// arguments and arrays, such as Task&lt;IQueryable&lt;T&gt;&gt;.
    /// </summary>
    public static IReadOnlyList<string> FindExposures(IEnumerable<Type> types, Func<Type, bool> isForbidden) =>
        types
            .SelectMany(type => ExposedTypes(type).Where(isForbidden).Select(exposed => $"{type.FullName} exposes {exposed.FullName ?? exposed.Name}"))
            .Distinct()
            .ToList();

    public static bool IsQueryable(Type type) => typeof(System.Linq.IQueryable).IsAssignableFrom(type);

    private static bool IsAsync(Type returnType)
    {
        if (returnType == typeof(Task) || returnType == typeof(ValueTask))
        {
            return true;
        }

        if (!returnType.IsGenericType)
        {
            return false;
        }

        var definition = returnType.GetGenericTypeDefinition();
        return definition == typeof(Task<>) || definition == typeof(ValueTask<>) || definition == typeof(IAsyncEnumerable<>);
    }

    private static IEnumerable<Type> ExposedTypes(Type type)
    {
        var direct = new List<Type>();
        if (type.BaseType is not null)
        {
            direct.Add(type.BaseType);
        }

        direct.AddRange(type.GetProperties(PublicMembers).Select(property => property.PropertyType));
        direct.AddRange(type.GetFields(PublicMembers).Select(field => field.FieldType));
        foreach (var method in type.GetMethods(PublicMembers))
        {
            direct.Add(method.ReturnType);
            direct.AddRange(method.GetParameters().Select(parameter => parameter.ParameterType));
        }

        direct.AddRange(type.GetConstructors().SelectMany(constructor => constructor.GetParameters()).Select(parameter => parameter.ParameterType));
        return direct.SelectMany(Expand).Distinct();
    }

    private static IEnumerable<Type> Expand(Type type)
    {
        if (type.HasElementType)
        {
            return Expand(type.GetElementType()!);
        }

        if (type.IsGenericType)
        {
            return type.GetGenericArguments().SelectMany(Expand).Prepend(type);
        }

        return [type];
    }

    [GeneratedRegex(@"^(?:\[[^\]\r\n]*\]\s*)*public\s+(?:(?:static|sealed|abstract|partial|readonly|ref|unsafe|new)\s+)*(?:record\s+(?:class\s+|struct\s+)?|class\s+|struct\s+|interface\s+|enum\s+|delegate\s+[^\r\n(]*?\s)(?<name>\w+)", RegexOptions.Multiline)]
    private static partial Regex PublicTopLevelType();

    [GeneratedRegex(@"^\d{14}_")]
    private static partial Regex MigrationTimestamp();
}
