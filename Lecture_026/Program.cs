using Lecture_026;

var library = new Library();

library.AddBook(new Book { BookId = 101, Author = "J.R.R. Tolkien", Title = "The Hobbit" });
library.AddBook(new Book { BookId = 102, Author = "George Orwell", Title = "1984" });
library.AddBook(new Book { BookId = 103, Author = "Robert C. Martin", Title = "Clean Code" });

library.RegisterMember(new Member { MemberId = 1, Name = "Alice Johnson"});
library.RegisterMember(new Member { MemberId = 2, Name = "Bob Smith"});

library.BorrowBook(1, 101);
library.BorrowBook(2, 102);
library.BorrowBook(1, 103);

library.ListBorrowedBooks();

System.Console.WriteLine($"Alice borrows {library.GetMemberBorrowCount(1)} books."); 

library.ReturnBook(1, 101);
library.ListBorrowedBooks();


