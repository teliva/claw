using McpApi;
using McpApi.Reports;
using McpApi.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// The MCP client reads stdout, so logs must go to stderr.
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// Set the ConnectionStrings__Reports environment variable to use SQL Server.
// Without it, the server runs on made-up sample data.
var connectionString = builder.Configuration.GetConnectionString("Reports");
builder.Services.AddSingleton(new Database(connectionString));
builder.Services.AddSingleton<CreditReport>();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<ReportTools>();

await builder.Build().RunAsync();
