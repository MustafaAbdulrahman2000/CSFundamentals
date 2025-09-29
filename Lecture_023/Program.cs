using Core;
using Lecture_023;

System.Console.WriteLine("==================================================="); 
System.Console.WriteLine("Inventory Management System");
System.Console.WriteLine("==================================================="); 

var uiManager = new UIManager();


while(true)
{            
    
    System.Console.WriteLine("1. Add Product.");
    System.Console.WriteLine("2. View All Products.");
    System.Console.WriteLine("3. Delete Product.");
    System.Console.WriteLine("4. Save Inventory.");
    System.Console.WriteLine("5. Load Inventory.");

    System.Console.WriteLine("");

    System.Console.Write("Please, enter your choice : ");
    var choice = Convert.ToInt32(Console.ReadLine());
    
    switch(choice)
    {
        case 1: 
            System.Console.Write("Please, enter product name : ");
            var name = Console.ReadLine();

            System.Console.Write("Please, enter product quantity : ");
            var quantity = Convert.ToInt32(Console.ReadLine());

            System.Console.Write("Please, enter product price : $");
            var price = Convert.ToDecimal(Console.ReadLine());

            System.Console.WriteLine("Please, enter product category : ");
            System.Console.WriteLine("[E] Electronics - [T] Toys - [B]Books - [C] Clothing - [S] Sports - [O] Others");
            Category category = Console.Read() switch 
            {
                'E' =>  Category.Electronics,
                'T' => Category.Toys,
                'B' => Category.Books,
                'S' => Category.Sports,
                'O' => Category.Others
            };

            uiManager.Choice001_AddProduct(name, quantity, price, category);        
            break;

        case 2:
            uiManager.Choice002_ViewAllProducts();
            break;

        case 3:
            System.Console.Write("Please, enter product id to remove : ");
            var id = Console.ReadLine();

            uiManager.Choice003_DeleteProduct(id);
            break;

        case 4:
            uiManager.Choice004_SaveInventory();
            break;
        case 5:
            uiManager.Choice005_LoadProducts();
            break;
        default:
            System.Console.WriteLine("Invalid Choice.");
            System.Console.WriteLine("===================================================");        
            break;
    }

    System.Console.WriteLine("if you want to end press [n]:");
    char operations = (char)System.Console.Read();
    
    if (operations == 'n')
        break;

    System.Console.WriteLine("===================================================");        
}