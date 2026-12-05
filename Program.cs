using Final_Project_BikeGuard.Models;
using Final_Project_BikeGuard.Models.Services;

Bicycle gt = new Bicycle("GT", "Aggressor Pro", 2018);
Bicycle trek = new Bicycle("Trek", "Marlin 7", 2020);

BicycleManager manager = new BicycleManager();

manager.AddBicycle(gt);

manager.AddBicycle(trek);

Console.WriteLine();

manager.ListBicycles();

Console.WriteLine();

var safeZone = new SafeZone(41.220, 41.222, -111.975, -111.973);
gt.Arm();

var alertHistory = new List<SecurityAlert>();

ITracker tracker = new MovingTracker();
GpsLocation firstLocation = await tracker.GetCurrentLocationAsync();
bool wasinside = safeZone.IsInside(firstLocation.Latitude, firstLocation.Longitude);

GpsLocation currentLocation = await tracker.GetCurrentLocationAsync();
bool isInside = safeZone.IsInside(currentLocation.Latitude, currentLocation.Longitude);

if (gt.IsArmed && wasinside && !isInside)
{
    Console.WriteLine();
    Console.WriteLine("BIKEGUARD SECURITY ALERT");
    Console.WriteLine($"{gt.Brand} {gt.Model} has left the safe zone!");
    var alert = new SecurityAlert(gt.Id, DateTime.Now, currentLocation);
    alertHistory.Add(alert);
    Console.WriteLine($"Detected at: {alert.DetectedAt:MMM d, yyyy h:mm:ss tt}\n");
}
manager.ListBicycles();