using System.ComponentModel.DataAnnotations;
namespace FishingCast.Models;
public class FishingTrip
{
    [Key] public int Id { get; set; }
    [Required, StringLength(100), Display(Name = "Lake or river")]
    public string LakeName { get; set; } = "";
    [Required, StringLength(100), Display(Name = "City, State")] public string Location { get; set; } = "";
    [DataType(DataType.Date), Display(Name = "Trip date")]
    public DateTime TripDate { get; set; } = DateTime.Today;
    [Required, StringLength(80), Display(Name = "Target species")]
    public string TargetSpecies { get; set; } = "";
    [StringLength(1000)] public string? Notes { get; set; }
}
