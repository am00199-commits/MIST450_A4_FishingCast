using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FishingCast.Models;
public class Suggestion
{
    [Required, Display(Name = "City, State")]
    public string Location { get; set; } = "";
    [BindNever] public WeatherForecast? Weather { get; set; }
    [BindNever] public string? Bait { get; set; }
}
