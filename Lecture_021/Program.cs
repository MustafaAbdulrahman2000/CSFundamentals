using Lecture_021;

System.Console.WriteLine("Welcome to the Simple Bank App");
System.Console.WriteLine("Enter account holder name: ");
var holder = Console.ReadLine();

System.Console.WriteLine("Enter account number: ");
var number = Console.ReadLine();


var account = new BankAccount(holder, number);

System.Console.WriteLine("How much would you like to deposit?");
var amount = Convert.ToDecimal(Console.ReadLine());

account.Deposite(amount);

System.Console.WriteLine("How much would you like to withdraw?");
amount = Convert.ToDecimal(Console.ReadLine());

account.Withdraw(amount);

System.Console.WriteLine($"Current balance: {account.GetBalance()}");


