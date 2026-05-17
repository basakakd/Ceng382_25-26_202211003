using System.Text.Json;

namespace PixelEats.Services
{
    public class GeocodingService
    {
        private readonly HttpClient _httpClient;

        public GeocodingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(double Latitude, double Longitude)> GetCoordinatesAsync(string address)
        {
            var apiKey = "YOUR_GOOGLE_MAPS_API_KEY";

            var encodedAddress = Uri.EscapeDataString(address);

            var url = $"https://maps.googleapis.com/maps/api/geocode/json?address={encodedAddress}&key={apiKey}";

            var response = await _httpClient.GetStringAsync(url);

            using var document = JsonDocument.Parse(response);

            var root = document.RootElement;

            var status = root.GetProperty("status").GetString();

            if (status != "OK")
                return (0, 0);

            var location = root
                .GetProperty("results")[0]
                .GetProperty("geometry")
                .GetProperty("location");

            var lat = location.GetProperty("lat").GetDouble();
            var lng = location.GetProperty("lng").GetDouble();

            return (lat, lng);
        }
    }
}