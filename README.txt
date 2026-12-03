FishingCast - MIST 450
Open FishingCast.slnx in Visual Studio with the .NET 10 SDK. Build the solution.
This version removes stored latitude and longitude from FishingTrip. Coordinates are looked up temporarily for NOAA forecasts. Five sample trips are included via HasData (IDs 101-105).
Existing database: copy your original Migrations folder into the project before generating a migration. In Package Manager Console, run Add-Migration RemoveCoordinatesAndSeedTrips, inspect the migration for DropColumn and InsertData, and then Update-Database. Back up existing data first and verify IDs 101-105 are unused. Do not apply a CreateTable migration to an existing table.
Fresh database: Add-Migration InitialFishingTrips, then Update-Database. Use a new database name in appsettings.json if you want a separate database without modifying the old one.
Run the HTTPS profile. NOAA only provides near-term forecasts. Seed dates are fixed December 4-8, 2026; edit them later as needed. Internet access is required for city validation and forecasts.
Build and live API testing must be done in Visual Studio; .NET SDK and LocalDB were unavailable in the authoring environment.
