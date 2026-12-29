namespace TechKnowledgeTester.Data.Options;

/// <summary>Where the app keeps its data (research R11).</summary>
public sealed class DataOptions
{
    public const string DirectoryKey = "Data:Directory";
    public const string ConnectionStringName = "App";
    public const string DefaultConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=TechKnowledgeTester;Trusted_Connection=True";

    private const string AppFolderName = "TechKnowledgeTester";
    private const string BackupFolderName = "backups";

    public static string DefaultDirectory { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppFolderName);

    /// <summary>Folder for uploads and backups, outside the project folder.</summary>
    public string Directory { get; set; } = DefaultDirectory;

    public string ConnectionString { get; set; } = DefaultConnectionString;

    public string BackupDirectory => Path.Combine(Directory, BackupFolderName);
}
