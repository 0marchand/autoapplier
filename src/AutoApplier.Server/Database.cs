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
        // Drops the rows: allowed until stage 1 is complete (docs/spec.md, Data model).
        // IF EXISTS: a crash right after the drop must not block the next start.
        """
        DROP TABLE IF EXISTS postings;
        CREATE TABLE postings (
            job_id      TEXT NOT NULL PRIMARY KEY,
            title       TEXT NOT NULL,
            company     TEXT NOT NULL,
            place       TEXT NOT NULL,
            age         TEXT NOT NULL,
            applicants  TEXT NOT NULL,
            apply_type  TEXT NOT NULL,
            description TEXT NOT NULL,
            length      INTEGER NOT NULL,
            hash        TEXT NOT NULL,
            captured_at TEXT NOT NULL
        ) STRICT
        """,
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
