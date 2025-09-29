namespace Lecture_022;

public static class ExtensionsContainer
{
    public static Dictionary<string, List<Vehicle>> GroupByType(this IEnumerable<Vehicle> vehicles)
    {
        var groupedVehicles = new Dictionary<string, List<Vehicle>>();

        foreach (var vehicle in vehicles)
        {
                if (!groupedVehicles.ContainsKey(vehicle.Type))
                {
                    groupedVehicles[vehicle.Type] = new List<Vehicle>();
                }
                
                groupedVehicles[vehicle.Type].Add(vehicle);   
        }

        return groupedVehicles;
    }
}
