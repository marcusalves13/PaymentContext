using PaymentContext.Shared.Commands;

namespace PaymentContext.Domain.Commands;

public class CommandResult : ICommandResult
{
    public CommandResult(bool success, string message)
    {
        Success = success;
        Message = message; 
    }

    public string Message { get; }
    public bool Success { get;}
}
