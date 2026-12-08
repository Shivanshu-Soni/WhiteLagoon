using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Domain.Constants;
using WhiteLagoon.Infrastructure.Identity;

namespace WhiteLagoon.Infrastructure.Data;

public sealed class DbInitializer(
    ApplicationDbContext dbContext,
    UserManager<ApplicationIdentityUser> userManager,
    RoleManager<IdentityRole> roleManager) : IDbInitializer
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if ((await dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).Any())
        {
            await dbContext.Database.MigrateAsync(cancellationToken);
        }

        if (!await roleManager.RoleExistsAsync(AppRoles.Admin))
        {
            await roleManager.CreateAsync(new IdentityRole(AppRoles.Admin));
        }

        if (!await roleManager.RoleExistsAsync(AppRoles.Customer))
        {
            await roleManager.CreateAsync(new IdentityRole(AppRoles.Customer));
        }

        await EnsureUserAsync("admin@whitelagoon.com", "Admin User", "Admin@123", AppRoles.Admin);
        await EnsureUserAsync("guest@whitelagoon.com", "Guest Traveler", "Guest@123", AppRoles.Customer);
    }

    private async Task EnsureUserAsync(string email, string name, string password, string role)
    {
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var user = new ApplicationIdentityUser
        {
            UserName = email,
            Email = email,
            NormalizedUserName = email.ToUpperInvariant(),
            NormalizedEmail = email.ToUpperInvariant(),
            Name = name,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
