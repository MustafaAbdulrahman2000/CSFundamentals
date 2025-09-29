namespace Lecture_033;

public static class AcademicServiceExtensions
{
    public static void Print<T>(this IEnumerable<T> source, string title)
    {
        System.Console.WriteLine("===================================");
        System.Console.WriteLine($"\t {title}");
        System.Console.WriteLine("===================================");

        System.Console.WriteLine();

        foreach (var item in source)
        {
            System.Console.WriteLine(item);
        }

        System.Console.WriteLine();
        System.Console.WriteLine("===================================");

    }
}
