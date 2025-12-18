using PaymentContext.Domain.Enums;
using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Tests.ValueObjects;

[TestClass]
public class DocumentTests
{
    [TestMethod]
    [DataRow("123")]
    [DataRow("45.494.954/0001-36")]
    public void ReturnErrorWhenCNPJIsInvalid(string cnpj)
    {
        Assert.ThrowsException<ArgumentException>(() =>
        {
            var Document = new Document(cnpj, EDocumentType.CNPJ);
        });

        Assert.ThrowsException<ArgumentException>(() =>
        {
            var Document = new Document(cnpj, EDocumentType.CNPJ);
        });
    }

    [TestMethod]
    [DataRow("56546459000140")]
    public void ReturnSuccessWhenCNPJIsValid(string cnpj)
    {
        var Document = new Document(cnpj, EDocumentType.CNPJ);
    }

    [TestMethod]
    [DataRow("123")]
    [DataRow("062.896.870-18")]
    public void ReturnErrorWhenCPFIsInvalid(string cpf)
    {
        Assert.ThrowsException<ArgumentException>(() =>
        {
            var Document = new Document(cpf, EDocumentType.CPF);
        });

        Assert.ThrowsException<ArgumentException>(() =>
        {
            var Document = new Document(cpf, EDocumentType.CPF);
        });
    }

    [TestMethod]
    [DataRow("85945962007")]
    public void ReturnSuccessWhenCPFIsValid(string cpf)
    {
        var Document = new Document(cpf, EDocumentType.CPF);
    }
}
