// Temporary file instantiation 
using Finalizer_Problem;

TemporaryFileHandler handler = new();

// Read / Write operations

handler.Write("My name is Mustafa Ahmad Abdulrahman.");

string text = handler.Read();
Console.WriteLine(text);

// Memory free process
handler = null;

GC.Collect();
GC.WaitForPendingFinalizers();

Console.WriteLine("Temporary file handler demo is completed.");