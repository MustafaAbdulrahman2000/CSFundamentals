using Lecture_022;

var vehicles = new VehicleCollection();
vehicles.Add(new Vehicle("TRK101", "Truck", 40.7128, -74.0060)); // New York
            vehicles.Add(new Vehicle("VAN201", "Van", 34.0522, -118.2437));  // Los Angeles
            vehicles.Add(new Vehicle("CAR301", "Car", 41.8781, -87.6298));   // Chicago
            vehicles.Add(new Vehicle("TRK102", "Truck", 40.730610, -73.935242));

var groupedVehicles = vehicles.GroupByType();

foreach (var v in groupedVehicles)
{
    Console.WriteLine(v);
}

// Check equality
var v1 = new Vehicle("TRK101", "Truck", 0, 0);
var v2 = new Vehicle("TRK101", "Truck", 0, 0);
Console.WriteLine(v1.Equals(v2));