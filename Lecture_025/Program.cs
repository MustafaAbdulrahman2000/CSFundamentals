using Lecture_025;

var user = new User
{
    FirstName = "Mustafa",
    LastName = "Aly",
    Email = "ahmos2970@gmail.com",
    Age = 25
};

var product = new Product
{
    Name = "TAB",
    Price = 20000m,
    Description = "New smart phone with powerful advantages.",
    Category = "Electronics"
};

var errorMessages = new Validator().GetValidationErrors(product);

foreach (var message in errorMessages)
{
    System.Console.WriteLine(message);
}

System.Console.WriteLine(new Validator().IsObjectValid(product));
