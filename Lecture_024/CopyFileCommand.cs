
namespace Lecture_024;

public class CopyFileCommand : ICommand
{
    public string? Name => "CopyFile";
    public string? Description => "Copies a file from source to destination.";

    public void Execute(Dictionary<string, object> parameters)
    {
        var sourceFile = (string)parameters["source"];
        var destinationFile = (string)parameters["destination"];

        using (FileStream sourceStream = new FileStream(sourceFile,FileMode.Open))
        {
            using (FileStream destinationStream = new FileStream(destinationFile, FileMode.Create))
            {
                sourceStream.CopyTo(destinationStream);
            }
        }

        System.Console.WriteLine($"File Copied Successfully from {sourceFile} to {destinationFile}.");
    }
}
