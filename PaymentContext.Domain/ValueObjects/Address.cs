namespace PaymentContext.Domain.ValueObjects;

public class Address
{
    public Address(string street, string number, string city, string state, string postalCode)
    {
        Street = street;
        Number = number;
        City = city;
        State = state;
        PostalCode = postalCode;
        Validate();
    }
    public string Street { get; private set; }
    public string Number { get; private set; }
    public string City { get; private set; }
    public string State { get; private set; }
    public string PostalCode { get; private set; }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Street))
            throw new ArgumentException("Rua é obrigatorio.");

        if (string.IsNullOrEmpty(Number))
            throw new ArgumentException("Número é obrigatorio.");

        if (string.IsNullOrEmpty(City))
            throw new ArgumentException("Cidade é obrigatorio.");

        if (string.IsNullOrEmpty(State))
            throw new ArgumentException("Estado é obrigatorio.");

        if (string.IsNullOrEmpty(PostalCode))
            throw new ArgumentException("CEP é obrigatorio.");
    }
}
