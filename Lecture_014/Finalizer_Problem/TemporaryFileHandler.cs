namespace Finalizer_Problem;

public class TemporaryFileHandler : IDisposable
{
    private readonly string _tempFilePath;
    private bool _disposed = false;

    public TemporaryFileHandler()
    {
        _tempFilePath = Path.GetTempFileName();
        Console.WriteLine($"Temporary file is created at : {_tempFilePath}");
    }

    public void Write(string content)
    {
        if (_disposed)
            throw new ObjectDisposedException("TemporaryFileHandler");

        File.WriteAllText(_tempFilePath, content);
        Console.WriteLine($"Content is written to temporary file.");
    }

    public string Read()
    {
        if (_disposed)
            throw new ObjectDisposedException("TemporaryFileHandler");

        Console.WriteLine($"Content is read from the temporary file.");
        return File.ReadAllText(_tempFilePath);
    }

    public void Dispose()
    {
        Dispose(true);
        System.Console.WriteLine("Dispose works");
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (File.Exists(_tempFilePath))
            {
                File.Delete(_tempFilePath);
                Console.WriteLine("Temporary file is deleted");
            }

            _disposed = true;
        }
    }

    ~TemporaryFileHandler()
    {
        Console.WriteLine("Finalizer works");
        Dispose(false);
    }
}
