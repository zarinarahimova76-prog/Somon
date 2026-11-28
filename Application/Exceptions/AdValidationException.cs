namespace Application.Exceptions;

public sealed class AdValidationException : Exception
{
    public AdValidationException(string message) : base(message)
    {
    }
}
