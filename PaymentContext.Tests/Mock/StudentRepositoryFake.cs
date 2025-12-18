using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Repositories;


namespace PaymentContext.Tests.Mock;

public class StudentRepositoryFake : IStudentRepository
{
    public void CreateSubscription(Student student)
    {
        
    }

    public bool DocumentExists(string document)
    {
        if (document == "12345678990")
            return true;
            
        return false;
    }

    public bool EmailExists(string email)
    {
        if (email == "teste@gmail.com")
            return true;    

        return false;
    }
}
