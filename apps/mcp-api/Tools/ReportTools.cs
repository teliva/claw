using System.ComponentModel;
using McpApi.Reports;
using ModelContextProtocol.Server;

namespace McpApi.Tools;

/// <summary>The tools the AI can call. It supplies values only, never SQL.</summary>
[McpServerToolType]
public sealed class ReportTools(CreditReport report)
{
    [McpServerTool(Name = "get_credit_summary", ReadOnly = true, UseStructuredContent = true)]
    [Description("License count, total available credit and low-balance counts, for all dealers or one dealer.")]
    public Task<Report<CreditSummary>> GetCreditSummary(
        [Description("Exact dealer name. Leave out for all dealers. A result of 0 licenses means no dealer has that name.")]
        string? dealer = null,
        CancellationToken cancellationToken = default) =>
        report.GetSummaryAsync(dealer, cancellationToken);

    [McpServerTool(Name = "get_top_dealers", ReadOnly = true, UseStructuredContent = true)]
    [Description("Dealers with the most available credit, highest first.")]
    public Task<Report<DealerCredit>> GetTopDealers(
        [Description("How many dealers to return, from 1 to 100.")]
        int count = 5,
        CancellationToken cancellationToken = default) =>
        report.GetTopDealersAsync(Math.Clamp(count, 1, 100), cancellationToken);

    [McpServerTool(Name = "get_version_breakdown", ReadOnly = true, UseStructuredContent = true)]
    [Description("Number of licenses on each KITS version, most common first.")]
    public Task<Report<VersionCount>> GetVersionBreakdown(
        [Description("Exact dealer name. Leave out for all dealers.")]
        string? dealer = null,
        CancellationToken cancellationToken = default) =>
        report.GetVersionsAsync(dealer, cancellationToken);
}