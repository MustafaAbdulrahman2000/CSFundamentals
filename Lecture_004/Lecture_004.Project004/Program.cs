using Lecture_004.Project001;

namespace Lecture_004.Project004
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String[] friends =
            {
                "Mustafa",
                "Amr",
                "Gamal",
                "Tammam",
                "Mohammad"
            };

            var slice1 = friends[..3];
            var slice2 = friends[^2..];

            slice1.Print();
            slice2.Print();
        }
    }
}