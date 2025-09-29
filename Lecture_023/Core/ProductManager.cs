namespace Core;

public class ProductManager
{
    private static int counter = 0;
    private List<Product> products = [];

    public void AddProduct(Product product)
    {
        if (product is null)
            throw new ArgumentException("Error: Product value undefined, Please check information of the product.");

        if (products.FirstOrDefault(p => p.ProductID == product.ProductID) is not null)
            throw new InvalidOperationException("Error: Product already exists, Please enter a new product information.");  

        product.ProductID = "PRD" + (++counter).ToString("D4"); 
        products.Add(product);
    }
    public void RemoveProduct(string id)
    {
        var product = FindProductById(id);

        if (product is not null)
            throw new InvalidOperationException("Error: Product already existing so can't be removed.");

        products.Remove(product);
    }
    public IEnumerable<Product> ListProducts() => products;
    public Product FindProductById(string id) => products.FirstOrDefault(p=> p.ProductID == id);
}
