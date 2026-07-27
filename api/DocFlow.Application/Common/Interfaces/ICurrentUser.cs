namespace DocFlow.Application.Common.Interfaces;

public interface ICurrentUser
{
    Guid? UserId { get; }
    string? Email { get; }
    string? Rol { get; }
    bool IsAuthenticated { get; }
    string? IpAddress { get; }
}
