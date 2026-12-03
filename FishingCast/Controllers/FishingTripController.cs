using FishingCast.Data;
using FishingCast.Models;
using FishingCast.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace FishingCast.Controllers;
public class FishingTripController(FishingDbContext context, NoaaWeatherService weather) : Controller
{
    private async Task<bool> ResolveLocationAsync(FishingTrip trip)
    {
        // Validate the city and state without storing coordinates.
        if (!ModelState.IsValid) return false;
        try
        {
            var coordinates = await weather.GeocodeAsync(trip.Location);
            if (coordinates is null)
            {
                ModelState.AddModelError(nameof(FishingTrip.Location), "Enter a valid US city and state (e.g., Morgantown, WV).");
                return false;
            }
            return true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
        {
            ModelState.AddModelError(nameof(FishingTrip.Location), "Location lookup is temporarily unavailable. Please try again.");
            return false;
        }
    }
    public async Task<IActionResult> Index() => View(await context.FishingTrips.OrderBy(t => t.TripDate).ToListAsync());
    [HttpGet] public IActionResult Create() => View(new FishingTrip());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LakeName,Location,TripDate,TargetSpecies,Notes")] FishingTrip trip)
    {
        if (!await ResolveLocationAsync(trip)) return View(trip);
        context.FishingTrips.Add(trip);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Details(int id)
    {
        var trip = await context.FishingTrips.FindAsync(id);
        if (trip == null) return NotFound();
        return View(new TripDetails(trip, await weather.GetForecastAsync(trip)));
    }
    [HttpGet] public async Task<IActionResult> Edit(int id)
    {
        var trip = await context.FishingTrips.FindAsync(id);
        return trip == null ? NotFound() : View(trip);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,LakeName,Location,TripDate,TargetSpecies,Notes")] FishingTrip trip)
    {
        if (id != trip.Id) return NotFound();
        if (!await ResolveLocationAsync(trip)) return View(trip);
        var saved = await context.FishingTrips.FindAsync(id);
        if (saved == null) return NotFound();
        saved.LakeName = trip.LakeName; saved.Location = trip.Location;
        saved.TripDate = trip.TripDate; saved.TargetSpecies = trip.TargetSpecies;
        saved.Notes = trip.Notes;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Delete(int id)
    {
        var trip = await context.FishingTrips.FindAsync(id);
        return trip == null ? NotFound() : View(trip);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var trip = await context.FishingTrips.FindAsync(id);
        if (trip == null) return NotFound();
        context.FishingTrips.Remove(trip);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
