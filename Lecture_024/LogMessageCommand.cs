
namespace Lecture_024;

public class LogMessageCommand : ICommand
{
    public string? Name => "LogMessage";

    public string? Description => "Logs a message to the console or a file.";

    public void Execute(Dictionary<string, object> parameters)
    {
        switch ((string)parameters["level"])
        {
            case "Info": 
                Console.ForegroundColor = ConsoleColor.Green;
                break;
            case "Warning":
                Console.ForegroundColor = ConsoleColor.Yellow;
                break;
            case "Error":
                Console.ForegroundColor = ConsoleColor.Red;
                break;
            default:
                break;
        }

        System.Console.WriteLine((string)parameters["message"]);

        Console.ForegroundColor = ConsoleColor.White;
    }
}
