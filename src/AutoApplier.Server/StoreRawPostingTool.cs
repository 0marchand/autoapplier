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
    [Description("Stores one job posting. Takes jobId, the header fields, length and hash as preparePosting returned them, and chunks, every readChunk result in order, each exactly as returned: a JSON string, outer quotes and escapes included. Returns outcome: stored; already_stored, when the job already has a posting, which stays unchanged; or mismatch, when the chunks don't match length and hash: nothing is stored, next is retry, and detail says what differs.")]
    public static StoreResult StoreRawPosting(
        string jobId, PostingHeader header, string[] chunks, int length, string hash, PostingStore postings)
    {
        // First: a stored job needs nothing more, whatever the rest of the call holds.
        if (postings.StoredJobIds([jobId]).Count > 0) return new StoreResult("already_stored");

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

        var texts = chunks.Select(Decode).ToList();
        // Numbered from 0, as in readChunk(k).
        var undecoded = texts.Index().Where(t => t.Item is null).Select(t => $"chunk {t.Index} is not a JSON string").ToList();
        if (undecoded.Count > 0) return Mismatch(string.Join("; ", undecoded));

        var description = string.Concat(texts);
        if (description.Length != length) return Mismatch($"length: expected {length}, got {description.Length}");
        var actualHash = TextHash.Compute(description);
        if (actualHash != hash) return Mismatch($"hash: expected {hash}, got {actualHash}");

        postings.Store(jobId, header, description, length, hash, DateTime.UtcNow);
        return new StoreResult("stored");
    }

    // Null when the chunk isn't a JSON string; the JSON text null decodes to null by itself.
    private static string? Decode(string chunk)
    {
        try { return JsonSerializer.Deserialize<string>(chunk); }
        catch (JsonException) { return null; }
    }

    private static StoreResult Mismatch(string detail) => new("mismatch", "retry", detail);
}

// Nullable: a missing field must reach the check, not be stored or fail without a reason.
public sealed record PostingHeader(
    string? Title, string? Company, string? Place, string? Age, string? Applicants, string? ApplyType);

public sealed record StoreResult(string Outcome, string? Next = null, string? Detail = null);
