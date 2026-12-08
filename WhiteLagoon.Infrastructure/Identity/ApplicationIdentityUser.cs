using Microsoft.AspNetCore.Identity;

namespace WhiteLagoon.Infrastructure.Identity;

/// <summary>
/// ASP.NET Core Identity user entity kept in Infrastructure so Domain stays persistence-ignorant.
/// </summary>
public class ApplicationIdentityUser : IdentityUser
{
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
