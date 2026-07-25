using AlertService.Infrastructure.Identity;

namespace AlertService.Api.Security;

public interface IJwtTokenService
{
    Task<string> CreateAsync(ApplicationUser user);
}
