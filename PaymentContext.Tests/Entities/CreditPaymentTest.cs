using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Enums;
using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Tests.Entities;

[TestClass]
public class CreditPaymentTest
{
    private readonly Name _name;
    private readonly Document _document;
    private readonly Email _email;
    private readonly Address _address;
    public CreditPaymentTest()
    {
        _name = new Name("Estudante", "Teste");
        _document = new Document("12345678901", EDocumentType.CPF);
        _email = new Email("estudante.teste@gmail.com");
        _address = new Address("Rua A", "123", "Cidade", "Estado", "12345678");
    }
    [TestMethod]
    public void ReturnSuccessWhenCreateCreditPayment()
    {
        var creditPayment = new CreditPayment("ESTUDANTE TESTE", "1234567890123456", "123", DateTime.Now, DateTime.Now.AddYears(5), 100, 100, _address, _document, "", _email);
    }
    [TestMethod]
    public void ReturnErrorWhenCreateCreditPaymentWithTotalPaidLessThanTotal()
    {
        Assert.ThrowsException<Exception>(() => new CreditPayment("ESTUDANTE TESTE", "1234567890123456", "123", DateTime.Now, DateTime.Now.AddYears(5), 100, 50, _address, _document, "", _email));
    }
    [TestMethod]
    public void ReturnErrorWhenCreateCreditPaymentWithExpireDateLessThanPaidDate()
    {
        Assert.ThrowsException<Exception>(() => new CreditPayment("ESTUDANTE TESTE", "1234567890123456", "123", DateTime.Now, DateTime.Now.AddYears(-1), 100, 50, _address, _document, "", _email));
    }
}
