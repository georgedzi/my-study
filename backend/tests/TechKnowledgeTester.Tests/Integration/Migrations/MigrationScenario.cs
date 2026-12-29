using Microsoft.Data.SqlClient;

namespace TechKnowledgeTester.Tests.Integration.Migrations;

/// <summary>
/// Existing data for one migration. The rows are written in SQL, because the entity classes match
/// only the newest version of the database.
/// </summary>
/// <param name="Migration">Full name of the migration, including its timestamp.</param>
/// <param name="FillSql">Adds rows to a database at the migration before this one.</param>
/// <param name="CheckAsync">Checks those rows after this migration has run.</param>
internal sealed record MigrationScenario(string Migration, string FillSql, Func<SqlConnection, CancellationToken, Task> CheckAsync);
