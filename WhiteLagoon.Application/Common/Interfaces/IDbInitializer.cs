namespace WhiteLagoon.Application.Common.Interfaces;

/// <summary>
/// Applies migrations and seeds initial roles, users, and catalog data on startup.
/// </summary>
public interface IDbInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
