using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace TechKnowledgeTester.Data.Options;

/// <summary>Stops the app at startup, naming the setting, when it could not find its data.</summary>
internal sealed class DataOptionsValidator : IValidateOptions<DataOptions>
{
    private const string ConnectionStringKey = $"ConnectionStrings:{DataOptions.ConnectionStringName}";

    public ValidateOptionsResult Validate(string? name, DataOptions options)
    {
        var problems = new List<string>();
        if (!Path.IsPathFullyQualified(options.Directory))
        {
            problems.Add($"{DataOptions.DirectoryKey} must be a full path, such as C:\\Study.");
        }

        if (!NamesServerAndDatabase(options.ConnectionString))
        {
            problems.Add($"{ConnectionStringKey} must be a SQL Server connection string with a server and a database.");
        }

        return problems.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(problems);
    }

    private static bool NamesServerAndDatabase(string connectionString)
    {
        try
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            return !string.IsNullOrWhiteSpace(builder.DataSource) && !string.IsNullOrWhiteSpace(builder.InitialCatalog);
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException)
        {
            // The message could repeat a password from the connection string, so it is left out.
            return false;
        }
    }
}
