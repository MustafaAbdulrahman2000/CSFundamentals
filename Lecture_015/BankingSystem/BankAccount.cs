namespace Lecture_015;

public class BankAccount
{
    public int AccountNumber { get; set; }
    public string? AccountHolderName { get; set; }
    public string? AccountType { get; set; }
    public decimal Balance { get; set; }
    public List<Transaction> Transactions {get; set;} = new();

    public BankAccount(int accountNumber, string? accountHolderName, string? accountType, decimal balance)
    {
        AccountNumber = accountNumber;
        AccountHolderName = accountHolderName;
        AccountType = accountType;
        Balance = balance;
    }

    private bool IsValidAmount1(decimal amount) => amount > 0m;
    private bool IsValidAmount2(decimal amount) => amount < Balance;
    private Transaction CreateTransaction(string transactionType, decimal amount) =>  new (DateTime.Now, transactionType, amount);

    private void LogTransaction(string transactionType, decimal amount)
    {
        var transaction = CreateTransaction(transactionType, amount);
        Transactions.Add(transaction);
    }
    public void Deposit(decimal amount)
    {
        if (IsValidAmount1(amount))
        {
            Balance += amount;
            LogTransaction("Deposit", amount);
        }
    }
    public void Withdraw(decimal amount)
    {
        if (IsValidAmount1(amount) && IsValidAmount2(amount))
        {
            Balance -= amount;
            LogTransaction("Withdraw", amount);
        }
    }
    public void Transfer(decimal amount, BankAccount account)
    {
        if (IsValidAmount1(amount) && IsValidAmount2(amount))
        {
            Balance -= amount;
            account.Deposit(amount);
            LogTransaction("Transfer", amount);
        }
    }

}
