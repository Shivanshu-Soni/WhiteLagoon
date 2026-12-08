namespace WhiteLagoon.Application.Common.DTOs;

public sealed record LoginDto(string Email, string Password, bool RememberMe);

public sealed record RegisterDto(string Name, string Email, string? PhoneNumber, string Password, string? Role = null);

public sealed record AuthResultDto(bool Succeeded, IReadOnlyList<string> Errors)
{
    public static AuthResultDto Ok() => new(true, []);
    public static AuthResultDto Fail(params string[] errors) => new(false, errors);
}

public sealed record UserProfileDto(string Id, string Name, string Email, string? PhoneNumber);
