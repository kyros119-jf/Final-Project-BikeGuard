using Final_Project_BikeGuard.Models;
using System.Threading.Tasks;

namespace Final_Project_BikeGuard.Models;

  public class MovingTracker : ITracker 
  {
    private bool hasSentFirstLocation;

    public async Task<GpsLocation> GetCurrentLocationAsync()
    {
        // Simulate getting the current GPS location
        await Task.Delay(100); // Simulate some delay
        if (!hasSentFirstLocation)
        {
            hasSentFirstLocation = true;
            return new GpsLocation(41.221, -111.974); // Return a fixed location for testing
        }
        return new GpsLocation(41.223, -111.974); // Return a different fixed location for testing
    }
  }