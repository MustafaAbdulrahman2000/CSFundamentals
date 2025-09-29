using Core;
using Storage;

namespace Lecture_023;

public class UIManager
{
    private ProductManager manager = new();
    private StorageManager storage = new();

    public void Choice001_AddProduct(string name, int quantity, decimal price, Category category)
    {
        var product = new Product 
        {
            ProductName = name,
            Quantity = quantity,
            Price = price,
            ProductCategory = category
        };

        try
        {
            manager.AddProduct(product);
            System.Console.WriteLine("Product is added successfully");
        }
        catch(ArgumentException ex1)
        {
            System.Console.WriteLine(ex1.Message);   
        }
        catch(InvalidOperationException ex2)
        {
            System.Console.WriteLine(ex2.Message);
        }
        finally
        {
            System.Console.WriteLine("===================================================");    
        }
    }
    public void Choice002_ViewAllProducts()
    {
        System.Console.WriteLine("Product ID \t || Product name \t || Quantity \t || Price \t || Category \t ||");
        foreach (var product in manager.ListProducts())
        {
            System.Console.WriteLine(product.ProductID + " \t || " + product.ProductName + " \t || " + product.Quantity.ToString() + " \t || " + product.Price.ToString() + " \t || " + product.ProductCategory.ToString() + " \t || ");            
        }
    }
    public void Choice003_DeleteProduct(string id)
    {
        try
        {
            manager.RemoveProduct(id);
            System.Console.WriteLine("Product is removed successfully");
        }
        catch(InvalidOperationException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
        finally 
        {
            System.Console.WriteLine("==================================================="); 
        }
    }
    public void Choice004_SaveInventory()
    {
        storage.SaveProducts(manager.ListProducts());
    
        System.Console.WriteLine("Products in inventory saved successfully");
        System.Console.WriteLine("==================================================="); 
    }
    public void Choice005_LoadProducts()
    {
        var products = storage.LoadProducts();

        foreach (var product in products)
        {
            manager.AddProduct(product);
        }
    
        System.Console.WriteLine("Products are loaded successfully");
        System.Console.WriteLine("==================================================="); 
    }
}
