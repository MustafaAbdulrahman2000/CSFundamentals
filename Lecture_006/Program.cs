// Data types and Object type
//Object obj = new object();

/*
short numS = 100;
Int16 numSO = 100;

ushort numUs = 100;
UInt16 numUso = 100;

int num = 200;
Int32 numO = 200;

uint numU = 200;
UInt32 numUo = 200;

long numL = 300;
Int64 numLO = 300;

ulong numUl = 300;
UInt64 numUlo = 300;
*/

// Implicit / Explicit casting
// Implicit 

/*
int number = 10;
long numberLong = number;

// Explicit
short numberShort = (short)number;
System.Console.WriteLine(numberShort);
*/

// Boxing / Unboxing
// Boxing (conversion from value-type to reference-type) Implicit casting

/*
int number = 10;
Object objectVariable = number;
Console.WriteLine(objectVariable);
*/

// Unboxing (conversion from reference-type to value-type) Explicit casting

/*
int numberShort = (int)objectVariable;
System.Console.WriteLine(numberShort);
*/

// Convert class / Parse

/*
int number1 = Convert.ToInt32(text);
int number2 = int.Parse(text);
*/

// TryParse

/*
if(int.TryParse(text, out int number3))
{
    System.Console.WriteLine(number3);
}
else 
{
    System.Console.WriteLine("Invalid parsing from numeric string to number");
}
*/

// BitConverter and value types

/*
string[] numbers = {"198","1a"};

foreach (var number in numbers)
{
    int hexNumber = Convert.ToInt32(number, 16);
    var hexByte = Char.ConvertFromUtf32(hexNumber);
    Console.Write(hexByte + " ");
}
*/