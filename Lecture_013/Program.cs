using Lecture_013;

// Scenario before operator overloading

/*
Money money1 = new(10m);
Money money2 = new(20m);

Console.WriteLine($"Money 1 : ${money1.Amount}");
Console.WriteLine($"Money 2 : ${money2.Amount}");

Money money3 = money1 + money2;
*/

// Arithmetic operator overloading

/*
Money money1 = new(10m);
Money money2 = new(20m);

Money money3 = money1 + money2;
Money money4 = money2 - money1;
Money money5 = money1 * money2;
Money money6 = money2 / money1;

Console.WriteLine($"1. Money #1 : ${money1.Amount}.");
Console.WriteLine($"2. Money #2 : ${money2.Amount}.");
Console.WriteLine($"3. Money #3 : ${money3.Amount}.");

Console.WriteLine($"4. Money #4 : ${money4.Amount}.");
Console.WriteLine($"5. Money #5 : ${money5.Amount}.");
Console.WriteLine($"6. Money #6 : ${money6.Amount}.");
*/

// Logical operator overloading

/*
Money money1 = new (10m);
Money money2 = new (20m);
Money money3 = new (10m);

var result1 = money1 != money2;
var result2 = money1 != money3;

Console.WriteLine(result1);
Console.WriteLine(result2);
*/

// Comparison operator overloading

/*
Money money1 = new (10m);
Money money2 = new (20m);

var result1 = money1 > money2;
var result2 = money1 >= money2;
var result3 = money1 < money2;
var result4 = money1 <= money2;

Console.WriteLine(result1);
Console.WriteLine(result2);
Console.WriteLine(result3);
Console.WriteLine(result4);
*/

// Unary operator overloading

/*
Money money1 = new (10m);

Console.WriteLine((money1++).Amount);
System.Console.WriteLine(money1.Amount);
Console.WriteLine((money1--).Amount);
*/