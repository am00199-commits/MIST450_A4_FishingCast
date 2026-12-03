using FishingCast.Models;
using FishingCast.Services;
using Microsoft.AspNetCore.Mvc;

namespace FishingCast.Controllers;
public class SuggestionController : Controller
{
    private readonly NoaaWeatherService _weather;
    public SuggestionController(NoaaWeatherService weather)
    {
        _weather = weather;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new Suggestion());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Suggestion suggestion)
    {
        if (!ModelState.IsValid) return View(suggestion);
        try
        {
            var trip = new FishingTrip { Location = suggestion.Location };
            suggestion.Weather = await _weather.GetForecastAsync(trip, nextPeriodOnly: true);
            var forecast = suggestion.Weather.Periods.FirstOrDefault();
            if (forecast == null) return View(suggestion);
            var conditions = forecast.Conditions.ToLowerInvariant();
            var parts = forecast.Temperature.Split(' ');
            if (conditions.Contains("thunderstorm") || conditions.Contains("lightning"))
                suggestion.Bait = "Postpone fishing until thunderstorms have passed. Check official alerts.";
            else if (conditions.Contains("snow") || conditions.Contains("freezing"))
                suggestion.Bait = "If conditions are safe, try small jigs or soft plastics with a slow retrieve.";
            else if (conditions.Contains("rain") || conditions.Contains("showers"))
                suggestion.Bait = "Try spinnerbaits or brightly colored crankbaits for visibility in stained water.";
            else if (int.TryParse(parts[0], out int temperature) && forecast.Temperature.EndsWith("°F") && temperature < 50)
                suggestion.Bait = "Try small jigs, ned rigs or slowly retrieved jerkbaits.";
            else if (conditions.Contains("cloud") || conditions.Contains("overcast"))
                suggestion.Bait = "Try spinnerbaits, swimbaits or crankbaits to cover water.";
            else
                suggestion.Bait = "Try natural-colored soft plastic worms or jigs near cover.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
        {
            ModelState.AddModelError("Location", "Weather or location lookup is unavailable. Please try again.");
        }
        return View(suggestion);
    }
}
