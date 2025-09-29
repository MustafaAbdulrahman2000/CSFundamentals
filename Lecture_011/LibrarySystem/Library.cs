namespace Lecture_011;

public class Library
{
    private Book[] _books;

    public Book this[int index]
    {
        get 
        {
            return _books[index];
        }
        set 
        {
            _books[index] = value;
        }
    }
    public Book this[string title]
    {
        get
        {
            return _books.First(book => book.BookTitle == title);
        }
    }

    public Library(Book[] books)
    {
        _books = books;
    }
}
