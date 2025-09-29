namespace Lecture_018;

public interface IPaymentMethod
{
    public bool ProcessPayment(decimal amount);
    public bool RefundPayment(decimal amount);
    public string GetPaymentDetails();
}
