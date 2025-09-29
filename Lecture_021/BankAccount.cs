namespace Lecture_021;

public class BankAccount
{
    public string AccountHolderName { get; set; }
    public string AccountNumber { get; set; }
    public decimal Balance { get; set; }

    public BankAccount()
    {}

    public BankAccount(string accountHolderName, string accountNumber, decimal balance=0m)
    {
        try
        {
            if (!string.IsNullOrEmpty(accountHolderName) && !string.IsNullOrEmpty(accountNumber))
            {
                AccountHolderName = accountHolderName;
                AccountNumber = accountNumber;
            }
            else
            {
                throw new ArgumentNullException("Error: Please enter account information.");
            }
        }
        catch (ArgumentNullException ex)
        {
            System.Console.WriteLine(ex.Message);
        }   
        finally 
        {
            Balance = balance;
        }     
    }

    public void Withdraw(decimal amount)
    {
        try
        {
            if (amount > Balance)
                throw new InsufficientFundsException($"Error: Insufficient funds. Current balance : {Balance}");
        
            Balance -= amount;
        }
        catch(InsufficientFundsException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }

    public void Deposite(decimal amount)
    {
        try
        {
            if (amount < 0)
                throw new InvalidOperationException("Error: You can't deposite negative amount.");
            
            Balance += amount;
        }
        catch(InvalidOperationException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }

    public decimal GetBalance() => Balance;
}
