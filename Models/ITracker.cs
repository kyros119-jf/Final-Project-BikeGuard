using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_BikeGuard.Models
{
    public interface ITracker
    {
        Task<GpsLocation> GetCurrentLocationAsync();

    }
}
