using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    /// <summary>Клиент API геокодирования: определяет координаты по названию города.</summary>
    public class GeocodingClient
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        public string BuildUrl(string name)
        {
            return AppConfig.GeocodingUrl
                   + "?name=" + Uri.EscapeDataString(name)
                   + "&count=" + AppConfig.SearchCount
                   + "&language=ru&format=json";
        }

        public async Task<List<CityInfo>> SearchAsync(string url)
        {
            var result = new List<CityInfo>();
            GeocodingDto dto = await Http.GetFromJsonAsync<GeocodingDto>(url);

            if (dto?.Results == null)
                return result;

            foreach (GeoItemDto item in dto.Results)
            {
                result.Add(new CityInfo
                {
                    Name = item.Name,
                    Country = item.Country,
                    Admin1 = item.Admin1,
                    Latitude = item.Latitude,
                    Longitude = item.Longitude
                });
            }

            return result;
        }
    }
}
