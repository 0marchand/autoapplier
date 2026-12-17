using System.Text.Json;
using Dapper;
using Microsoft.Data.Sqlite;

namespace AutoApplier.Server.Tests;

public class RegisterCardsTests
{
    private const string ValidCard = """{ "jobId": "4300000001", "title": "Développeur .NET", "company": "Société Générale" }""";

    [Fact]
    public async Task Valid_cards_all_come_back_in_order_and_unchanged()
    {
        var cards = $$"""
            [
              {{ValidCard}},
              { "jobId": "4300000002", "title": "Senior Software Engineer (C#)", "company": "Acme \"Labs\"" },
              { "jobId": "4300000003", "title": "Backend Developer", "company": "Québec Tech" }
            ]
            """;

        var result = await RegisterCardsAsync(cards);

        Assert.True(JsonElement.DeepEquals(Json(cards), result.GetProperty("jobs")));
        Assert.Empty(result.GetProperty("rejected").EnumerateArray());
    }

    [Theory]
    [InlineData("""{ "jobId": "43000x0009", "title": "Developer", "company": "Acme" }""", RegisterCardsTool.JobIdNotDigits)]
    [InlineData("""{ "jobId": "4300000009", "title": "  ", "company": "Acme" }""", RegisterCardsTool.TitleBlank)]
    [InlineData("""{ "jobId": "4300000009", "company": "Acme" }""", RegisterCardsTool.TitleBlank)]
    [InlineData("""{ "jobId": "4300000009", "title": "Developer", "company": "" }""", RegisterCardsTool.CompanyBlank)]
    public async Task A_card_that_breaks_a_rule_is_rejected_with_its_reason_and_the_others_come_back(string badCard, string reason)
    {
        var result = await RegisterCardsAsync($"[{ValidCard}, {badCard}]");

        Assert.True(JsonElement.DeepEquals(Json($"[{ValidCard}]"), result.GetProperty("jobs")));
        var rejected = Assert.Single(result.GetProperty("rejected").EnumerateArray());
        Assert.Equal(Json(badCard).GetProperty("jobId").GetString(), rejected.GetProperty("jobId").GetString());
        Assert.Equal([reason], Reasons(rejected));
    }

    [Fact]
    public async Task A_card_that_breaks_two_rules_comes_back_with_both_reasons()
    {
        var result = await RegisterCardsAsync("""[{ "jobId": "", "title": "", "company": "Acme" }]""");

        var rejected = Assert.Single(result.GetProperty("rejected").EnumerateArray());
        Assert.Equal([RegisterCardsTool.JobIdNotDigits, RegisterCardsTool.TitleBlank], Reasons(rejected));
    }

    [Fact]
    public async Task A_repeated_job_id_keeps_the_first_card_and_rejects_the_later_one()
    {
        var repeat = """{ "jobId": "4300000001", "title": "Another title", "company": "Acme" }""";

        var result = await RegisterCardsAsync($"[{ValidCard}, {repeat}]");

        Assert.True(JsonElement.DeepEquals(Json($"[{ValidCard}]"), result.GetProperty("jobs")));
        var rejected = Assert.Single(result.GetProperty("rejected").EnumerateArray());
        Assert.Equal("Another title", rejected.GetProperty("title").GetString());
        Assert.Equal([RegisterCardsTool.DuplicateJobId], Reasons(rejected));
    }

    [Fact]
    public async Task A_stored_job_is_left_out_of_jobs_and_the_other_cards_come_back()
    {
        var databasePath = TestServer.NewDatabasePath();
        var connectionString = Database.ConnectionString(databasePath);
        Database.ApplySchema(connectionString);
        using (var connection = new SqliteConnection(connectionString))
            connection.Execute("INSERT INTO postings (job_id) VALUES ('4300000001')");
        var newCard = """{ "jobId": "4300000002", "title": "Backend Developer", "company": "Acme" }""";

        var result = await RegisterCardsAsync($"[{ValidCard}, {newCard}]", databasePath);

        Assert.True(JsonElement.DeepEquals(Json($"[{newCard}]"), result.GetProperty("jobs")));
        Assert.Empty(result.GetProperty("rejected").EnumerateArray());
    }

    private static async Task<JsonElement> RegisterCardsAsync(string cardsJson, string? databasePath = null)
    {
        await using var client = await TestServer.ConnectAsync(databasePath);

        var result = await client.CallToolAsync(
            "register_cards",
            new Dictionary<string, object?> { ["cards"] = Json(cardsJson) },
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotEqual(true, result.IsError);
        Assert.NotNull(result.StructuredContent);
        return result.StructuredContent.Value;
    }

    private static JsonElement Json(string json) => JsonDocument.Parse(json).RootElement;

    private static string?[] Reasons(JsonElement rejected) =>
        rejected.GetProperty("reasons").EnumerateArray().Select(r => r.GetString()).ToArray();
}
