namespace Lecture_003.Project006
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var total = 1000;
            var vipThreshold = 900;

            var isVip = (total >= vipThreshold) ? true : false;
            var discount = (total >= vipThreshold) ? 0.05m : 0.0m;

            Console.WriteLine(isVip);
            Console.WriteLine(discount);


        }
    }
}