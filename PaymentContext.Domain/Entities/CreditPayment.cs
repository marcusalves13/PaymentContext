
using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Domain.Entities;
public class CreditPayment:Payment
{
    public CreditPayment(string cardHolderName, 
                         string carNumber, 
                         string lastTransactionNumber, 
                         DateTime paidDate, 
                         DateTime expireDate, 
                         decimal total, 
                         decimal totalPaid, 
                         Address address, 
                         Document document, 
                         string payer, 
                         Email email) : 
                    base(paidDate, expireDate, total, totalPaid, address, document, payer, email)
    {
        CardHolderName = cardHolderName;
        CarNumber = carNumber;
        LastTransactionNumber = lastTransactionNumber;
    }

    public string CardHolderName { get; private set; } = null!;
    public string CarNumber { get; private set; } = null!;
    public string LastTransactionNumber { get; private set; } = null!;
}
