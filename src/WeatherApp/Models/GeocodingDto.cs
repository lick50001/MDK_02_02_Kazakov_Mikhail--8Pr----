using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WeatherApp.Models
{
    /// <summary>DTO ответа API геокодирования Open-Meteo (/v1/search).</summary>
    public class GeocodingDto
    {
        [JsonPropertyName("results")] public List<GeoItemDto> Results { get; set; } = new();
    }

    public class GeoItemDto
    {
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("latitude")] public double Latitude { get; set; }
        [JsonPropertyName("longitude")] public double Longitude { get; set; }
        [JsonPropertyName("country")] public string Country { get; set; }
        [JsonPropertyName("admin1")] public string Admin1 { get; set; }
    }
}
