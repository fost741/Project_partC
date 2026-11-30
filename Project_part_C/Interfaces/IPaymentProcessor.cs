using Project_partC.Enums;
namespace Project_partC.Interfaces
{
    public interface IPaymentProcessor
    {
        bool ProcessPayment(PaymentType paymentType, decimal amount);
        void Refund(string transactionId);
    }
}
