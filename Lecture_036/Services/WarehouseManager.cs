
namespace Lecture_036;

public class WarehouseManager(List<Product>? inventory) : IReportGenerator
{
    private readonly List<Product>? _inventory = inventory;
    private readonly Random _received = new();
    private readonly Random _shipped = new();

    public Tuple<string, int> GetTopProduct()
    {
        if (_inventory is null)
            return Tuple.Create("", 0);

        var topProduct = _inventory.MaxBy(p => p.Quantity);

        return Tuple.Create(topProduct!.Name, topProduct.Quantity)!;
    }

    public (int received, int shipped) TrackChanges(int productId)
    {
        if (_inventory is null)
            return (0, 0);

        var product = _inventory.FirstOrDefault(p => p.Id == productId);

        if (product is null)
            return (0, 0);

        var received = _received.Next(1, 10);
        var shipped = _shipped.Next(1, product.Quantity);

        product.Quantity += received;
        product.Quantity -= shipped;

        return (received, shipped);
    }

    public ValueTuple<string, int, bool> GetProductStatus(int productId)
    {
        if (_inventory is null)
            return ("", 0, false);

        var product = _inventory.FirstOrDefault(p => p.Id == productId);

        if (product is null)
            return ("", 0, false);

        return (product.Name, product.Quantity, product.Quantity < product.RecordLevel)!;
    }

    public void PrintProductStatusDeconstructed(int productId)
    {
        (string name, int quantity, bool status) = GetProductStatus(productId);
        var statusFlag = status ? "Red" : "Green";
        
        System.Console.WriteLine($" Product Name : {name}");
        System.Console.WriteLine($" Product Quantity : {quantity}");
        System.Console.WriteLine($" Product Status: {statusFlag}");
    }
}
