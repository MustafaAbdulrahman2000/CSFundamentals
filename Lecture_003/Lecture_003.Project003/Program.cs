namespace Lecture_003.Project003
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Logical AND operator");

            Console.WriteLine(true && true);
            Console.WriteLine(true && false);
            Console.WriteLine(false && true);
            Console.WriteLine(false && false);

            Console.WriteLine("====================");

            Console.WriteLine("Logical OR operator");

            Console.WriteLine(true || true);
            Console.WriteLine(true || false);
            Console.WriteLine(false || true);
            Console.WriteLine(false || false);

            Console.WriteLine("====================");

            Console.WriteLine("Logical XOR operator");

            Console.WriteLine(true ^ true);
            Console.WriteLine(true ^ false);
            Console.WriteLine(false ^ true);
            Console.WriteLine(false ^ false);

            Console.WriteLine("====================");
        }
    }
}