using System;
using System.Collections.Generic;

namespace WeatherApp.Models
{
    /// <summary>Результат запроса погоды с информацией об источнике данных.</summary>
    public class WeatherResult
    {
        public List<WeatherRow> Rows { get; set; } = new();
        public DateTime FetchedAt { get; set; }
        public bool FromCache { get; set; }
        public string Message { get; set; } = "";

        public string Source => FromCache ? "кэш (SQLite)" : "API Open-Meteo";
    }

    /// <summary>Запись промежуточного хранения (кэша).</summary>
    public class CacheRecord
    {
        public string Key { get; set; }
        public string CityName { get; set; }
        public DateTime FetchedAt { get; set; }
        public List<WeatherRow> Rows { get; set; } = new();
    }
}
