using System.Collections;

namespace Lecture_022;

public class VehicleCollection : IEnumerable<Vehicle> 
{
    private List<Vehicle> _vehicles = new List<Vehicle>();

    public void Add(Vehicle veh)
    {
        _vehicles.Add(veh);
    }

    public IEnumerator GetEnumerator()
    {
        return GetEnumerator();
    }
 


    IEnumerator<Vehicle> IEnumerable<Vehicle>.GetEnumerator()
    {
        foreach (var veh in _vehicles)
        {
            yield return veh;
        }
    }
}
