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
        connection.Execute("INSERT INTO postings (job_id) VALUES ('4300000001')");

        Database.ApplySchema(connectionString);

        Assert.Equal(["4300000001"], connection.Query<string>("SELECT job_id FROM postings"));
    }
}
