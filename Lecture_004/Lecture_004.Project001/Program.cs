namespace Lecture_004.Project001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            // Declaration
            String[] friends = new String[5];

            // Accessing
            friends[0] = "Mustafa";
            friends[1] = "Amr";
            friends[2] = "Gamal";
            friends[3] = "Tammam";
            friends[4] = "Mohammad";
            */

            /*
            // Initailization V1
            String[] friends = new String[5]
            {
                "Mustafa",
                "Amr",
                "Gamal",
                "Tammam",
                "Mohammad",
            };     
            */

            // Initailization V2
            String[] friends = 
            {
                "Mustafa",
                "Amr",
                "Gamal",
                "Tammam",
                "Mohammad",
            };

            // printing
            friends.Print(); 

            Console.ReadKey();
        }
    }
}