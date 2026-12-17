using Dapper;
using Microsoft.Data.Sqlite;

namespace AutoApplier.Server;

public static class Database
{
    // Beside the server's own folder, so only the published copy reaches real data;
    // a bin copy (tests, dotnet run) gets a throwaway file.
    public static string DefaultPath =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "autoapplier.db"));

    public static string ConnectionString(string path) =>
        new SqliteConnectionStringBuilder { DataSource = Path.GetFullPath(path) }.ToString();

    // Numbered steps: PRAGMA user_version records how many have run. Add new steps at the end.
    private static readonly string[] SchemaSteps =
    [
        "CREATE TABLE postings (job_id TEXT PRIMARY KEY) STRICT",
    ];

    public static void ApplySchema(string connectionString)
    {
        using var connection = new SqliteConnection(connectionString);
        var applied = connection.ExecuteScalar<int>("PRAGMA user_version");
        for (var step = applied; step < SchemaSteps.Length; step++)
        {
            connection.Execute(SchemaSteps[step]);
            // PRAGMA takes no parameters; step is an int, so formatting it in is safe.
            connection.Execute($"PRAGMA user_version = {step + 1}");
        }
    }
}
