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

var safeZone = new SafeZone(41.220, 41.222, -111.975, -111.973);
while (true)
{
    Console.Write("Arm the GT before simulating movement? (y/n): ");
    string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();

    if (answer == "y")
    {
        gt.Arm();
        break;
    }

    if (answer == "n")
    {
        Console.WriteLine("The GT will stay disarmed.");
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
bool wasinside = safeZone.IsInside(firstLocation.Latitude, firstLocation.Longitude);

GpsLocation currentLocation = await tracker.GetCurrentLocationAsync();
bool isInside = safeZone.IsInside(currentLocation.Latitude, currentLocation.Longitude);

if (ShouldRaiseAlert(gt.IsArmed, wasinside, isInside))
{
    Console.WriteLine();
    Console.WriteLine("BIKEGUARD SECURITY ALERT");
    Console.WriteLine($"{gt.Brand} {gt.Model} has left the safe zone!");
    var alert = new SecurityAlert(gt.Id, DateTime.Now, currentLocation);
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
    Console.WriteLine($"{alert.DetectedAt:g} | Bike {alert.BicycleId} | " +
                      $"GPS ({alert.Location.Latitude}, {alert.Location.Longitude})");
}

static bool ShouldRaiseAlert(bool isArmed, bool wasInside, bool isInside)
{
    return isArmed && wasInside && !isInside;
}