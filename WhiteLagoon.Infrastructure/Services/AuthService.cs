using Microsoft.AspNetCore.Identity;
using WhiteLagoon.Application.Common.DTOs;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Domain.Constants;
using WhiteLagoon.Infrastructure.Identity;

namespace WhiteLagoon.Infrastructure.Services;

public sealed class AuthService(
    UserManager<ApplicationIdentityUser> userManager,
    SignInManager<ApplicationIdentityUser> signInManager,
    RoleManager<IdentityRole> roleManager) : IAuthService
{
    public async Task<AuthResultDto> LoginAsync(LoginDto request)
    {
        var result = await signInManager.PasswordSignInAsync(
            request.Email,
            request.Password,
            request.RememberMe,
            lockoutOnFailure: false);

        return result.Succeeded
            ? AuthResultDto.Ok()
            : AuthResultDto.Fail("Invalid email or password.");
    }

    public async Task<AuthResultDto> RegisterAsync(RegisterDto request)
    {
        var user = new ApplicationIdentityUser
        {
            Name = request.Name,
            Email = request.Email,
            UserName = request.Email,
            NormalizedEmail = request.Email.ToUpperInvariant(),
            PhoneNumber = request.PhoneNumber,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return AuthResultDto.Fail(createResult.Errors.Select(e => e.Description).ToArray());
        }

        var role = string.IsNullOrWhiteSpace(request.Role) ? AppRoles.Customer : request.Role;
        if (!await roleManager.RoleExistsAsync(role))
        {
            role = AppRoles.Customer;
        }

        await userManager.AddToRoleAsync(user, role);
        await signInManager.SignInAsync(user, isPersistent: false);
        return AuthResultDto.Ok();
    }

    public Task LogoutAsync() => signInManager.SignOutAsync();

    public async Task<UserProfileDto?> GetUserProfileAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user is null
            ? null
            : new UserProfileDto(user.Id, user.Name, user.Email ?? string.Empty, user.PhoneNumber);
    }
}
