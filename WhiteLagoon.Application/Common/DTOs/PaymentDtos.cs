namespace WhiteLagoon.Application.Common.DTOs;

public sealed record PaymentCheckoutResult(bool Success, string? SessionId, string? RedirectUrl, string? ErrorMessage = null);

public sealed record PaymentVerificationResult(bool IsPaid, string? PaymentIntentId, string? ErrorMessage = null);
