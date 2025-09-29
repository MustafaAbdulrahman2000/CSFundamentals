using Lecture_036;

var inventory = new List<Product>
{
    new()
    {
        Id = 1,
        Name = "Laptop",
        Quantity = 20,
        RecordLevel = 10
    },
    new()
    {
        Id = 2,
        Name = "Mouse",
        Quantity = 150,
        RecordLevel = 50
    },
    new()
    {
        Id = 3,
        Name = "Keyboard",
        Quantity = 5,
        RecordLevel = 10
    }
};

var warehouseManager = new WarehouseManager(inventory);

System.Console.WriteLine("Top product");
System.Console.WriteLine("=======================");

System.Console.WriteLine($"Product Name: {warehouseManager.GetTopProduct().Item1}");
System.Console.WriteLine($"Product Quantity : {warehouseManager.GetTopProduct().Item2}");

System.Console.WriteLine($"Change tracking for product 1");

System.Console.WriteLine("=======================");
System.Console.WriteLine($"Received : {warehouseManager.TrackChanges(1).received}");
System.Console.WriteLine($"Shipped : {warehouseManager.TrackChanges(1).shipped}");

System.Console.WriteLine("=======================");

warehouseManager.PrintProductStatusDeconstructed(3);


