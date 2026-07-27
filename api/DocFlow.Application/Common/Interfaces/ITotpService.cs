namespace DocFlow.Application.Common.Interfaces;

public interface ITotpService
{
    string GenerateSecret();
    string GenerateProvisioningUri(string secret, string email);
    bool ValidateCode(string secret, string code);
}
