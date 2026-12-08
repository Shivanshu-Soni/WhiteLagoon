using WhiteLagoon.Application.Common.DTOs;

namespace WhiteLagoon.Application.Common.Interfaces;

/// <summary>
/// Abstracts user authentication and profile lookups from Identity implementation details.
/// </summary>
public interface IAuthService
{
    Task<AuthResultDto> LoginAsync(LoginDto request);
    Task<AuthResultDto> RegisterAsync(RegisterDto request);
    Task LogoutAsync();
    Task<UserProfileDto?> GetUserProfileAsync(string userId);
}
