using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace Qwedger.Services;

public class HistoricalData
{
    public DateTime Timestamp { get; set; }
    public double Value { get; set; }
    public string Metadata { get; set; } = string.Empty;
}

public class HistoryDatabase
{
    private readonly string _dbPath;

    public HistoryDatabase()
    {
        var dataPath = Path.Combine(AppPaths.GetActiveStoragePath(), "Data");
        Directory.CreateDirectory(dataPath);
        _dbPath = Path.Combine(dataPath, "history.db");
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        connection.Open();

        var createTableCmd = connection.CreateCommand();
        createTableCmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS WidgetHistory (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                WidgetId TEXT NOT NULL,
                Timestamp DATETIME NOT NULL,
                Value REAL NOT NULL,
                Metadata TEXT
            );

            CREATE INDEX IF NOT EXISTS idx_widget_id ON WidgetHistory(WidgetId);
            CREATE INDEX IF NOT EXISTS idx_timestamp ON WidgetHistory(Timestamp);

            CREATE TABLE IF NOT EXISTS SystemSnapshots (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Timestamp DATETIME NOT NULL,
                CpuUsage REAL,
                MemoryUsage REAL,
                DiskUsage REAL,
                GpuUsage REAL,
                NetworkSpeed REAL
            );
        ";
        createTableCmd.ExecuteNonQuery();
    }

    public async Task SaveWidgetHistoryAsync(string widgetId, double value, string metadata = "")
    {
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        await connection.OpenAsync();

        var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO WidgetHistory (WidgetId, Timestamp, Value, Metadata)
            VALUES (@widgetId, @timestamp, @value, @metadata)
        ";
        cmd.Parameters.AddWithValue("@widgetId", widgetId);
        cmd.Parameters.AddWithValue("@timestamp", DateTime.Now);
        cmd.Parameters.AddWithValue("@value", value);
        cmd.Parameters.AddWithValue("@metadata", metadata ?? "");

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<HistoricalData>> GetHistoryAsync(string widgetId, TimeSpan period)
    {
        var cutoff = DateTime.Now - period;
        var result = new List<HistoricalData>();

        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        await connection.OpenAsync();

        var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT Timestamp, Value, Metadata
            FROM WidgetHistory
            WHERE WidgetId = @widgetId AND Timestamp >= @cutoff
            ORDER BY Timestamp ASC
        ";
        cmd.Parameters.AddWithValue("@widgetId", widgetId);
        cmd.Parameters.AddWithValue("@cutoff", cutoff);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new HistoricalData
            {
                Timestamp = reader.GetDateTime(0),
                Value = reader.GetDouble(1),
                Metadata = reader.IsDBNull(2) ? string.Empty : reader.GetString(2)
            });
        }

        return result;
    }

    public async Task<List<HistoricalData>> GetAllHistoryAsync(TimeSpan period)
    {
        var cutoff = DateTime.Now - period;
        var result = new List<HistoricalData>();

        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        await connection.OpenAsync();

        var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT Timestamp, Value, Metadata, WidgetId
            FROM WidgetHistory
            WHERE Timestamp >= @cutoff
            ORDER BY Timestamp ASC
        ";
        cmd.Parameters.AddWithValue("@cutoff", cutoff);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var widgetId = reader.GetString(3);
            result.Add(new HistoricalData
            {
                Timestamp = reader.GetDateTime(0),
                Value = reader.GetDouble(1),
                Metadata = reader.IsDBNull(2) ? widgetId : $"{widgetId} - {reader.GetString(2)}"
            });
        }

        return result;
    }

    public async Task CleanupOldDataAsync(int daysToKeep = 7)
    {
        var cutoff = DateTime.Now.AddDays(-daysToKeep);
        
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        await connection.OpenAsync();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM WidgetHistory WHERE Timestamp < @cutoff";
        cmd.Parameters.AddWithValue("@cutoff", cutoff);
        
        await cmd.ExecuteNonQueryAsync();

        // Vacuum to reclaim space
        cmd = connection.CreateCommand();
        cmd.CommandText = "VACUUM";
        await cmd.ExecuteNonQueryAsync();
    }
}
