using Lecture_015;

List<BankAccount> accounts = new()
{
    new (101, "Mustafa Ahmad Abdulrahman", "Saving", 100_000m),
    new (102, "Gamal Samy", "Checking", 200_000m),
    new (103, "Amr Abdulkhalek", "Saving", 1_000_000m)
};

accounts[0].Withdraw(1000m);
accounts[0].Withdraw(2000m);

accounts[1].Deposit(5000m);
accounts[1].Transfer(3000m, accounts[0]);

accounts[2].Withdraw(2_000_000m);
accounts[2].Withdraw(300_000m);

foreach (var acc in accounts)
{
    Console.WriteLine("========================================================================");
    Console.WriteLine($"Account {acc.AccountNumber} for the client {acc.AccountHolderName} with current Balance {acc.Balance}");
    Console.WriteLine("========================================================================");
    
    foreach (var transaction in acc.Transactions)
    {
        Console.Write($"\t[ Transaction Date : {transaction.TransactionDate} - ");
        Console.Write($"Transaction Type : {transaction.TransactionType} - ");
        Console.WriteLine($"Transaction Amount : ${transaction.Amount} ]. ");
    }

    Console.WriteLine("");
}