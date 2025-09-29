namespace Lecture_003.Project004
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var result1 = true || Check();

            var result2 = true | Check();

        }
        static bool Check()
        {
            Console.WriteLine("Checking ...");
            return true;
        }
    }
}