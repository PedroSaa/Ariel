namespace DocFlow.Application.Common.Exceptions;

public class LoginFailedException : UnauthorizedAccessException
{
    public int IntentosRestantes { get; }

    public LoginFailedException(string message, int intentosRestantes)
        : base(message)
    {
        IntentosRestantes = intentosRestantes;
    }
}
