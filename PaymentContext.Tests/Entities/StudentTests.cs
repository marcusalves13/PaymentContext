using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Enums;
using PaymentContext.Domain.Handlers;
using PaymentContext.Domain.ValueObjects;
using System.Net;

namespace PaymentContext.Tests.Entities;

[TestClass]
public class StudentTests
{
    private readonly Name _name;
    private readonly Document _document;
    private readonly Email _email;
    private readonly Address _address;
    private readonly Student _student;
    public StudentTests()
    {
        _name = new Name("Estudante", "Teste");
        _document = new Document("12345678901", EDocumentType.CPF);
        _email = new Email("estudante.teste@gmail.com");
        _address = new Address("Rua A", "123", "Cidade", "Estado", "12345678");
        _student = new Student(_name, _document, _email, _address);
    }

    [TestMethod]
    public void ReturnErrorWhenHadActiveSubscription()
    {
        var firstSubscription = new Subscription(DateTime.Now.AddMonths(12));
        var creditPayment = new CreditPayment("ESTUDANTE TESTE", "1234567890123456", "123", DateTime.Now, DateTime.Now.AddYears(5), 100, 100, _address, _document, "", _email);
        firstSubscription.AddPayment(creditPayment);
        firstSubscription.ActiveSubscription();
        _student.AddSubscription(firstSubscription);
        var secondSubscription = new Subscription(DateTime.Now.AddMonths(24));
        Assert.ThrowsException<Exception>(() => _student.AddSubscription(secondSubscription));
    }
    [TestMethod]
    public void ReturnSuccessWhenAddSubscription()
    {
        var subscription = new Subscription(DateTime.Now.AddMonths(12));
        var creditPayment = new CreditPayment("ESTUDANTE TESTE", "1234567890123456", "123", DateTime.Now, DateTime.Now.AddYears(5), 100, 100, _address, _document, "", _email);
        subscription.AddPayment(creditPayment);
        subscription.ActiveSubscription();
        _student.AddSubscription(subscription);
        Assert.AreEqual(1, _student.Subscriptions.Count);
    }

}
