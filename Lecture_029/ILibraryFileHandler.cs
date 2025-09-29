namespace Lecture_029;

public interface ILibraryFileHandler
{
    public void AddBook(Book book);
    public IEnumerable<Book> GetAllBooks();
    public Book? FindBookById(int bookId);
    public bool UpdateBookStatus(int bookId, string status);
}
