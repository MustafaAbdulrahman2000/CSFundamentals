
using System.Collections;
using System.Text;

namespace Lecture_029;

public class FileHandler : IDisposable, ILibraryFileHandler
{
    private readonly string _filePath;
    private bool _disposed = false;

    public FileHandler(string filePath)
    {
        _filePath = filePath;

        if (!File.Exists(_filePath))
        {
            using (File.Create(_filePath)) {}
        }
    }

    public void AddBook(Book book)
    {
        using (var _writer = new StreamWriter(_filePath, append: true))
        {
            // 1) Construct string record.
            var record = book.BookId.ToString() + "," +
                         book.Title + "," +
                         book.Author + "," +
                         book.Status + "\n";

            // 2) Write byte array in file.
            _writer.Write(record);
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            // Clean up unmanaged resources here if needed
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    } 
    
    public Book? FindBookById(int bookId)
    {
        var book = new Book();
        string line;

        using (var _reader = new StreamReader(_filePath))
        {
            // 1) Search in file based on bookId line by line.
            while ((line = _reader.ReadLine()!) is not null)
            {
                var tempFields = line.Split(",");

                // 2) If bookId found, then construct book object and return it. 
                if (bookId == Convert.ToInt32(tempFields[0]))
                {
                    book.BookId = Convert.ToInt32(tempFields[0]);
                    book.Title = tempFields[1];
                    book.Author = tempFields[2];
                    book.Status = tempFields[3];

                    return book;
                }
            }

            // 3) If bookId missed, then return empty book.
            return book;
        }

    }

    public IEnumerable<Book> GetAllBooks()
    {
        using (var _reader = new StreamReader(_filePath))
        {
            // 1) Read All records as string list. 
            List<string> lines = new();
            List<Book> books = new();

            string temp;
            while ((temp = _reader.ReadLine()!) is not null)
            {
                lines.Add(temp);
            }

            // 2) Construct book list in memory.
            foreach (var line in lines)
            {
                var tempFields = line.Split(",");
                var tempBook = new Book
                {
                    BookId = Convert.ToInt32(tempFields[0]),
                    Title = tempFields[1],
                    Author = tempFields[2],
                    Status = tempFields[3]
                };

                books.Add(tempBook);
            }

            // 3) Return book list.
            return books;
        }
    }

    public bool UpdateBookStatus(int bookId, string status)
    {
        string tempPath = Path.GetTempFileName();
        var _updated = false;

        using (var _reader = new StreamReader(_filePath))
        {
            using (var _writer = new StreamWriter(tempPath))
            {
                string line;

                // 1) Read content from the original file.
                while ((line = _reader.ReadLine()!) is not null)
                {
                    // 2) Split record into its fields.
                    var parts = line.Split(",");

                    // 3) Write record as it is if less than 4 fields.
                    if (parts.Length < 4)
                    {
                        _writer.WriteLine(line);
                        continue;
                    }

                    // 4) Check if first record is an integer and it equals given book id.
                    if (int.TryParse(parts[0], out int currentId) && currentId == bookId)
                    {
                        // 5) Update status value with the new one.
                        parts[3] = status;
                        _updated = true;
                    }

                    // 6) Write the record in temp file.
                    _writer.WriteLine(string.Join(',', parts));
                }
            }
        }

        // 7) Replace the content of the temp file into original file.
        File.Delete(_filePath);
        File.Move(tempPath, _filePath);

        // 8) Return operation output. 
        return _updated;
    }
}
