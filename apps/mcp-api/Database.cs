using System.Data.Common;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace McpApi;

/// <summary>Runs the queries stored in the Sql folder.</summary>
public sealed class Database : IDisposable
{
    private const string SampleConnection = "Data Source=sample;Mode=Memory;Cache=Shared";

    private readonly string? _connectionString;

    // An in-memory SQLite database exists only while a connection to it is open.
    private readonly SqliteConnection? _keepSampleAlive;

    public Database(string? connectionString)
    {
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            _connectionString = connectionString;
            return;
        }

        _keepSampleAlive = new SqliteConnection(SampleConnection);
        _keepSampleAlive.Open();
        _keepSampleAlive.Execute(LoadSql("sample_data.sql"));
    }

    public string SourceName => _connectionString is null ? "Sample data (made up)" : "SQL Server";

    public async Task<IReadOnlyList<T>> QueryAsync<T>(string sqlFile, object? parameters, CancellationToken cancellationToken)
    {
        await using DbConnection connection = _connectionString is null
            ? new SqliteConnection(SampleConnection)
            : new SqlConnection(_connectionString);

        var command = new CommandDefinition(
            LoadSql(sqlFile), parameters, commandTimeout: 30, cancellationToken: cancellationToken);

        return (await connection.QueryAsync<T>(command)).AsList();
    }

    private static string LoadSql(string fileName)
    {
        using var stream = typeof(Database).Assembly.GetManifestResourceStream(fileName)
            ?? throw new FileNotFoundException($"Query '{fileName}' was not found in the Sql folder.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public void Dispose() => _keepSampleAlive?.Dispose();
}
