using PaymentContext.Domain.Enums;
using PaymentContext.Shared.ValueObjects;

namespace PaymentContext.Domain.ValueObjects;

public class Document: ValueObject
{
    public Document(string number, EDocumentType type)
    {
        Number = number;
        Type = type;
        Validate();
    }
    public string Number { get; private set; }
    public EDocumentType Type { get; set; }

    private void Validate() 
    {
        if (Type == EDocumentType.CPF &&  Number.Length != 11 ) 
           throw new ArgumentException("CPF inválido.");

        if (Type == EDocumentType.CNPJ &&  Number.Length != 14)
           throw new ArgumentException("CNPJ inválido.");
    }
}
