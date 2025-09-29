namespace Lecture_002.Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            // declaration [ <data type> <identifier>; ]
            int variable;

            // assignment [ <identifier> = <value>; ]
            variable = 1;

            // initialization [ <data type> <identifier> = <initial value>; ]
            int variable2 = 2;

            // reference type
            String textVariable1;
            textVariable1 = "Mustafa A.";

            String textVariable2 = "Timo H.";

            // concatenation 
            String textVariable3 = textVariable1 + " - " + textVariable2;
            String textVariable4 = $"{textVariable1} - {textVariable2}";

            Console.WriteLine(textVariable3);
            Console.WriteLine(textVariable4);


            // limits of numerical data types

            Console.WriteLine($"sbyte : {sbyte.MinValue} -> {sbyte.MaxValue}");
            Console.WriteLine($"byte : {byte.MinValue} -> {byte.MaxValue}");
            Console.WriteLine($"short : {short.MinValue} -> {short.MaxValue}");
            Console.WriteLine($"ushort : {ushort.MinValue} -> {ushort.MaxValue}");
            Console.WriteLine($"int : {int.MinValue} -> {int.MaxValue}");
            Console.WriteLine($"uint : {uint.MinValue} -> {uint.MaxValue}");
            Console.WriteLine($"long : {long.MinValue} -> {long.MaxValue}");
            Console.WriteLine($"ulong : {ulong.MinValue} -> {ulong.MaxValue}");

            Console.WriteLine($"float : {float.MinValue} -> {float.MaxValue}");
            Console.WriteLine($"double : {double.MinValue} -> {double.MaxValue}");
            Console.WriteLine($"decimal : {decimal.MinValue} -> {decimal.MaxValue}");

            // var keyword
            var text = "Mustafa A.";

            // suffix literals
            var n1 = 1f;
            var n2 = 1d;
            var n3 = 1m;
            var n4 = 1u;
            var n5 = 1l;
            var n6 = 1ul;

            // dynamic keyword
            dynamic obj = "object";
            obj = new char[] { 'o', 'b', 'j', 'e', 'c', 't' };
            obj = 2m;
            */

            var id =  2018170387;
            var fname = "Mustafa";
            var lname = "A.";
            var salary = 2000m;
            var gender = 'm';
            var birthDate = new DateTime(2000, 6, 5);

            Console.WriteLine("Employee Info");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Employee id : {id}");
            Console.WriteLine($"Employee name : {fname} {lname}");
            Console.WriteLine($"Employee gender : {gender}");
            Console.WriteLine($"Employee birth date : {birthDate.ToString()}");
            Console.WriteLine($"Employee salary : ${salary}");
        }
    }
}