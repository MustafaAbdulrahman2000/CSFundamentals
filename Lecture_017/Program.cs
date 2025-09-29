using Lecture_017;

void PrintProdutDetails(IEnumerable<Product> products)
{
    foreach (var product in products)
    {
        product.DisplayDetails();
    }
} 


List<Product> products = new() 
{
    new Electronics("Laptop", 101, 1000, 2),
    new Clothing("T-Shirt", 102, 25, "L"),
    new Groceries("Apple", 103, 2, DateTime.Now.AddMonths(1))
};

PrintProdutDetails(products);