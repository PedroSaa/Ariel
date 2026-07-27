namespace DocFlow.Domain.Interfaces;

public interface IOnlyOfficeJwtService
{
    string CreateToken(Dictionary<string, object> payload);
    bool ValidateToken(string token);
}
