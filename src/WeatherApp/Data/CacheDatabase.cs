using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using WeatherApp.Models;

namespace WeatherApp.Data
{
    /// <summary>
    /// Слой данных: промежуточное хранение ответов API в SQLite.
    /// WeatherCache — последние ответы, RequestLog — журнал обращений к API (суточный лимит).
    /// </summary>
    public class CacheDatabase
    {
        private readonly string _connectionString;

        public CacheDatabase(string databasePath)
        {
            _connectionString = "Data Source=" + databasePath;
            Initialize();
        }

        private SqliteConnection Open()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }

        private void Initialize()
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS WeatherCache (
    Key       TEXT PRIMARY KEY,
    CityName  TEXT NOT NULL,
    Payload   TEXT NOT NULL,
    FetchedAt TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS RequestLog (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Day       TEXT NOT NULL,
    Url       TEXT NOT NULL,
    CreatedAt TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS IX_RequestLog_Day ON RequestLog(Day);";
            command.ExecuteNonQuery();
        }

        /// <summary>Поиск записи кэша по ключу (координаты + параметры запроса).</summary>
        public CacheRecord Find(string key)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT Key, CityName, Payload, FetchedAt FROM WeatherCache WHERE Key = $key;";
            command.Parameters.AddWithValue("$key", key);

            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
                return null;

            return new CacheRecord
            {
                Key = reader.GetString(0),
                CityName = reader.GetString(1),
                Rows = JsonSerializer.Deserialize<List<WeatherRow>>(reader.GetString(2)) ?? new List<WeatherRow>(),
                FetchedAt = DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
            };
        }

        /// <summary>Сохранение (или обновление) ответа API в кэше.</summary>
        public void Save(string key, string cityName, List<WeatherRow> rows)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
INSERT INTO WeatherCache (Key, CityName, Payload, FetchedAt)
VALUES ($key, $city, $payload, $fetched)
ON CONFLICT(Key) DO UPDATE SET
    CityName  = excluded.CityName,
    Payload   = excluded.Payload,
    FetchedAt = excluded.FetchedAt;";
            command.Parameters.AddWithValue("$key", key);
            command.Parameters.AddWithValue("$city", cityName ?? "");
            command.Parameters.AddWithValue("$payload", JsonSerializer.Serialize(rows));
            command.Parameters.AddWithValue("$fetched", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
            command.ExecuteNonQuery();
        }

        /// <summary>Количество обращений к API за текущие сутки.</summary>
        public int CountRequestsToday()
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM RequestLog WHERE Day = $day;";
            command.Parameters.AddWithValue("$day", DateTime.Now.ToString("yyyy-MM-dd"));
            return Convert.ToInt32(command.ExecuteScalar());
        }

        /// <summary>Регистрация обращения к API в журнале.</summary>
        public void LogRequest(string url)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "INSERT INTO RequestLog (Day, Url, CreatedAt) VALUES ($day, $url, $created);";
            command.Parameters.AddWithValue("$day", DateTime.Now.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$url", url);
            command.Parameters.AddWithValue("$created", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
            command.ExecuteNonQuery();
        }

        /// <summary>Очистка промежуточного хранилища (журнал запросов сохраняется).</summary>
        public void ClearCache()
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM WeatherCache;";
            command.ExecuteNonQuery();
        }
    }
}
