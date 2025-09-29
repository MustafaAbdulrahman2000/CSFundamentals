namespace Lecture_018;

public class BankTransferPaymentment : IPaymentMethod
{
    public string GetPaymentDetails()
    {
        return $"This is a bank transfer payment service";
    }

    public bool ProcessPayment(decimal amount) => (amount % 2 == 0);

    public bool RefundPayment(decimal amount) => (amount % 2 == 0);
}
