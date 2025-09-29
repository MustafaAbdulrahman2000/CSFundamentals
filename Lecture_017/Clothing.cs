namespace Lecture_017;

public sealed class Clothing: Product
{
    public string? Size { get; set; }

    public Clothing(string? productName, int productID, decimal price, string? size): base(productName, productID, price)
    {
        Size = size;
    }

    public override decimal CalculateDiscount() => (Price * 0.10m);

    public override void DisplayDetails()
    {
        base.DisplayDetails();

        System.Console.WriteLine($"4. Product size : {Size}");
        System.Console.WriteLine("==================================");  
    }

    
}
