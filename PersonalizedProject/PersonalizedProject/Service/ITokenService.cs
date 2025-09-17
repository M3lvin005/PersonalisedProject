using PersonalizedProject.Domain.Entity;

namespace PersonalizedProject.Service
{
    public interface ITokenService
    {
        Task<string> GenerateToken(ApplicationUser token);
        string GenerateRefreshToken();
    }
}
