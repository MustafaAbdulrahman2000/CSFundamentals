namespace Lecture_003.Project002
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var total = 1000;
            var vipThreshold = 900;

            var isVip = (total >= vipThreshold);
            var isVip2 = !(isVip);

            Console.WriteLine(isVip);
            Console.WriteLine(isVip2);
        }
    }
}