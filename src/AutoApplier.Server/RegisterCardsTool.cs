using System.ComponentModel;
using ModelContextProtocol.Server;

namespace AutoApplier.Server;

[McpServerToolType]
public static class RegisterCardsTool
{
    public const string JobIdNotDigits = "job ID is not digits only";
    public const string TitleBlank = "title is blank";
    public const string CompanyBlank = "company is blank";
    public const string DuplicateJobId = "job ID appears earlier in this call";

    [McpServerTool(Name = "register_cards", ReadOnly = true, UseStructuredContent = true)]
    [Description("Takes cards (jobId, title, company) as read from the results page. Returns jobs, the valid cards not already stored, in input order exactly as sent, and rejected, each invalid card as sent with one reason per broken rule.")]
    public static RegisteredCards RegisterCards(Card[] cards, PostingStore postings)
    {
        var jobs = new List<Card>();
        var rejected = new List<RejectedCard>();
        var seenJobIds = new HashSet<string>();

        foreach (var card in cards)
        {
            var reasons = new List<string>();
            if (string.IsNullOrEmpty(card.JobId) || !card.JobId.All(char.IsAsciiDigit)) reasons.Add(JobIdNotDigits);
            if (string.IsNullOrWhiteSpace(card.Title)) reasons.Add(TitleBlank);
            if (string.IsNullOrWhiteSpace(card.Company)) reasons.Add(CompanyBlank);
            if (card.JobId is not null && !seenJobIds.Add(card.JobId)) reasons.Add(DuplicateJobId);

            if (reasons.Count == 0) jobs.Add(card);
            else rejected.Add(new RejectedCard(card.JobId, card.Title, card.Company, reasons));
        }

        // The ledger rule: skip any job already stored. Valid cards all have a job ID.
        var stored = postings.StoredJobIds(jobs.Select(j => j.JobId!));
        return new RegisteredCards(jobs.Where(j => !stored.Contains(j.JobId!)).ToList(), rejected);
    }
}

// Nullable: a card with a missing field must reach the checks, not fail to bind.
public sealed record Card(string? JobId, string? Title, string? Company);

public sealed record RejectedCard(string? JobId, string? Title, string? Company, IReadOnlyList<string> Reasons);

public sealed record RegisteredCards(IReadOnlyList<Card> Jobs, IReadOnlyList<RejectedCard> Rejected);
