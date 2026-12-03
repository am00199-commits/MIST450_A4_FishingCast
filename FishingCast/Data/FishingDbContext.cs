
using FishingCast.Models;
using Microsoft.EntityFrameworkCore;

namespace FishingCast.Data;

public class FishingDbContext : DbContext
{
    public FishingDbContext(DbContextOptions<FishingDbContext> options) : base(options) { }

    public DbSet<FishingTrip> FishingTrips { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FishingTrip>().HasData(
            new FishingTrip
            {
                Id = 101,
                LakeName = "Cheat Lake",
                Location = "Morgantown, WV",
                TripDate = new DateTime(2026, 12, 4),
                TargetSpecies = "Largemouth Bass",
                Notes = "Fishing from the boat."
            },

            new FishingTrip
            {
                Id = 102,
                LakeName = "Stonewall Jackson Lake",
                Location = "Roanoke, WV",
                TripDate = new DateTime(2026, 12, 5),
                TargetSpecies = "Muskie",
                Notes = "Using large swimbaits."
            },

            new FishingTrip
            {
                Id = 103,
                LakeName = "Summersville Lake",
                Location = "Summersville, WV",
                TripDate = new DateTime(2026, 12, 6),
                TargetSpecies = "Smallmouth Bass",
                Notes = "Fishing near rocky shorelines."
            },

            new FishingTrip
            {
                Id = 104,
                LakeName = "Tygart Lake",
                Location = "Grafton, WV",
                TripDate = new DateTime(2026, 12, 7),
                TargetSpecies = "Walleye",
                Notes = "Using jerkbaits and minnows."
            },

            new FishingTrip
            {
                Id = 105,
                LakeName = "Monongahela River",
                Location = "Fairmont, WV",
                TripDate = new DateTime(2026, 12, 8),
                TargetSpecies = "Catfish",
                Notes = "Fishing from the bank."
            },

            new FishingTrip
            {
                Id = 106,
                LakeName = "Lake Erie",
                Location = "Erie, PA",
                TripDate = new DateTime(2027, 6, 12),
                TargetSpecies = "Walleye",
                Notes = "Trolling with crankbaits."
            },

            new FishingTrip
            {
                Id = 107,
                LakeName = "Lake Okeechobee",
                Location = "Okeechobee, FL",
                TripDate = new DateTime(2027, 2, 20),
                TargetSpecies = "Largemouth Bass",
                Notes = "Fishing around vegetation using frogs."
            },

            new FishingTrip
            {
                Id = 108,
                LakeName = "Lake Norman",
                Location = "Mooresville, NC",
                TripDate = new DateTime(2027, 4, 17),
                TargetSpecies = "Spotted Bass",
                Notes = "Fishing near docks with soft plastics."
            },

            new FishingTrip
            {
                Id = 109,
                LakeName = "Kentucky Lake",
                Location = "Benton, KY",
                TripDate = new DateTime(2027, 5, 8),
                TargetSpecies = "Crappie",
                Notes = "Using live minnows and small jigs."
            },

            new FishingTrip
            {
                Id = 110,
                LakeName = "Lake Guntersville",
                Location = "Guntersville, AL",
                TripDate = new DateTime(2027, 3, 13),
                TargetSpecies = "Largemouth Bass",
                Notes = "Casting spinnerbaits near grass beds."
            },

            new FishingTrip
            {
                Id = 111,
                LakeName = "Lake Champlain",
                Location = "Burlington, VT",
                TripDate = new DateTime(2027, 7, 24),
                TargetSpecies = "Northern Pike",
                Notes = "Using spoons and large swimbaits."
            }
        );
    }
}
