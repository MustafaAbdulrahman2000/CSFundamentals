namespace Lecture_010;

public class Dollar
{
    public decimal Amount { get; }

    public Dollar(decimal amount)
    {
        Amount = ProcessAmount(amount);
    }

    private static decimal ProcessAmount(decimal amount)
    {
        if (amount <= 0)
            return 0m;
        
        return amount;
    }
}
