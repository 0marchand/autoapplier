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

    // False when the job is already stored; its row stays as it is.
    public bool TryStore(string jobId, PostingHeader header, string description, int length, string hash, DateTime capturedAtUtc)
    {
        using var connection = new SqliteConnection(connectionString);
        var rowsWritten = connection.Execute(
            """
            INSERT INTO postings (job_id, title, company, place, age, applicants, apply_type, description, length, hash, captured_at)
            VALUES (@jobId, @Title, @Company, @Place, @Age, @Applicants, @ApplyType, @description, @length, @hash, @capturedAt)
            ON CONFLICT (job_id) DO NOTHING
            """,
            new
            {
                jobId, header.Title, header.Company, header.Place, header.Age, header.Applicants, header.ApplyType,
                description, length, hash,
                // "O" is ISO-8601, ending in Z for a UTC time.
                capturedAt = capturedAtUtc.ToString("O"),
            });
        return rowsWritten == 1;
    }
}
