namespace PaymentContext.Domain.Entities;
public class Subscription
{
    public Subscription(DateTime? expireDate)
    {
        CreateDate = DateTime.Now;
        ExpireDate = expireDate;
    }
    public DateTime CreateDate { get; private set; }
    public DateTime? ExpireDate { get; private set; }
    public DateTime? LastUpdateDate { get; private set; }
    public bool IsActive { get; private set; }
    public IReadOnlyList<Payment> Payments { get { return _payments.ToArray(); }}
    private List<Payment> _payments = new();

    public void AddPayment(Payment payment)
    {
        _payments.Add(payment);
    }
    public void ActiveSubscription()
    {
        IsActive = true;
    }
    public void InactiveSubscription()
    {
        IsActive = false;
    }
}
