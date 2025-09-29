namespace Lecture_013;

public class Money
{
    private readonly decimal _amount;

    public decimal Amount => _amount;

    public Money(decimal amount)
    {
        _amount = Math.Round(amount,2);
    }


    public static Money operator +(Money money1, Money money2)
    {
        var amount = money1.Amount + money2.Amount;
        return new Money(amount); 
    }

    public static Money operator -(Money money1, Money money2)
    {
        var amount = money1.Amount - money2.Amount;
        return new Money(amount); 
    }

    public static Money operator *(Money money1, Money money2)
    {
        var amount = money1.Amount * money2.Amount;
        return new Money(amount); 
    }

    public static Money operator /(Money money1, Money money2)
    {
        var amount = money1.Amount / money2.Amount;
        return new Money(amount); 
    }

    public static bool operator ==(Money money1, Money money2)
    {
        return money1.Amount == money2.Amount;
    }

    public static bool operator !=(Money money1, Money money2)
    {
       return money1.Amount != money2.Amount;
    }

    public static bool operator >(Money money1, Money money2)
    {
        return money1.Amount > money2.Amount;
    }

    public static bool operator <(Money money1, Money money2)
    {
        return money1.Amount < money2.Amount;
    }

    public static bool operator >=(Money money1, Money money2)
    {
        return money1.Amount >= money2.Amount;
    }

    public static bool operator <=(Money money1, Money money2)
    {
        return money1.Amount <= money2.Amount;
    }

    /*
    public static Money operator ++(Money money)
    {
        var amount = money.Amount;
        return new Money(++amount); 
    }

    public static Money operator --(Money money)
    {
        var amount = money.Amount;
        return new Money(--amount); 
    }
    */

    
    public static Money operator ++(Money money)
    {
        var amount = money.Amount;
        return new Money(amount++); 
    }

    public static Money operator --(Money money)
    {
        var amount = money.Amount;
        return new Money(amount--); 
    }
    
}
