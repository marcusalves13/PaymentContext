using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Tests.ValueObjects;

[TestClass]
public class AddressTests
{
    [TestMethod]
    public void ReturnsErrorWhenStreetIsEmpty()
    {
        var exception = Assert.ThrowsException<ArgumentException>(() =>
            new Address(
                "",
                "123",
                "City",
                "State",
                "12345-678"
            )
        );
        Assert.AreEqual("Rua é obrigatorio.", exception.Message);
    }
    [TestMethod]
    public void ReturnsErrorWhenCityIsEmpty() {
        var exception = Assert.ThrowsException<ArgumentException>(() =>
            new Address(
                "Street",
                "123",
                "",
                "State",
                "12345-678"
            )
        );
        Assert.AreEqual("Cidade é obrigatorio.", exception.Message);
    }
    [TestMethod]    
    public void ReturnsErrorWhenCountryIsEmpty() {
        var exception = Assert.ThrowsException<ArgumentException>(() =>
            new Address(
                "Street",
                "123",
                "City",
                "",
                "12345-678"
            )
        );
        Assert.AreEqual("Estado é obrigatorio.", exception.Message);
    }

    [TestMethod]
    public void ReturnsErrorWhenPostalCodeIsEmpty() {
        var exception = Assert.ThrowsException<ArgumentException>(() =>
            new Address(
                "Street",
                "123",
                "City",
                "State",
                ""
            )
        );
        Assert.AreEqual("CEP é obrigatorio.", exception.Message);
    }
    [TestMethod]
    public void ReturnsErrorWhenNumberIsEmpty() {
        var exception = Assert.ThrowsException<ArgumentException>(() =>
            new Address(
                "Street",
                "",
                "City",
                "State",
                "12345-678"
            )
        );
        Assert.AreEqual("Número é obrigatorio.", exception.Message);
    }

    [TestMethod]
    public void CreateAddressWhenAllParametersAreValid() {
        var address = new Address(
            "Street",
            "123",
            "City",
            "State",
            "12345-678"
        );
        Assert.AreEqual("Street", address.Street);
        Assert.AreEqual("123", address.Number);
        Assert.AreEqual("City",  address.City);
        Assert.AreEqual("State", address.State);
        Assert.AreEqual("12345-678", address.PostalCode);
    }
}
