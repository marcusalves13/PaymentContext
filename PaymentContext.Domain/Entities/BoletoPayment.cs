
using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Domain.Entities;
public class BoletoPayment : Payment
{
    public BoletoPayment(string barcode,
                         string boletoNumber,
                         DateTime paidDate,
                         DateTime expireDate,
                         decimal total,
                         decimal totalPaid,
                         Address address,
                         Document document,
                         string payer,
                         Email email) :
           base(paidDate,
                expireDate,
                total,
                totalPaid,
                address,
                document,
                payer,
                email)
    {
        BarCode = barcode;
        BoletoNumber = boletoNumber;
    }

    public string BarCode { get; private set; } = null!;
    public string BoletoNumber { get; private set; } = null!;
}
