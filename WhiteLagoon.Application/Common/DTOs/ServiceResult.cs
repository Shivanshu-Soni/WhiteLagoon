namespace WhiteLagoon.Application.Common.DTOs;

/// <summary>
/// Represents the outcome of an application service operation.
/// </summary>
public sealed record ServiceResult(bool Success, string? ErrorMessage = null)
{
    public static ServiceResult Ok() => new(true);
    public static ServiceResult Fail(string message) => new(false, message);
}

/// <summary>
/// Represents the outcome of an application service operation with a payload.
/// </summary>
public sealed record ServiceResult<T>(bool Success, T? Data = default, string? ErrorMessage = null)
{
    public static ServiceResult<T> Ok(T data) => new(true, data);
    public static ServiceResult<T> Fail(string message) => new(false, default, message);
}
