using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Tests.ValueObjects;

[TestClass]
public class EmailTests
{
    [TestMethod]
    public void ReturnErrorWhenEmailIsInvalid()
    {
        Assert.ThrowsException<ArgumentException>(() =>
        {
            var email = new Email("invalid-email");
        });
    }
    [TestMethod]
    public void ReturnSuccessWhenEmailIsValid()
    {
        var email = new Email("teste@gmail.com");
    }
}