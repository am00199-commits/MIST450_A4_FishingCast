namespace FishingCast.Models;
public record ForecastPeriod(string Name, string Temperature, string Wind, string Precipitation, string Conditions);
public class WeatherForecast
{
    public List<ForecastPeriod> Periods { get; set; } = new();
    public string Message { get; set; } = "";
}
public record TripDetails(FishingTrip Trip, WeatherForecast Weather);
