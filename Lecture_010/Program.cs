using Lecture_010;

// Scenario before property

/*
Dollar dollar = new(1.99m);
dollar._amount = 2.30m;

System.Console.WriteLine(dollar._amount);
*/

// Scenario with getter and setter

/*
Dollar dollar = new(1.99m);
dollar.SetAmount(-2.34m);

Console.WriteLine(dollar.GetAmount());
*/

// Scenario with property with backing field

/*
Dollar dollar = new(1.99m);
dollar.Amount = -2.56m;

Console.WriteLine(dollar.Amount);
*/

// Scenario with automatic property

/*
Dollar dollar = new(1.99m);
dollar.Amount = -22m;

Console.WriteLine(dollar.Amount);
*/

// Scenario with private set property

/*
Dollar dollar = new(1.99m);
dollar.SetAmount(-22m);

Console.WriteLine(dollar.Amount);
*/

// Scenario with readonly property

/*
Dollar dollar = new(1.99m);

Console.WriteLine(dollar.Amount);
*/
