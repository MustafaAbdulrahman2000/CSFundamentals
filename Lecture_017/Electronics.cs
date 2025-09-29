namespace Lecture_017;

public class Electronics: Product
{
    public int WarrantyPeriod { get; set; }

    public Electronics(string? productName, int productID, decimal price, int warrantyPeriod): base(productName, productID, price)
    {
        WarrantyPeriod = warrantyPeriod;
    }

    public override decimal CalculateDiscount() => (Price * 0.05m);

    public override void DisplayDetails()
    {
        base.DisplayDetails();

        System.Console.WriteLine($"4. Product warranty period : {WarrantyPeriod}");
        System.Console.WriteLine("==================================");  
    }
}
