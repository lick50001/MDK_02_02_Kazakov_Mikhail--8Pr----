using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class WeatherService
    {
        private static readonly HttpClient Client = new HttpClient();

        public async Task<List<DayWeather>> GetForecastAsync()
        {
            string url = "https://api.open-meteo.com/v1/forecast?latitude=58.0105&longitude=56.2502&hourly=temperature_2m,relative_humidity_2m,apparent_temperature,pressure_msl,weather_code,wind_speed_10m,wind_direction_10m&daily=uv_index_max&wind_speed_unit=ms&timezone=auto&forecast_days=5";

            HttpResponseMessage response = await Client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            WeatherResponse data = JsonConvert.DeserializeObject<WeatherResponse>(json);

            List<DayWeather> result = new List<DayWeather>();
            if (data == null || data.hourly == null || data.hourly.time == null)
            {
                return result;
            }

            CultureInfo ru = new CultureInfo("ru-RU");
            string[] monthsGenitive =
            {
                "", "января", "февраля", "марта", "апреля", "мая", "июня",
                "июля", "августа", "сентября", "октября", "ноября", "декабря"
            };

            Dictionary<DateTime, List<int>> dayIndices = new Dictionary<DateTime, List<int>>();
            for (int i = 0; i < data.hourly.time.Count; i++)
            {
                DateTime dt = DateTime.Parse(data.hourly.time[i], CultureInfo.InvariantCulture);
                DateTime dateKey = dt.Date;
                if (!dayIndices.ContainsKey(dateKey))
                {
                    dayIndices[dateKey] = new List<int>();
                }
                dayIndices[dateKey].Add(i);
            }

            int dayCounter = 0;
            foreach (var entry in dayIndices)
            {
                DateTime date = entry.Key;
                List<int> indices = entry.Value;

                string daySubLabel;
                if (dayCounter == 0)
                    daySubLabel = "сегодня";
                else if (dayCounter == 1)
                    daySubLabel = "завтра";
                else
                    daySubLabel = ru.DateTimeFormat.GetDayName(date.DayOfWeek);

                double uv = 0;
                if (data.daily != null && data.daily.uv_index_max != null && dayCounter < data.daily.uv_index_max.Count)
                {
                    uv = data.daily.uv_index_max[dayCounter];
                }

                DayWeather dayWeather = new DayWeather
                {
                    DayNumber = date.Day.ToString(),
                    MonthAndLabel = $"{monthsGenitive[date.Month]},\n{daySubLabel}",
                    UvText = $"УФ-индекс {(int)Math.Round(uv)}, {GetUvLevel(uv)}"
                };

                dayWeather.Periods.Add(BuildPeriod(date, "Утром", 6, 11, indices, data.hourly));
                dayWeather.Periods.Add(BuildPeriod(date, "Днём", 12, 17, indices, data.hourly));
                dayWeather.Periods.Add(BuildPeriod(date, "Вечером", 18, 23, indices, data.hourly));
                dayWeather.Periods.Add(BuildPeriod(date, "Ночью", 0, 5, indices, data.hourly));

                result.Add(dayWeather);
                dayCounter++;
            }

            return result;
        }

        private PeriodWeather BuildPeriod(DateTime date, string name, int startHour, int endHour, List<int> dayIndices, HourlyData hourly)
        {
            List<int> periodIndices = new List<int>();
            foreach (int idx in dayIndices)
            {
                DateTime dt = DateTime.Parse(hourly.time[idx], CultureInfo.InvariantCulture);
                if (dt.Hour >= startHour && dt.Hour <= endHour)
                {
                    periodIndices.Add(idx);
                }
            }

            if (periodIndices.Count == 0)
            {
                return new PeriodWeather
                {
                    DateTimeLabel = $"{date:dd.MM} {startHour:00}:00",
                    PeriodName = name,
                    TemperatureRange = "-",
                    Condition = "-",
                    Pressure = "-",
                    Humidity = "-",
                    Wind = "-",
                    FeelsLike = "-"
                };
            }

            double minTemp = periodIndices.Min(i => hourly.temperature_2m[i]);
            double maxTemp = periodIndices.Max(i => hourly.temperature_2m[i]);
            double avgPressureHpa = periodIndices.Average(i => hourly.pressure_msl[i]);
            int avgPressureMmHg = (int)Math.Round(avgPressureHpa * 0.750062);
            int avgHumidity = (int)Math.Round(periodIndices.Average(i => hourly.relative_humidity_2m[i]));
            double avgWind = periodIndices.Average(i => hourly.wind_speed_10m[i]);
            double avgWindDir = periodIndices.Average(i => hourly.wind_direction_10m[i]);
            double avgFeels = periodIndices.Average(i => hourly.apparent_temperature[i]);
            int midCode = hourly.weather_code[periodIndices[periodIndices.Count / 2]];

            return new PeriodWeather
            {
                DateTimeLabel = $"{date:dd.MM} {startHour:00}:00–{endHour:00}:00",
                PeriodName = name,
                TemperatureRange = $"{FormatTemp(minTemp)}...{FormatTemp(maxTemp)}",
                Condition = GetWeatherDescription(midCode),
                Pressure = avgPressureMmHg.ToString(),
                Humidity = $"{avgHumidity}%",
                Wind = $"{avgWind:F1} {GetWindDirection(avgWindDir)}",
                FeelsLike = FormatTemp(avgFeels)
            };
        }

        private string FormatTemp(double temp)
        {
            int rounded = (int)Math.Round(temp);
            if (rounded > 0) return $"+{rounded}°";
            return $"{rounded}°";
        }

        private string GetUvLevel(double uv)
        {
            if (uv < 3) return "низкий";
            if (uv < 6) return "средний";
            if (uv < 8) return "высокий";
            return "очень высокий";
        }

        private string GetWindDirection(double deg)
        {
            string[] dirs = { "С", "СВ", "В", "ЮВ", "Ю", "ЮЗ", "З", "СЗ" };
            int idx = (int)Math.Round(deg / 45.0) % 8;
            return dirs[idx];
        }

        private string GetWeatherDescription(int code)
        {
            switch (code)
            {
                case 0: return "Ясно";
                case 1: return "Малооблачно";
                case 2: return "Облачно с прояснениями";
                case 3: return "Пасмурно";
                case 45:
                case 48: return "Туман";
                case 51:
                case 53:
                case 55: return "Морось";
                case 61:
                case 63:
                case 65: return "Дождь";
                case 66:
                case 67: return "Ледяной дождь";
                case 71:
                case 73:
                case 75:
                case 77: return "Снег";
                case 80:
                case 81:
                case 82: return "Ливень";
                case 85:
                case 86: return "Снегопад";
                case 95:
                case 96:
                case 99: return "Гроза";
                default: return "Облачно";
            }
        }
    }
}
