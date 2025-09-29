namespace Lecture_015;

public readonly struct Transaction
{
    public readonly DateTime TransactionDate { get; }
    public readonly string TransactionType { get;}
    public readonly decimal Amount { get;}

    public Transaction(DateTime transactionDate, string transactionType, decimal amount)
    {
        TransactionDate = transactionDate;
        TransactionType = transactionType;
        Amount = amount;
    }
}
