using System;
using System.Collections.Generic;
using System.Text;
namespace Final_Project_BikeGuard.Models;

public class StationaryTracker : SimulatedTracker
{
    protected override GpsLocation GetNextLocation()
    {
        return new GpsLocation(41.221, -111.974); // Return a fixed location for testing
    }
}

