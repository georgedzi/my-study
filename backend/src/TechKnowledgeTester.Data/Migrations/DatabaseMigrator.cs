using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TechKnowledgeTester.Data.Options;

namespace TechKnowledgeTester.Data.Migrations;

public sealed partial class DatabaseMigrator(
    AppDbContext context,
    IOptions<DataOptions> options,
    TimeProvider timeProvider,
    ILogger<DatabaseMigrator> logger) : IDatabaseMigrator
{
    private const string BackupTimeFormat = "yyyyMMdd'T'HHmmssfff'Z'";

    // A backup or migration can take far longer than the 30 seconds allowed for a query.
    private static readonly TimeSpan _commandTimeout = TimeSpan.FromMinutes(10);

    public async Task MigrateAsync(CancellationToken cancellationToken)
    {
        var pending = (await context.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();
        if (pending.Count == 0)
        {
            return;
        }

        var normalTimeout = context.Database.GetCommandTimeout();
        context.Database.SetCommandTimeout(_commandTimeout);

        // Unlike CanConnectAsync, this throws when the server cannot be reached, so a backup is never skipped by mistake.
        if (await context.GetService<IRelationalDatabaseCreator>().ExistsAsync(cancellationToken))
        {
            await BackUpAsync(cancellationToken);
        }

        await context.Database.MigrateAsync(cancellationToken);
        context.Database.SetCommandTimeout(normalTimeout);
        LogMigrated(pending.Count);
    }

    private async Task BackUpAsync(CancellationToken cancellationToken)
    {
        var database = context.Database.GetDbConnection().Database;
        var time = timeProvider.GetUtcNow().ToString(BackupTimeFormat, CultureInfo.InvariantCulture);
        var directory = Directory.CreateDirectory(options.Value.BackupDirectory);
        var path = Path.Combine(directory.FullName, $"{database}-{time}.bak");

        await context.Database.ExecuteSqlAsync($"BACKUP DATABASE {database} TO DISK = {path} WITH CHECKSUM", cancellationToken);
        LogBackedUp(path);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Backed up the database to {Path}")]
    private partial void LogBackedUp(string path);

    [LoggerMessage(Level = LogLevel.Information, Message = "Applied {Count} database migrations")]
    private partial void LogMigrated(int count);
}
