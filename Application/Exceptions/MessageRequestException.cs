namespace Application.Exceptions;

public sealed class MessageRequestException : Exception
{
    public bool IsNotFound { get; }

    public MessageRequestException(string message, bool isNotFound = false)
        : base(message)
    {
        IsNotFound = isNotFound;
    }
}
