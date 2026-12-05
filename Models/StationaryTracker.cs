using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_BikeGuard.Models
{
  public class StationaryTracker : ITracker
    {
      public async Task<GpsLocation> GetCurrentLocationAsync()
        {
            // Simulate getting the current GPS location
            await Task.Delay(100); // Simulate some delay
            return new GpsLocation(41.221, -111.974); // Return a fixed location for testing
        }
    }
}
