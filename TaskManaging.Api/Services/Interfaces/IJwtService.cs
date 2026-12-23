using TaskManaging.Api.Identity;

namespace TaskManaging.Api.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(ApplicationUser user);
    }
}
