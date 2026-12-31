# mcp-api

A small C# MCP server that answers report questions by running SQL queries.

## Tools

| Tool | Returns | Options |
|---|---|---|
| `get_credit_summary` | License count, total credit, low-balance counts | `dealer` |
| `get_top_dealers` | Dealers with the most credit | `count` (1-100, default 5) |
| `get_version_breakdown` | Licenses per KITS version | `dealer` |

## Run it

Requires the .NET 10 SDK or later.

```
dotnet build
claude mcp add claw-reports -- dotnet C:\ivan\projects\claw\apps\mcp-api\bin\Debug\net10.0\McpApi.dll
```

Run these in PowerShell from this folder. Then start a new Claude Code session and ask, "What is the total available credit?"

The MCP client starts the server itself. If you start it by hand, it waits silently for MCP messages.

## Connect a real database

Without a connection string, the server uses the made-up data in `Sql/sample_data.sql`. To use SQL Server:

1. Change the table and column names in the other `Sql/*.sql` files to match your database. Keep the `AS` names, because the C# classes use them.
2. Set the `ConnectionStrings__Reports` environment variable for the MCP client that starts the server. Use a login that can only read, and never commit the connection string.
3. Rebuild. The queries are compiled into the program.

Every result has a `source` field that says whether it came from sample data or SQL Server.

## Add a report

1. Add a query to `Sql/`.
2. Add a result class and a method to `Reports/CreditReport.cs`, or create a new report class and register it in `Program.cs`.
3. Add a tool method to `Tools/ReportTools.cs`.
