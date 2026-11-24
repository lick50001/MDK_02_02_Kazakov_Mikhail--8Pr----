using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WeatherApp.Models
{
    /// <summary>DTO ответа открытого API Open-Meteo (/v1/forecast).</summary>
    public class ForecastDto
    {
        [JsonPropertyName("latitude")] public double Latitude { get; set; }
        [JsonPropertyName("longitude")] public double Longitude { get; set; }
        [JsonPropertyName("timezone")] public string Timezone { get; set; }
        [JsonPropertyName("hourly")] public HourlyDto Hourly { get; set; }
    }

    public class HourlyDto
    {
        [JsonPropertyName("time")] public List<string> Time { get; set; } = new();
        [JsonPropertyName("temperature_2m")] public List<double?> Temperature { get; set; } = new();
        [JsonPropertyName("relative_humidity_2m")] public List<double?> Humidity { get; set; } = new();
        [JsonPropertyName("surface_pressure")] public List<double?> Pressure { get; set; } = new();
    }
}
