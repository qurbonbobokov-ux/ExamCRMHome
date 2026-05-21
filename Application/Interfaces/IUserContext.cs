namespace Application.Interfaces;

public interface IUserContext
{
    int? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}