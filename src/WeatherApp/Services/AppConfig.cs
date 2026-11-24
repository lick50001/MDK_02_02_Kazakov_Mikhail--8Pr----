using System;
using System.IO;

namespace WeatherApp.Services
{
    /// <summary>
    /// Класс конфигурации приложения: адреса API, параметры запроса,
    /// настройки промежуточного хранения (кэша) и суточного лимита запросов.
    /// </summary>
    public static class AppConfig
    {
        public const string ForecastUrl = "https://api.open-meteo.com/v1/forecast";
        public const string GeocodingUrl = "https://geocoding-api.open-meteo.com/v1/search";

        public static int ForecastDays = 3;
        public static int PastDays = 1;
        public static int SearchCount = 10;

        /// <summary>Время жизни кэша, минут. В течение этого времени данные берутся из БД.</summary>
        public static int CacheLifetimeMinutes = 30;

        /// <summary>Лимит обращений к API в сутки.</summary>
        public static int DailyRequestLimit = 50;

        /// <summary>Файл базы данных промежуточного хранения.</summary>
        public static string DatabasePath => Path.Combine(AppContext.BaseDirectory, "weather_cache.db");

        public static TimeSpan CacheLifetime => TimeSpan.FromMinutes(CacheLifetimeMinutes);
    }
}
