using Lecture_018;

IPaymentMethod paymentMethod_001 = new CreditCardPayment();
IPaymentMethod paymentMethod_002 = new PayPalPaymentment();
IPaymentMethod paymentMethod_003 = new BankTransferPaymentment();

System.Console.WriteLine("=========================================");

System.Console.WriteLine(paymentMethod_001.GetPaymentDetails());
System.Console.WriteLine(paymentMethod_002.GetPaymentDetails());
System.Console.WriteLine(paymentMethod_003.GetPaymentDetails());

System.Console.WriteLine("=========================================");
