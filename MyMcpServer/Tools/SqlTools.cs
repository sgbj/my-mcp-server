using Microsoft.Data.Sqlite;
using ModelContextProtocol.Server;
using System.ComponentModel;

internal class SqlTools
{
    private static readonly string _connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING") 
        ?? throw new InvalidOperationException("Environment variable CONNECTION_STRING is not set.");

    [McpServerTool]
    [Description("Executes a SQL command on a SQLite database and returns the number of affected rows.")]
    public async Task<int> ExecuteSql(
        [Description("SQL query to execute")] string sql)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        return await command.ExecuteNonQueryAsync();
    }

    [McpServerTool]
    [Description("Runs a SQL query on a SQLite database and returns the results.")]
    public async Task<List<Dictionary<string, object>>> QuerySql(
        [Description("SQL query to fetch data")] string sql)
    {
        var results = new List<Dictionary<string, object>>();

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.GetValue(i);
            }
            results.Add(row);
        }

        return results;
    }
}
