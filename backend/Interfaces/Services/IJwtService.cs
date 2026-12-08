namespace Claritycodex.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateToken(int userid, string email, string fullname, string role, int tokenVersion);
    }
}
