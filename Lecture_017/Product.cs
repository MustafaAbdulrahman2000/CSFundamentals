namespace Lecture_017;

public abstract class Product
{

    public string? ProductName { get; set; }
    public int ProductID { get; set; }
    public decimal Price { get; set; }

    public Product(string? productName, int productID, decimal price)
    {
        ProductName = productName;
        ProductID = productID;
        Price = price;
    }


    public abstract decimal CalculateDiscount();
    public virtual void DisplayDetails() 
    {
        System.Console.WriteLine("==================================");

        System.Console.WriteLine($"1. Product name : {ProductName}");
        System.Console.WriteLine($"2. Product id : {ProductID}");
        System.Console.WriteLine($"3. Product price : ${Price}");      
    }
}
