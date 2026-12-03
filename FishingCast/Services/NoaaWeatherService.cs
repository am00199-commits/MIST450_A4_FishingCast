using System.Globalization;
using System.Text.Json;
using FishingCast.Models;
namespace FishingCast.Services;
public class NoaaWeatherService(HttpClient client)
{
    public async Task<(double Latitude, double Longitude)?> GeocodeAsync(string location)
    {
        var parts = location.Split(',', StringSplitOptions.TrimEntries);
        if (parts.Length != 2 || parts[0].Length < 2 || parts[1].Length < 2)
            return null;
        var query = Uri.EscapeDataString(parts[0]);
        var stateCodes = "AL AK AZ AR CA CO CT DE FL GA HI ID IL IN IA KS KY LA ME MD MA MI MN MS MO MT NE NV NH NJ NM NY NC ND OH OK OR PA RI SC SD TN TX UT VT VA WA WV WI WY DC".Split(' ');
        var stateNames = "Alabama|Alaska|Arizona|Arkansas|California|Colorado|Connecticut|Delaware|Florida|Georgia|Hawaii|Idaho|Illinois|Indiana|Iowa|Kansas|Kentucky|Louisiana|Maine|Maryland|Massachusetts|Michigan|Minnesota|Mississippi|Missouri|Montana|Nebraska|Nevada|New Hampshire|New Jersey|New Mexico|New York|North Carolina|North Dakota|Ohio|Oklahoma|Oregon|Pennsylvania|Rhode Island|South Carolina|South Dakota|Tennessee|Texas|Utah|Vermont|Virginia|Washington|West Virginia|Wisconsin|Wyoming|District of Columbia".Split('|');
        int stateIndex = Array.IndexOf(stateCodes, parts[1].ToUpperInvariant());
        string state = stateIndex >= 0 ? stateNames[stateIndex] : parts[1];
        var url = $"https://geocoding-api.open-meteo.com/v1/search?name={query}&count=20&language=en&format=json&countryCode=US";
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Accept.ParseAdd("application/json");
        using var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        if (!json.RootElement.TryGetProperty("results", out var matches) || matches.ValueKind != JsonValueKind.Array)
            return null;
        foreach (var match in matches.EnumerateArray())
        {
            if (string.Equals(match.GetProperty("name").GetString(), parts[0], StringComparison.OrdinalIgnoreCase)
                && match.TryGetProperty("admin1", out var region)
                && string.Equals(region.GetString(), state, StringComparison.OrdinalIgnoreCase))
                return (match.GetProperty("latitude").GetDouble(), match.GetProperty("longitude").GetDouble());
        }
        return null;
    }

    public async Task<WeatherForecast> GetForecastAsync(FishingTrip trip, bool nextPeriodOnly = false)
    {
        var result = new WeatherForecast();
        try
        {
            var coordinates = await GeocodeAsync(trip.Location);
            if (coordinates is null)
            {
                result.Message = "Location could not be found. Enter a valid US city and state.";
                return result;
            }
            var point = FormattableString.Invariant($"https://api.weather.gov/points/{coordinates.Value.Latitude:F4},{coordinates.Value.Longitude:F4}");
            using var pointJson = JsonDocument.Parse(await client.GetStringAsync(point));
            var url = pointJson.RootElement.GetProperty("properties").GetProperty("forecast").GetString();
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https" || uri.Host != "api.weather.gov")
                throw new InvalidOperationException("Forecast URL unavailable");
            using var forecastJson = JsonDocument.Parse(await client.GetStringAsync(uri));
            foreach (var period in forecastJson.RootElement.GetProperty("properties").GetProperty("periods").EnumerateArray())
            {
                var start = DateTimeOffset.Parse(period.GetProperty("startTime").GetString()!, CultureInfo.InvariantCulture);
                var end = DateTimeOffset.Parse(period.GetProperty("endTime").GetString()!, CultureInfo.InvariantCulture);
                if (!nextPeriodOnly && (start.Date > trip.TripDate.Date || end.Date < trip.TripDate.Date || (end.Date == trip.TripDate.Date && end.TimeOfDay == TimeSpan.Zero))) continue;
                string Read(string key) => period.TryGetProperty(key, out var v) && v.ValueKind != JsonValueKind.Null ? v.ToString() : "Unavailable";
                var rain = "Unavailable";
                if (period.TryGetProperty("probabilityOfPrecipitation", out var pop) && pop.ValueKind == JsonValueKind.Object && pop.TryGetProperty("value", out var value) && value.ValueKind == JsonValueKind.Number)
                    rain = value.ToString() + "%";
                result.Periods.Add(new ForecastPeriod(Read("name"), Read("temperature") + " °" + Read("temperatureUnit"), Read("windSpeed") + " " + Read("windDirection"), rain, Read("detailedForecast")));
                if (nextPeriodOnly) break;
            }
            result.Message = result.Periods.Count == 0 ? "No forecast is available for this trip date. NOAA generally provides forecasts for the next seven days." : "Review wind, precipitation and any thunderstorm concerns before heading out. Always check current official alerts before going on the water.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
        {
            result.Message = "The NOAA forecast is currently unavailable for this location. Check the city and state or try again later.";
        }
        return result;
    }
}
