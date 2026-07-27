namespace DocFlow.Application.Common.Exceptions;

public class MfaRequiredException : Exception
{
    public string MfaToken { get; }

    public MfaRequiredException(string mfaToken)
        : base("Se requiere autenticación multifactor.")
    {
        MfaToken = mfaToken;
    }
}
