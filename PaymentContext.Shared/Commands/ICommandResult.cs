namespace PaymentContext.Shared.Commands;

public interface ICommandResult
{
    bool Success { get; }
    string Message { get; }
}
