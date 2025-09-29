namespace Lecture_005.Project001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Expression types
            // Primary expression => var <identifier> = <member lookup>.<method call>();
            var value1 = Math.Sin(30);
            var value2 = Math.Cos(30);
            var value3 = Math.Tan(30);

            Console.WriteLine($"Sin of 30 : {value1}");
            Console.WriteLine($"Cos of 30 : {value2}");
            Console.WriteLine($"Tan of 30 : {value3}");

            // Statement assignment => var <identifier> = <value>;
            var id = 2018170387;

            Console.WriteLine(id);

            // Void expression => <member lookup>.<method call>();
            Console.ReadKey();
        }
        
    }
}