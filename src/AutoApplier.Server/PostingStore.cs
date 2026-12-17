using Dapper;
using Microsoft.Data.Sqlite;

namespace AutoApplier.Server;

public sealed class PostingStore(string connectionString)
{
    public IReadOnlySet<string> StoredJobIds(IEnumerable<string> jobIds)
    {
        using var connection = new SqliteConnection(connectionString);
        // Dapper expands a list parameter in IN into one parameter per ID.
        return connection.Query<string>("SELECT job_id FROM postings WHERE job_id IN @jobIds", new { jobIds })
            .ToHashSet();
    }
}
