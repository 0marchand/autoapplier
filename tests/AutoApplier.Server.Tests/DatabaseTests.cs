using Dapper;
using Microsoft.Data.Sqlite;

namespace AutoApplier.Server.Tests;

public class DatabaseTests
{
    [Fact]
    public void Applying_the_schema_to_a_missing_file_creates_the_database_with_postings()
    {
        var path = TestServer.NewDatabasePath();
        Assert.False(File.Exists(path));

        Database.ApplySchema(Database.ConnectionString(path));

        Assert.True(File.Exists(path));
        using var connection = new SqliteConnection(Database.ConnectionString(path));
        Assert.Equal(1, connection.ExecuteScalar<int>("SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = 'postings'"));
    }

    [Fact]
    public void Applying_the_schema_to_an_existing_database_keeps_its_rows()
    {
        var connectionString = Database.ConnectionString(TestServer.NewDatabasePath());
        Database.ApplySchema(connectionString);
        using var connection = new SqliteConnection(connectionString);
        connection.Execute(
            """
            INSERT INTO postings (job_id, title, company, place, age, applicants, apply_type, description, length, hash, captured_at)
            VALUES ('4300000001', 't', 'c', 'p', 'a', 'n', 'e', 'd', 1, 'h', '2026-12-22T00:00:00Z')
            """);

        Database.ApplySchema(connectionString);

        Assert.Equal(["4300000001"], connection.Query<string>("SELECT job_id FROM postings"));
    }

    [Fact]
    public void Applying_the_schema_to_a_version_1_database_adds_the_posting_columns()
    {
        var connectionString = Database.ConnectionString(TestServer.NewDatabasePath());
        using var connection = new SqliteConnection(connectionString);
        connection.Execute("CREATE TABLE postings (job_id TEXT PRIMARY KEY) STRICT; PRAGMA user_version = 1");

        Database.ApplySchema(connectionString);

        Assert.Equal(
            ["job_id", "title", "company", "place", "age", "applicants", "apply_type", "description", "length", "hash", "captured_at"],
            connection.Query<string>("SELECT name FROM pragma_table_info('postings') ORDER BY cid"));
    }

    [Fact]
    public void Applying_the_schema_recovers_from_a_crash_right_after_the_table_was_dropped()
    {
        var connectionString = Database.ConnectionString(TestServer.NewDatabasePath());
        using var connection = new SqliteConnection(connectionString);
        connection.Execute("PRAGMA user_version = 1");

        Database.ApplySchema(connectionString);

        Assert.Equal(1, connection.ExecuteScalar<int>("SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = 'postings'"));
    }
}
