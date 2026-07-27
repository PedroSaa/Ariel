using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IJwtProvider
{
    (string accessToken, string refreshToken, DateTime expiresAt) GenerateTokens(SeUsuari usuario, SePersonal personal, bool mfaCompleted = false);
    string GenerateMfaToken(Guid userId);
    Guid? ValidateMfaToken(string mfaToken);
    int RefreshTokenExpirationDays { get; }
}
