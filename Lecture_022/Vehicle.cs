namespace Lecture_022;

public class Vehicle
{
    public string VehicleID { get; set; }
    public string Type { get; set; }
    public Location Location { get; set; } = new Location();

    public Vehicle(string id, string type, double lat, double lon)
    {
        VehicleID = id;
        Type = type;
        Location.Latitude = lat;
        Location.Longitude = lon;
    }

    public override int GetHashCode()
    {
        int hash = 13;

        hash = (hash * 7) + VehicleID.GetHashCode();
        
        return hash;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null || !(obj is Vehicle))
            return false;
        
        var temp = obj as Vehicle;

        return this.VehicleID == temp.VehicleID;
    }
}
