namespace McpApi.Reports;

/// <summary>The credit report. Knows nothing about MCP, so other programs can reuse it.</summary>
public sealed class CreditReport(Database database)
{
    public async Task<Report<CreditSummary>> GetSummaryAsync(string? dealer, CancellationToken cancellationToken) =>
        Wrap(await database.QueryAsync<CreditSummary>("credit_summary.sql", new { dealer }, cancellationToken));

    public async Task<Report<DealerCredit>> GetTopDealersAsync(int count, CancellationToken cancellationToken)
    {
        var dealers = await database.QueryAsync<DealerCredit>("credit_by_dealer.sql", null, cancellationToken);
        return Wrap(dealers.Take(count).ToList());
    }

    public async Task<Report<VersionCount>> GetVersionsAsync(string? dealer, CancellationToken cancellationToken) =>
        Wrap(await database.QueryAsync<VersionCount>("version_breakdown.sql", new { dealer }, cancellationToken));

    private Report<T> Wrap<T>(IReadOnlyList<T> rows) => new(database.SourceName, DateTimeOffset.Now, rows);
}

public sealed record Report<T>(string Source, DateTimeOffset GeneratedAt, IReadOnlyList<T> Rows);

// Property names must match the column names in the .sql files.
public sealed class CreditSummary
{
    public int Licenses { get; init; }
    public decimal TotalCredit { get; init; }
    public int ZeroOrBelow { get; init; }
    public int AboveZeroUpTo20 { get; init; }
}

public sealed class DealerCredit
{
    public string Dealer { get; init; } = "";
    public int Licenses { get; init; }
    public decimal TotalCredit { get; init; }
}

public sealed class VersionCount
{
    public string KitsVersion { get; init; } = "";
    public int Licenses { get; init; }
}
