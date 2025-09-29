namespace Lecture_018;

public class CreditCardPayment : IPaymentMethod
{
    public string GetPaymentDetails()
    {
        return $"This is a credit card payment service";
    }

    public bool ProcessPayment(decimal amount) => (amount % 2 == 0);

    public bool RefundPayment(decimal amount) => (amount % 2 == 0);
}
