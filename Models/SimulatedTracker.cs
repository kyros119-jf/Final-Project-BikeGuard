using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_BikeGuard.Models;

public abstract class SimulatedTracker : ITracker
{
    public async Task<GpsLocation> GetCurrentLocationAsync()
    {
        // Simulate getting the current GPS location
        await Task.Delay(100); // Simulate some delay
        return GetNextLocation();   

    }


    protected abstract GpsLocation GetNextLocation();

}
