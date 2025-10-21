namespace MauiApp1.Models;

public class LocationData
{
    public int Id { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public DateTime Timestamp { get; set; }

    public LocationData()
    {
        Timestamp = DateTime.Now;
    }

    public LocationData(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
        Timestamp = DateTime.Now;
    }
}
