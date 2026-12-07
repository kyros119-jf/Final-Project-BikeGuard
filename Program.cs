using Final_Project_BikeGuard.Models;
using Final_Project_BikeGuard.Models.Services;
using System.Text.Json;

Bicycle gt = new Bicycle("GT", "Aggressor Pro", 2018);
Bicycle trek = new Bicycle("Trek", "Marlin 7", 2020);

BicycleManager manager = new BicycleManager();

manager.AddBicycle(gt);

manager.AddBicycle(trek);

Console.WriteLine();

manager.ListBicycles();

Console.WriteLine();
Console.WriteLine("Choose a bike to track:");
Console.WriteLine($"1. {gt.Brand} {gt.Model}");
Console.WriteLine($"2. {trek.Brand} {trek.Model}");

Bicycle selectedBike;
while (true)
{
    Console.Write("Enter 1 or 2: ");
    string? choice = Console.ReadLine()?.Trim();

    if (choice == null) return;
    if (choice == "1") { selectedBike = gt; break; }
    if (choice == "2") { selectedBike = trek; break; }

    Console.WriteLine("Please choose 1 or 2.");
}

var safeZone = new SafeZone(41.220, 41.222, -111.975, -111.973);

while (true)
{
    Console.Write($"Arm the {selectedBike.Brand} {selectedBike.Model} before simulating movement? (y/n): ");
    string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();

    if (answer == "y")
    {
        selectedBike.Arm();
        break;
    }

    if (answer == "n")
    {
        Console.WriteLine($"The {selectedBike.Brand} {selectedBike.Model} will stay disarmed.\n");
        break;
    }

    if (answer is null) return;
    Console.WriteLine("Please enter y or n.");
}
string filePath = Path.GetFullPath("alerts.json");
var alertHistory = new List<SecurityAlert>();

if (File.Exists(filePath))
{
    string savedJson = await File.ReadAllTextAsync(filePath);
    alertHistory = JsonSerializer.Deserialize<List<SecurityAlert>>(savedJson)
        ?? new List<SecurityAlert>();
}

ITracker tracker = new MovingTracker();
GpsLocation firstLocation = await tracker.GetCurrentLocationAsync();
bool wasInside = safeZone.IsInside(firstLocation.Latitude, firstLocation.Longitude);

GpsLocation currentLocation = await tracker.GetCurrentLocationAsync();
bool isInside = safeZone.IsInside(currentLocation.Latitude, currentLocation.Longitude);

if (AlertRule.ShouldRaiseAlert(selectedBike .IsArmed, wasInside, isInside))
{
    Console.WriteLine();
    Console.WriteLine("BIKEGUARD SECURITY ALERT");
    Console.WriteLine($"{selectedBike.Brand} {selectedBike.Model} has left the safe zone!");
    // Save the selected bike's name so the alert history can identify it on later runs.
    var alert = new SecurityAlert(selectedBike.Id, DateTime.Now, currentLocation, $"{selectedBike.Brand} {selectedBike  .Model}");
    alertHistory.Add(alert);
    Console.WriteLine($"Detected at: {alert.DetectedAt:MMM d, yyyy h:mm:ss tt}\n");
}
manager.ListBicycles();
Console.WriteLine();

var options = new JsonSerializerOptions { WriteIndented = true };
string json = JsonSerializer.Serialize(alertHistory, options);

await File.WriteAllTextAsync(filePath, json);
Console.WriteLine($"Alert history saved to {filePath}");

Console.WriteLine();
Console.WriteLine("Recent security alerts");

var recentAlerts = alertHistory
    .OrderByDescending(alert => alert.DetectedAt)
    .Take(5);

foreach (var alert in recentAlerts)
{
    string bikeName = alert.BicycleBrand ?? $"Bike {alert.BicycleId}";
    Console.WriteLine($"{alert.DetectedAt:g} | {bikeName} | " +
                      $"GPS ({alert.Location.Latitude}, {alert.Location.Longitude})");
}