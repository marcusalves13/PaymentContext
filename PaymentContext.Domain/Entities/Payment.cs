using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Domain.Entities;
public abstract class Payment
{
    protected Payment(DateTime paidDate, DateTime expireDate, decimal total, decimal totalPaid, Address address, Document document, string payer, Email email)
    {
        PaidDate = paidDate;
        ExpireDate = expireDate;
        Total = total;
        TotalPaid = totalPaid;
        Address = address;
        Document = document;
        Payer = payer;
        Email = email;

        Validate();
    }

    public string Number { get; private set; } = Guid.NewGuid().ToString();
    public DateTime PaidDate { get; private set; }
    public DateTime ExpireDate { get; private set; }
    public decimal Total { get; private set; }
    public decimal TotalPaid { get; private set; }
    public Address Address { get; private set; } 
    public Document Document { get; private set; }
    public string Payer { get; private set; } 
    public Email Email { get; private set; } 

    private void Validate() 
    {
        if (TotalPaid < Total)
            throw new Exception("Pagamento e menor que o total a ser pago.");

        if (ExpireDate < PaidDate)
            throw new Exception("Data de expiração deve ser maior que a data de pagamento.");
    }
}
