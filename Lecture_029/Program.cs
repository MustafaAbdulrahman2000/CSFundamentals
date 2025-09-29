using Lecture_029;

using (var handler = new FileHandler("library.txt"))
{
    System.Console.WriteLine("===============================================");
    System.Console.WriteLine("Library Management System");
    System.Console.WriteLine("===============================================");
    System.Console.WriteLine("");

    // 1) Print all books
    foreach (var book in handler.GetAllBooks())
    {
        System.Console.WriteLine($"Book Id: {book.BookId}"); 
        System.Console.WriteLine($"Book title: {book.Title}"); 
        System.Console.WriteLine($"Book author: {book.Author}"); 
        System.Console.WriteLine($"Book status: {book.Status}");    
        System.Console.WriteLine("");
        System.Console.WriteLine("===============================================");
    }
    
    // 2) Add new book.
    handler.AddBook(new Book
    {
        BookId = 4,
        Title = "The Hobbit",
        Author = "J.R.R. Tolkien",
        Status = "Available"
    });
    
    // 3) Search book with id = 3. 
    var retrievedBook = handler.FindBookById(3);

    System.Console.WriteLine($"Book Id: {retrievedBook!.BookId}"); 
    System.Console.WriteLine($"Book title: {retrievedBook!.Title}"); 
    System.Console.WriteLine($"Book author: {retrievedBook!.Author}"); 
    System.Console.WriteLine($"Book status: {retrievedBook!.Status}");    
    System.Console.WriteLine("");
    System.Console.WriteLine("===============================================");

    // 4) Update book with id = 2 to be available.
    var result = handler.UpdateBookStatus(2, "Available");
    
    // 5) Print all books.
    foreach (var book in handler.GetAllBooks())
    {
        System.Console.WriteLine($"Book Id: {book.BookId}"); 
        System.Console.WriteLine($"Book title: {book.Title}"); 
        System.Console.WriteLine($"Book author: {book.Author}"); 
        System.Console.WriteLine($"Book status: {book.Status}");    
        System.Console.WriteLine("");
        System.Console.WriteLine("===============================================");
    }
}