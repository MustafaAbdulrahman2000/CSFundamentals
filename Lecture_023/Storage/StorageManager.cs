using Core;

namespace Storage;

public class StorageManager
{
    public void SaveProducts(IEnumerable<Product> products)
    {
        string? storableFormat = "";
        
        foreach (var product in products)
        {
            storableFormat += product.ProductID + "|" + product.ProductName + "|" + product.Quantity.ToString() + "|" + product.Price.ToString()  + "|" + product.ProductCategory.ToString() + "\n";
        }   
        
        using (StreamWriter writer = new StreamWriter("../Products.txt"))
        {
            var lines = storableFormat.Split("\n");
            writer.WriteLine(lines);
        }
    }
    public IEnumerable<Product> LoadProducts()
    {
        using (StreamReader reader = new StreamReader("../Products.txt"))
        {
            var lines = reader.ReadToEnd().Split("\n");
            
            var products = new List<Product>();
            
            foreach (var line in lines)
            {
                var lineComponents = line.Split("|");

                if (Enum.TryParse(lineComponents[4], false, out Category category))
                {
                    products.Add(new Product { ProductID = lineComponents[0], ProductName = lineComponents[1], Quantity = Convert.ToInt32(lineComponents[2]), Price = Convert.ToDecimal(lineComponents[3]), ProductCategory = category});
                }

                else 
                {
                    throw new InvalidOperationException("Error: Category is corrupted");
                }
            }

            return products;
        }
    }

}
