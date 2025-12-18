using PaymentContext.Domain.ValueObjects;
using PaymentContext.Shared.Entity;

namespace PaymentContext.Domain.Entities;
public class Student : Entity
{
    public Student(Name name, Document document, Email email, Address address)
    {
        Name = name;
        Document = document;
        Email = email;
        Address = address;
        _subscriptions = new List<Subscription>();
    }
    private IList<Subscription> _subscriptions;
    public Name Name { get; private set; }
    public Document Document { get; private set; }
    public Email Email { get; private set; } 
    public Address Address { get; private set; }
    public IReadOnlyList<Subscription> Subscriptions { get { return _subscriptions.ToArray(); } }
    
    public void AddSubscription(Subscription subscription) 
    {

        foreach (var subscriptions in _subscriptions) 
        {
            if (subscriptions.IsActive) 
            {
                throw new Exception("Você já possui uma assinatura ativa.");
            }
        }

        _subscriptions.Add(subscription);
    }
}
