using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;

        public WeatherService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "WeatherAppWPF/1.0");
        }

        public async Task<(List<WeatherRecord> Records, string CityName)> GetWeatherByCityAsync(string city)
        {
            var (lat, lon, resolvedName) = await GetCoordinatesAsync(city);

            string weatherUrl = string.Format(
                CultureInfo.InvariantCulture,
                "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&hourly=temperature_2m,relative_humidity_2m,surface_pressure&timezone=auto&forecast_days=2",
                lat, lon);

            var response = await _httpClient.GetAsync(weatherUrl);
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync();

            var records = ParseWeatherJson(json);
            return (records, resolvedName);
        }

        private async Task<(double Lat, double Lon, string Name)> GetCoordinatesAsync(string city)
        {
            string geoUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=1&language=ru&format=json";
            var response = await _httpClient.GetAsync(geoUrl);
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
            {
                throw new Exception($"Населённый пункт «{city}» не найден.");
            }

            var first = results[0];
            double lat = first.GetProperty("latitude").GetDouble();
            double lon = first.GetProperty("longitude").GetDouble();
            string name = first.GetProperty("name").GetString() ?? city;
            return (lat, lon, name);
        }

        private List<WeatherRecord> ParseWeatherJson(string json)
        {
            var list = new List<WeatherRecord>();
            using var doc = JsonDocument.Parse(json);
            var hourly = doc.RootElement.GetProperty("hourly");

            var times = hourly.GetProperty("time");
            var temps = hourly.GetProperty("temperature_2m");
            var humidities = hourly.GetProperty("relative_humidity_2m");
            var pressures = hourly.GetProperty("surface_pressure");

            int count = times.GetArrayLength();
            for (int i = 0; i < count; i++)
            {
                string rawTime = times[i].GetString() ?? "";
                string formattedTime = DateTime.TryParse(rawTime, out var dt)
                    ? dt.ToString("dd.MM.yyyy HH:mm")
                    : rawTime;

                list.Add(new WeatherRecord
                {
                    DateTime = formattedTime,
                    Temperature = temps[i].GetDouble(),
                    Pressure = Math.Round(pressures[i].GetDouble() * 0.750062, 1),
                    Humidity = humidities[i].GetDouble()
                });
            }

            return list;
        }
    }
}
