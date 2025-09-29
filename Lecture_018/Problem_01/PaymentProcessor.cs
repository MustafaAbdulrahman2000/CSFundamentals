namespace Lecture_018;

public class PaymentProcessor
{
    private readonly IPaymentMethod _paymentMethod;

    public PaymentProcessor(IPaymentMethod paymentMethod)
    {
        _paymentMethod = paymentMethod;
    }

    public string GetPaymentDetails() => _paymentMethod.GetPaymentDetails();

    public bool ProcessPayment(decimal amount) => _paymentMethod.ProcessPayment(amount);

    public bool RefundPayment(decimal amount) => _paymentMethod.RefundPayment(amount);
}
