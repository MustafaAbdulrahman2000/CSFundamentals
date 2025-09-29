namespace Lecture_026;

public class Library
{
    // Properties
    public List<Book> Books { get; set; } = [];
    public List<Member> Members { get; set; } = [];
    public Dictionary<int, int> BookToMemberMap { get; set; } = [];

    // Methods
    public void AddBook(Book book)
    {
        if (book is not null)
            Books.Add(book);
    }

    public void RegisterMember(Member member)
    {
        if (member is not null)
            Members.Add(member);
    }

    public void BorrowBook(int memberId, int bookId)
    {
        // [1]: Check if the book isn't borrowed.
        if (!BookToMemberMap.ContainsKey(bookId))
        {
            var book = Books.SingleOrDefault(b => b.BookId == bookId);
            var member = Members.SingleOrDefault(m => m.MemberId == memberId);

            // [2]: Assign book to member.
            book!.IsBorrowed = true;

            // [3]: Adds book to the member's borrowed books list.
            member!.BorrowedBooks.Add(book);

            // [4]: Update book - member relationship.
            BookToMemberMap.TryAdd(bookId, memberId);
        }
        else
        {
            System.Console.WriteLine("The book is borrowed already!!");
        }
    }

    public void ReturnBook(int memberId, int bookId)
    {
        // [1]: Check if the book is borrowed.
        if (BookToMemberMap.ContainsKey(bookId))
        {
            var book = Books.SingleOrDefault(b => b.BookId == bookId);
            var member = Members.SingleOrDefault(m => m.MemberId == memberId);

            // [2]: Marked book as returned.
            book!.IsBorrowed = false;

            // [3]: Remove book from member's borrowed book list.
            member!.BorrowedBooks.Remove(book);

            // [4]: Remove book - member relationship.
            BookToMemberMap.Remove(bookId);
        }
        else
        {
            System.Console.WriteLine("The book isn't borrowed");
        }
    }

    public void ListBorrowedBooks()
    {
        System.Console.WriteLine("==========================================================");
        System.Console.WriteLine("\tMembers and their borrowed books information");
        System.Console.WriteLine("==========================================================");
    
        foreach (var member in Members)
        {
            System.Console.WriteLine($"[{member.MemberId}]: '{member.Name}'");
            foreach (var book in member.BorrowedBooks)
            {
                System.Console.WriteLine($"\t\t Book : '{book.Title}' - Author: '{book.Author}'.");
            }
            System.Console.WriteLine("");
        }
    }

    public int GetMemberBorrowCount(int memberId) => Members.SingleOrDefault(m => m.MemberId == memberId)!.BorrowedBooks.Count;
}
