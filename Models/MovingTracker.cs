using Final_Project_BikeGuard.Models;
using System.Threading.Tasks;

namespace Final_Project_BikeGuard.Models;

  public class MovingTracker : SimulatedTracker
  {

    // The first reading is inside the safe zone. Later readings are outside.
    private bool hasSentFirstLocation;

    protected override GpsLocation GetNextLocation()
    {
        if (!hasSentFirstLocation)
        {
            hasSentFirstLocation = true;
            return new GpsLocation(41.221, -111.974); // Return a fixed location for testing
        }
        return new GpsLocation(41.223, -111.974); // Return a different fixed location for testing
    }
  }