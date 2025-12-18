using PaymentContext.Shared.ValueObjects;
using System.Net;

namespace PaymentContext.Domain.ValueObjects;

public class Name: ValueObject
{
    public Name(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
        Validate();
    }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    private void Validate()
    {

        if (string.IsNullOrWhiteSpace(FirstName))
            throw new ArgumentException("Primeiro nome é obrigatorio.");

        if (string.IsNullOrWhiteSpace(LastName))
            throw new ArgumentException("Sobrenome é obrigatorio.");

        if (FirstName.Trim().Length < 2)
            throw new ArgumentException("Primeiro nome inválido.");

        if (LastName.Trim().Length < 2)
            throw new ArgumentException("Sobrenome inválido.");
    }
}
