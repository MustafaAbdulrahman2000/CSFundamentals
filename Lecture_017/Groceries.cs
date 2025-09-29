namespace Lecture_017;

public class Groceries: Product
{
    public DateTime ExpiryDate { get; set; }

    public Groceries(string? productName, int productID, decimal price, DateTime expiryDate): base(productName, productID, price)
    {
        ExpiryDate = expiryDate;
    }


    public override decimal CalculateDiscount() => (Price * 0.15m);

    public override void DisplayDetails()
    {
        base.DisplayDetails();

        System.Console.WriteLine($"4. Product expiry date : {ExpiryDate}");
        System.Console.WriteLine("==================================");  
    }

    
}
