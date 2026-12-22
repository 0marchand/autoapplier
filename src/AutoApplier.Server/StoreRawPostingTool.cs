using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace AutoApplier.Server;

[McpServerToolType]
public static class StoreRawPostingTool
{
    // Destructive defaults to true in MCP; this tool only ever adds a row.
    [McpServerTool(Name = "store_raw_posting", Destructive = false, UseStructuredContent = true)]
    [Description("Stores one job posting. Takes jobId, the header fields, length and hash as preparePosting returned them, and chunks, every readChunk result in order, each exactly as returned: a JSON string, outer quotes and escapes included. Returns outcome: stored.")]
    public static StoreResult StoreRawPosting(
        string jobId, PostingHeader header, string[] chunks, int length, string hash, PostingStore postings)
    {
        (string Name, string? Value)[] fields =
        [
            ("title", header.Title),
            ("company", header.Company),
            ("place", header.Place),
            ("age", header.Age),
            ("applicants", header.Applicants),
            ("applyType", header.ApplyType),
        ];
        var blank = fields.Where(f => string.IsNullOrWhiteSpace(f.Value)).Select(f => $"{f.Name} is blank").ToList();
        // McpException: the SDK hides the message of the usual exception types from the agent.
        if (blank.Count > 0) throw new McpException(string.Join("; ", blank));

        var description = string.Concat(chunks.Select(chunk => JsonSerializer.Deserialize<string>(chunk)));
        postings.Store(jobId, header, description, length, hash, DateTime.UtcNow);
        return new StoreResult("stored");
    }
}

// Nullable: a missing field must reach the check, not be stored or fail without a reason.
public sealed record PostingHeader(
    string? Title, string? Company, string? Place, string? Age, string? Applicants, string? ApplyType);

public sealed record StoreResult(string Outcome);
