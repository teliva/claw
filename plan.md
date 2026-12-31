# Plan: analytics reports through an MCP server

## Recommendation

Rebuild one existing report end to end before building anything general: the SmartAI Image **Executive Credit & License Dashboard** (sample dated 2026-12-22, in `examples/`). It has a known layout and known numbers, so we can prove the server is right. Add more reports only after its figures match.

Build in this order: correct numbers, then the PDF/HTML dashboard, then interactive charts inside the chat.

## Answers to the original questions

### 1. What data is to be pulled?

The sample report needs one row per license:

| Field | Used for |
|---|---|
| Dealer | Grouping, top 5 dealers |
| Name, email, phone | Detail pages only |
| KITS version | Version breakdown |
| Last time used | Usage recency |
| Overdraft limit | Detail pages |
| Current balance | Total credit, balance bands, low-credit counts |

Still needed: the type of source (database, API or export), its table or view names, and a read-only login. Ideally the source is the query behind the current report.

### 2. What is involved for UI? Is it just a text box?

For input, yes, and we don't have to build it: the user types in the chat box of their MCP client. The output needs more than text, in three layers:

1. **Text and structured data.** Works in any client that can call tools.
2. **HTML and PDF dashboard.** Looks like the current report and can be emailed or printed.
3. **Interactive dashboard in the chat**, using the MCP Apps extension. Client support is uneven: the official client matrix and the extension's own README disagree about which clients support it. Test it in our client before committing.

### 3. What are the right controls and expectations?

**User controls:** dealer, balance band, KITS version, usage recency, include or exclude internal accounts, and output format.

**Safety controls:**

- Use a database login that can only read. Do not rely on the server inspecting queries.
- The AI chooses a report and its filters. It never writes SQL.
- Return totals by default. Names, emails and phone numbers require a separate detail request, because anything returned to the chat also reaches the AI provider.
- Treat text from the database as data, never as instructions. Read-only access does not prevent prompt injection.
- Limit row counts and query time, and log who ran which report.

**Expectations:** every figure is calculated in code, and every report shows its source, filters and generation time. The AI may explain figures but must not calculate them.

## Rules to settle first

Recalculating the dashboard from the sample's 128 detail rows reproduced every count. It also raised these questions:

| Finding | Decision needed |
|---|---|
| "Low Credit" is labelled ≤ $0 and "Overdraft" ≤ $20. The names look swapped. | Confirm the names and thresholds |
| The account at or below $0 is also counted in the ≤ $20 card. | Should the cards overlap? |
| One balance is -$20.00 with a $5.00 overdraft limit. | What does the limit mean? |
| About 35 licenses ($2,933 of $12,142) appear to be internal or test accounts, judging by dealer name. All 3 low-balance alerts are among them. | Exclude internal accounts by default? How are they identified? |
| 19 accounts share the same "last used" second, and 24 more fall within 8 minutes on 2026-11-03. These look like bulk updates. | Is there a better field for real usage? |
| Balance bands leave gaps, such as $20.01 to $20.99. No current balance falls in one. | Define continuous bands |
| "<30d" means 7 to 30 days, not all usage under 30 days. | Relabel as "7-30d" |
| Rows add up to $12,142.19, but the report shows $12,142.22. | Probably rounding. Confirm the stored precision |

## Feature priorities

### Must have: first version

1. Read-only connection to the one real data source
2. Written metric definitions, using the rules above
3. `list_reports`: available reports and their filters
4. `get_report`: totals and chart data, without personal details
5. `get_report_details`: license rows, filtered and limited
6. `export_report`: PDF/HTML matching the current dashboard
7. Automated tests against known figures

### Should have: next

8. Interactive dashboard in the chat
9. Shared server with company sign-in and per-user access
10. Daily snapshots. The sample shows only current balances, so trends such as credit used per week need stored history
11. A second report, to prove that adding one doesn't require server changes

### Later

12. Scheduled delivery and low-balance alerts
13. CSV/Excel export
14. More data sources

### Leave out for now

- **AI-written SQL.** It has to guess business definitions, and the table above shows how easily those go wrong.
- **A custom web app or drag-and-drop dashboard builder.** The chat client already provides the interface.

## Technical approach

```
MCP client (chat) -> MCP server -> report definitions -> read-only data source
                         |
                         +-> text + structured data | HTML/PDF | interactive view
```

- **Language:** TypeScript, using SDK v2 (`@modelcontextprotocol/server`). The MCP Apps package is built for it, so server and charts share one language. Python is a sound alternative if the team prefers it, with more work likely for the interactive view.
- **Runtime:** Node 24 LTS. The development machine has Node 20, which is past end of life.
- **Connection:** run locally (stdio) first, then move to HTTP with sign-in when it is shared.
- **Output:** one HTML template for both screen and PDF, so the two can't drift apart.
- **Existing tools:** if company metrics already live in dbt or Cube, evaluate their MCP servers before writing our own data layer.

## How to proceed

| Step | Work | Done when |
|---|---|---|
| 0. Decide | Settle the rules above, get read-only access, choose the client | Definitions are written down and a test query runs |
| 1. Numbers | Server with `list_reports` and `get_report`, tested on made-up data | Totals match the current report run at the same time |
| 2. Dashboard | HTML/PDF export and detail rows | A regular reader accepts it in place of the current report |
| 3. Pilot | A few users ask real questions | We know which filters and reports they actually need |
| 4. Interactive | Charts in the chat, with text and PDF as fallback | It works in the chosen client |
| 5. Share | Hosted server, sign-in, access rules, audit log | Users see only the data they are allowed to see |
| 6. Expand | Snapshots, second report, alerts | A new report needs only a new definition |

**Before the first commit:** keep `examples/` out of git. The sample PDF contains customer names, emails and phone numbers, and this repository has a GitHub remote. Use made-up data for tests.

## Open questions

1. What is the data source, and who can grant read-only access?
2. Which MCP client will people use?
3. Who will read these reports: executives, support, or dealers? Dealers would need strict separation of each other's data.
4. May customer contact details be sent to the AI provider?
5. Which report comes second?

## Sources

- [MCP specification 2026-07-28: tools](https://modelcontextprotocol.io/specification/2026-07-28/server/tools) and [changelog](https://modelcontextprotocol.io/specification/2026-07-28/changelog)
- [MCP Apps repository](https://github.com/modelcontextprotocol/ext-apps) and [client matrix](https://modelcontextprotocol.io/extensions/client-matrix)
- [MCP TypeScript SDK](https://github.com/modelcontextprotocol/typescript-sdk) and [Python SDK](https://github.com/modelcontextprotocol/python-sdk)
- [OWASP MCP Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/MCP_Security_Cheat_Sheet)
- [Red Gate: securing MCP servers connected to a database](https://www.red-gate.com/simple-talk/data-security-privacy-compliance/how-to-secure-mcp-servers-database-access-control/)
- [Cube: analytics MCP server](https://cube.dev/articles/analytics-mcp-server) and [dbt MCP server](https://docs.getdbt.com/blog/introducing-dbt-mcp-server) (vendor sources)
- [Node.js release status](https://nodejs.org/en/about/previous-releases)
