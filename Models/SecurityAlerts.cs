namespace Final_Project_BikeGuard.Models;

public record SecurityAlert(Guid BicycleId, DateTime DetectedAt, GpsLocation Location, string BicycleBrand);

