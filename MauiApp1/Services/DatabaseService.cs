using Microsoft.Data.Sqlite;
using MauiApp1.Models;

namespace MauiApp1.Services;

public class DatabaseService
{
    private readonly string _dbPath;

    public DatabaseService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "locations.db");
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        connection.Open();

        var createTableCmd = connection.CreateCommand();
        createTableCmd.CommandText =
            @"CREATE TABLE IF NOT EXISTS LocationData (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Latitude REAL NOT NULL,
                Longitude REAL NOT NULL,
                Timestamp TEXT NOT NULL
            )";
        createTableCmd.ExecuteNonQuery();
    }

    public void SaveLocation(double latitude, double longitude)
    {
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        connection.Open();

        var insertCmd = connection.CreateCommand();
        insertCmd.CommandText =
            "INSERT INTO LocationData (Latitude, Longitude, Timestamp) VALUES (@lat, @lng, @ts)";
        insertCmd.Parameters.AddWithValue("@lat", latitude);
        insertCmd.Parameters.AddWithValue("@lng", longitude);
        insertCmd.Parameters.AddWithValue("@ts", DateTime.Now.ToString("O"));
        insertCmd.ExecuteNonQuery();
    }

    public List<LocationData> GetAllLocations()
    {
        var locations = new List<LocationData>();

        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        connection.Open();

        var selectCmd = connection.CreateCommand();
        selectCmd.CommandText = "SELECT Id, Latitude, Longitude, Timestamp FROM LocationData ORDER BY Timestamp";

        using var reader = selectCmd.ExecuteReader();
        while (reader.Read())
        {
            locations.Add(new LocationData
            {
                Id = reader.GetInt32(0),
                Latitude = reader.GetDouble(1),
                Longitude = reader.GetDouble(2),
                Timestamp = DateTime.Parse(reader.GetString(3))
            });
        }

        return locations;
    }

    public void ClearAllLocations()
    {
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        connection.Open();

        var deleteCmd = connection.CreateCommand();
        deleteCmd.CommandText = "DELETE FROM LocationData";
        deleteCmd.ExecuteNonQuery();
    }
}
