using System.Globalization;
using System.Text.Json;
using Dapper;
using Microsoft.Data.Sqlite;
using ModelContextProtocol.Protocol;

namespace AutoApplier.Server.Tests;

public class StoreRawPostingTests
{
    public const string ValidHeader = """
        { "title": "Développeur .NET", "company": "Société Générale", "place": "Montréal, QC", "age": "2 days ago", "applicants": "45 applicants", "applyType": "Easy Apply" }
        """;

    // Written by hand as readChunk returns them (JSON.stringify output), not made by the
    // serializer the server uses.
    private static readonly string[] Chunks =
    [
        """
        "About the job\n\nDéveloppeur \"senior\" 🚀\n"
        """,
        """
        "Path: C:\\src\n"
        """,
        """
        "… more"
        """,
    ];

    private const string Description = "About the job\n\nDéveloppeur \"senior\" 🚀\nPath: C:\\src\n… more";

    [Fact]
    public async Task A_posting_is_stored_with_its_header_and_its_exact_text()
    {
        var databasePath = TestServer.NewDatabasePath();

        var before = DateTime.UtcNow;
        var result = await StoreAsync(databasePath, ValidHeader);
        var after = DateTime.UtcNow;

        Assert.NotEqual(true, result.IsError);
        Assert.Equal("stored", result.StructuredContent!.Value.GetProperty("outcome").GetString());
        using var connection = new SqliteConnection(Database.ConnectionString(databasePath));
        var row = connection.QuerySingle("SELECT * FROM postings");
        Assert.Equal("4300000001", (string)row.job_id);
        Assert.Equal("Développeur .NET", (string)row.title);
        Assert.Equal("Société Générale", (string)row.company);
        Assert.Equal("Montréal, QC", (string)row.place);
        Assert.Equal("2 days ago", (string)row.age);
        Assert.Equal("45 applicants", (string)row.applicants);
        Assert.Equal("Easy Apply", (string)row.apply_type);
        Assert.Equal(Description, (string)row.description);
        Assert.Equal(Description.Length, (long)row.length);
        Assert.Equal(TextHash.Compute(Description), (string)row.hash);
        // The exact format "O" gives, so anything but ISO-8601 UTC fails to parse.
        var capturedAt = DateTime.ParseExact(
            (string)row.captured_at, "yyyy-MM-dd'T'HH:mm:ss.fffffff'Z'", CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
        Assert.InRange(capturedAt, before, after);
    }

    [Theory]
    [InlineData("title")]
    [InlineData("company")]
    [InlineData("place")]
    [InlineData("age")]
    [InlineData("applicants")]
    [InlineData("applyType")]
    public async Task A_missing_header_field_is_an_error_that_names_it_and_nothing_is_stored(string field)
    {
        var header = JsonSerializer.Deserialize<Dictionary<string, string>>(ValidHeader)!;
        header.Remove(field);

        await AssertRefusedAsync(JsonSerializer.Serialize(header), $"{field} is blank");
    }

    [Fact]
    public async Task Blank_header_fields_are_all_named_and_nothing_is_stored()
    {
        var header = JsonSerializer.Deserialize<Dictionary<string, string>>(ValidHeader)!;
        header["place"] = "";
        header["applicants"] = "  ";

        await AssertRefusedAsync(JsonSerializer.Serialize(header), "place is blank; applicants is blank");
    }

    [Theory]
    [InlineData("\"… more")] // The closing quote dropped.
    [InlineData("\"…\nmore\"")] // A raw line break.
    [InlineData("null")]
    public async Task A_chunk_that_is_not_a_JSON_string_is_a_mismatch_that_names_it(string badChunk)
    {
        await AssertMismatchAsync([Chunks[0], Chunks[1], badChunk], "chunk 2 is not a JSON string");
    }

    [Fact]
    public async Task An_empty_chunk_list_is_a_mismatch()
    {
        await AssertMismatchAsync([], $"length: expected {Description.Length}, got 0");
    }

    [Fact]
    public async Task Text_of_the_wrong_length_is_a_mismatch()
    {
        await AssertMismatchAsync(
            [Chunks[0], Chunks[1], "\"… mor\""], $"length: expected {Description.Length}, got {Description.Length - 1}");
    }

    [Fact]
    public async Task One_changed_character_is_a_mismatch()
    {
        var actualHash = TextHash.Compute(Description.Replace("… more", "… mare"));

        await AssertMismatchAsync(
            [Chunks[0], Chunks[1], "\"… mare\""], $"hash: expected {TextHash.Compute(Description)}, got {actualHash}");
    }

    [Fact]
    public async Task A_correct_call_after_a_mismatch_stores_the_posting()
    {
        var databasePath = TestServer.NewDatabasePath();

        var first = await StoreAsync(databasePath, ValidHeader, []);
        var second = await StoreAsync(databasePath, ValidHeader);

        Assert.Equal("mismatch", Outcome(first));
        Assert.Equal("stored", Outcome(second));
        using var connection = new SqliteConnection(Database.ConnectionString(databasePath));
        Assert.Equal(Description, connection.QuerySingle<string>("SELECT description FROM postings"));
    }

    [Fact]
    public async Task A_job_already_stored_is_reported_before_any_other_check_and_keeps_its_row()
    {
        var databasePath = TestServer.NewDatabasePath();

        await StoreAsync(databasePath, ValidHeader);
        // No header fields, and text that doesn't match its length and hash.
        var second = await StoreAsync(databasePath, "{}", ["\"Other text\""]);

        Assert.NotEqual(true, second.IsError);
        Assert.Equal("already_stored", Outcome(second));
        using var connection = new SqliteConnection(Database.ConnectionString(databasePath));
        Assert.Equal(Description, connection.QuerySingle<string>("SELECT description FROM postings"));
    }

    private static string? Outcome(CallToolResult result) =>
        result.StructuredContent!.Value.GetProperty("outcome").GetString();

    private static async Task AssertMismatchAsync(string[] chunks, string detail)
    {
        var databasePath = TestServer.NewDatabasePath();

        var result = await StoreAsync(databasePath, ValidHeader, chunks);

        Assert.NotEqual(true, result.IsError);
        Assert.Equal("mismatch", Outcome(result));
        Assert.Equal("retry", result.StructuredContent!.Value.GetProperty("next").GetString());
        Assert.Equal(detail, result.StructuredContent!.Value.GetProperty("detail").GetString());
        using var connection = new SqliteConnection(Database.ConnectionString(databasePath));
        Assert.Equal(0, connection.ExecuteScalar<int>("SELECT count(*) FROM postings"));
    }

    private static async Task AssertRefusedAsync(string headerJson, string message)
    {
        var databasePath = TestServer.NewDatabasePath();

        var result = await StoreAsync(databasePath, headerJson);

        Assert.True(result.IsError);
        // The SDK puts its own words before the message.
        Assert.EndsWith($": {message}", Assert.Single(result.Content.OfType<TextContentBlock>()).Text);
        using var connection = new SqliteConnection(Database.ConnectionString(databasePath));
        Assert.Equal(0, connection.ExecuteScalar<int>("SELECT count(*) FROM postings"));
    }

    // Stores job 4300000001 through the tool; RegisterCardsTests uses it too. The length and hash
    // sent are always those of Description, whatever the chunks hold.
    internal static async Task<CallToolResult> StoreAsync(
        string databasePath, string headerJson, string[]? chunks = null)
    {
        await using var client = await TestServer.ConnectAsync(databasePath);

        return await client.CallToolAsync(
            "store_raw_posting",
            new Dictionary<string, object?>
            {
                ["jobId"] = "4300000001",
                ["header"] = JsonDocument.Parse(headerJson).RootElement,
                ["chunks"] = chunks ?? Chunks,
                ["length"] = Description.Length,
                ["hash"] = TextHash.Compute(Description),
            },
            cancellationToken: TestContext.Current.CancellationToken);
    }
}
