using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Tests.ValueObjects;

[TestClass]
public class NameTests
{
    [TestMethod]
    [DataRow("", "Silva")]
    [DataRow("João", "")]
    public void ReturnErrorWhenFirstNameOrLastNameIsEmpty(string firstName, string lastName)
    {
        Assert.ThrowsException<ArgumentException>(() =>
        {
            var name = new Name(firstName, lastName);
        });
    }

    [TestMethod]
    [DataRow("J", "Silva")]
    [DataRow("João", "S")]
    public void ReturnErrorWhenFirstNameOrLastNameIsInvalid(string firstName, string lastName)
    {
        Assert.ThrowsException<ArgumentException>(() =>
        {
            var name = new Name(firstName, lastName);
        });
    }

    [TestMethod]
    [DataRow("João", "Silva")]
    public void ReturnSuccessWhenNameIsValid(string firstName, string lastName)
    {
        var name = new Name(firstName, lastName);
    }
}
