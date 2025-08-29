using System.Security.Claims;

public interface ITokenService
{
    string GenerateToken(string userId, string email, string role);
}
