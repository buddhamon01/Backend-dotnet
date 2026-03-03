using System.Security.Claims;

namespace YourProjectName.Services
{
    public interface IJwtService
    {
        string GenerateToken(IEnumerable<Claim> claims);
    }
}