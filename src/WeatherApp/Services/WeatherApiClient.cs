using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    /// <summary>Клиент открытого API погоды Open-Meteo. Загрузка данных через HttpClient.</summary>
    public class WeatherApiClient
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        /// <summary>Формирует URL запроса почасового прогноза по координатам.</summary>
        public string BuildUrl(double latitude, double longitude)
        {
            string lat = latitude.ToString("0.####", CultureInfo.InvariantCulture);
            string lon = longitude.ToString("0.####", CultureInfo.InvariantCulture);

            return AppConfig.ForecastUrl
                   + "?latitude=" + lat
                   + "&longitude=" + lon
                   + "&hourly=temperature_2m,relative_humidity_2m,surface_pressure"
                   + "&timezone=auto"
                   + "&past_days=" + AppConfig.PastDays
                   + "&forecast_days=" + AppConfig.ForecastDays;
        }

        /// <summary>Выполняет запрос и преобразует ответ API в строки таблицы.</summary>
        public async Task<List<WeatherRow>> GetForecastAsync(string url)
        {
            ForecastDto dto = await Http.GetFromJsonAsync<ForecastDto>(url);
            var rows = new List<WeatherRow>();

            if (dto?.Hourly?.Time == null)
                return rows;

            HourlyDto h = dto.Hourly;
            for (int i = 0; i < h.Time.Count; i++)
            {
                rows.Add(new WeatherRow
                {
                    Time = DateTime.Parse(h.Time[i], CultureInfo.InvariantCulture),
                    Temperature = Value(h.Temperature, i),
                    Humidity = Value(h.Humidity, i),
                    PressureHpa = Value(h.Pressure, i)
                });
            }

            return rows;
        }

        private static double Value(List<double?> list, int index)
        {
            if (list == null || index >= list.Count || list[index] == null)
                return double.NaN;
            return list[index].Value;
        }
    }
}
