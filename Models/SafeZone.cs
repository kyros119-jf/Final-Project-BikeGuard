namespace Final_Project_BikeGuard.Models;

public class SafeZone
{
    public double Minlatitude { get; }
    public double Maxlatitude { get; }
    public double Minlongitude { get; }
    public double Maxlongitude { get; }

    public SafeZone(double minlatitude, double maxlatitude, double minlongitude, double maxlongitude)
    {
        Minlatitude = minlatitude;
        Maxlatitude = maxlatitude;
        Minlongitude = minlongitude;
        Maxlongitude = maxlongitude;
    }

    public bool IsInside(double latitude, double longitude)
    {
        return latitude >= Minlatitude && latitude <= Maxlatitude &&
               longitude >= Minlongitude && longitude <= Maxlongitude;
    }
}
