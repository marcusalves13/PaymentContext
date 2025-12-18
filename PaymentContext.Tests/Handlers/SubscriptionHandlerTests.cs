using PaymentContext.Domain.Commands;
using PaymentContext.Domain.Enums;
using PaymentContext.Domain.Handlers;
using PaymentContext.Tests.Mock;

namespace PaymentContext.Tests.Handlers;

[TestClass]
public class SubscriptionHandlerTests
{
    [TestMethod]
    public void ReturnErrorWhenDocumentExists()
    {
        var handler = new SubscriptionHandler(new StudentRepositoryFake());
        var command = new CreateBoletoSubscriptionCommand()
        {
            PaidDate = DateTime.Now,
            ExpireDate = DateTime.Now.AddDays(5),
            Total = 250.75m,
            TotalPaid = 250.75m,
            Payer = "Banco do Brasil",
            BarCode = "00190500954014481606906809350314337370000025075",
            BoletoNumber = "23793.38127 60008.765432 14000.123456 1 98765432100000",
            NumberDocument = "12345678990",
            TypeDocument = EDocumentType.CPF,
            FirstName = "Marcus",
            LastName = "Alves",
            Email = "marcus.alves@teste.com",
            Street = "Rua das Flores",
            AddressNumber = "123",
            City = "São Paulo",
            State = "SP",
            PostalCode = "01010-000"
        };
        var result = handler.Handle(command);
        Assert.AreEqual(false, result.Success); 
        Assert.AreEqual("Documento já cadastrado", result.Message);
    }
}
