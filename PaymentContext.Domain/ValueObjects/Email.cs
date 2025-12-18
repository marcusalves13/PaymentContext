using PaymentContext.Shared.ValueObjects;

namespace PaymentContext.Domain.ValueObjects;

public class Email: ValueObject
{
    public Email(string address)
    {
        Address = address;
        Validate();
    }
    public string Address { get; private set; }

    private void Validate()
    { 
        if (!Address.Contains("@"))
            throw new ArgumentException("E-mail inválido.");
    }
}
