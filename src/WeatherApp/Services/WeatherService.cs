using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WeatherApp.Data;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    /// <summary>
    /// Слой бизнес-логики. Промежуточное хранение данных: пока кэш свежий — данные берутся из БД,
    /// обращение к API не выполняется; число обращений ограничено суточным лимитом (50).
    /// </summary>
    public class WeatherService
    {
        private readonly WeatherApiClient _client = new WeatherApiClient();
        private readonly GeocodingClient _geocoding = new GeocodingClient();
        private readonly CacheDatabase _cache = new CacheDatabase(AppConfig.DatabasePath);

        public int RequestsToday => _cache.CountRequestsToday();
        public int DailyLimit => AppConfig.DailyRequestLimit;

        /// <summary>Поиск населённых пунктов по названию (API геокодирования).</summary>
        public async Task<List<CityInfo>> SearchCitiesAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<CityInfo>();

            CheckLimit();

            string url = _geocoding.BuildUrl(name.Trim());
            _cache.LogRequest(url);
            return await _geocoding.SearchAsync(url);
        }

        /// <summary>
        /// Получение прогноза. forceRefresh = true — принудительный запрос к API,
        /// иначе при свежем кэше данные возвращаются из БД.
        /// </summary>
        public async Task<WeatherResult> GetWeatherAsync(CityInfo city, bool forceRefresh = false)
        {
            string key = city.CacheKey + $"|d={AppConfig.ForecastDays}|p={AppConfig.PastDays}";
            CacheRecord cached = _cache.Find(key);

            if (!forceRefresh && cached != null && DateTime.UtcNow - cached.FetchedAt < AppConfig.CacheLifetime)
                return FromCache(cached,
                    $"Данные взяты из БД (кэш младше {AppConfig.CacheLifetimeMinutes} мин), запрос к API не выполнялся.");

            if (RequestsToday >= DailyLimit)
            {
                if (cached != null)
                    return FromCache(cached, $"Достигнут суточный лимит ({DailyLimit} запросов). Показаны данные из БД.");

                throw new InvalidOperationException(
                    $"Достигнут суточный лимит обращений к API ({DailyLimit}). " +
                    "Данных в промежуточном хранилище нет — повторите попытку завтра.");
            }

            string url = _client.BuildUrl(city.Latitude, city.Longitude);
            _cache.LogRequest(url);

            List<WeatherRow> rows = await _client.GetForecastAsync(url);
            _cache.Save(key, city.Name, rows);

            return new WeatherResult
            {
                Rows = rows,
                FetchedAt = DateTime.Now,
                FromCache = false,
                Message = $"Загружено {rows.Count} записей из API и сохранено в БД."
            };
        }

        public void ClearCache() => _cache.ClearCache();

        private void CheckLimit()
        {
            if (RequestsToday >= DailyLimit)
                throw new InvalidOperationException(
                    $"Достигнут суточный лимит обращений к API ({DailyLimit}). Повторите попытку завтра.");
        }

        private static WeatherResult FromCache(CacheRecord record, string message)
        {
            return new WeatherResult
            {
                Rows = record.Rows,
                FetchedAt = record.FetchedAt.ToLocalTime(),
                FromCache = true,
                Message = message
            };
        }
    }
}
