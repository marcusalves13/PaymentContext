using PaymentContext.Domain.Commands;
using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Enums;
using PaymentContext.Domain.Repositories;
using PaymentContext.Domain.ValueObjects;
using PaymentContext.Shared.Commands;
using PaymentContext.Shared.Handlers;

namespace PaymentContext.Domain.Handlers;

public class SubscriptionHandler : IHandler<CreateBoletoSubscriptionCommand>
{
    private readonly IStudentRepository _repository;
    public SubscriptionHandler(IStudentRepository repository)
    {
        _repository = repository; 
    }
    public ICommandResult Handle(CreateBoletoSubscriptionCommand command)
    {
        try 
        {
            command.Validate();

            var name = new Name(command.FirstName, command.LastName);
            var document = new Document(command.NumberDocument, EDocumentType.CPF);
            var email = new Email(command.Email);
            var address = new Address(command.Street, command.AddressNumber, command.City, command.State, command.PostalCode);
            var student = new Student(name, document, email, address);

            var subscription = new Subscription(command.ExpireDate);

            var payment = new BoletoPayment(command.BarCode, 
                                            command.BoletoNumber, 
                                            command.PaidDate, 
                                            command.ExpireDate, 
                                            command.Total, 
                                            command.TotalPaid, 
                                            address, 
                                            document, 
                                            command.Payer, 
                                            email);
            subscription.AddPayment(payment);
            student.AddSubscription(subscription);

             if (_repository.DocumentExists(student.Document.Number))
                 return new CommandResult(false, "Documento já cadastrado");

            if (_repository.EmailExists(student.Email.Address))
                return new CommandResult(false, "E-mail já cadastrado");

            _repository.CreateSubscription(student);

            return new CommandResult(true, "Assinatura criada com sucesso");
        }
        catch (Exception ex)
        {
            return new CommandResult(false, ex.Message);
        } 
    }
}
