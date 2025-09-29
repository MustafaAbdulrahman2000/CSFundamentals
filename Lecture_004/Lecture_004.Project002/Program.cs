namespace Lecture_004.Project002
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char[,] ticTacToeSpace =
            {
                { 'O','X','O' },
                { 'X','O','X' },
                { 'X','X','O' }
            };

            Console.Write(ticTacToeSpace[0,0] + " ");
            Console.Write(ticTacToeSpace[0, 1] + " ");
            Console.WriteLine(ticTacToeSpace[0, 2] + " ");

            Console.Write(ticTacToeSpace[1, 0] + " ");
            Console.Write(ticTacToeSpace[1, 1] + " ");
            Console.WriteLine(ticTacToeSpace[1, 2] + " ");

            Console.Write(ticTacToeSpace[2, 0] + " ");
            Console.Write(ticTacToeSpace[2, 1] + " ");
            Console.WriteLine(ticTacToeSpace[2, 2] + " ");
        }
    }
}