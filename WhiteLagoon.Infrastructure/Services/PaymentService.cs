using WhiteLagoon.Application.Common.DTOs;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Infrastructure.Services;

/// <summary>
/// Local payment gateway implementation simulating checkout sessions.
/// Replace or configure with Stripe SDK when live payment keys are supplied.
/// </summary>
public sealed class PaymentService : IPaymentService
{
    private const string SessionPrefix = "wl_session_";

    public Task<PaymentCheckoutResult> CreateCheckoutSessionAsync(
        Booking booking,
        string villaName,
        string successUrl,
        string cancelUrl,
        CancellationToken cancellationToken = default)
    {
        var sessionId = $"{SessionPrefix}{Guid.NewGuid():N}";
        var separator = successUrl.Contains('?') ? '&' : '?';
        var redirectUrl = $"{successUrl}{separator}session_id={Uri.EscapeDataString(sessionId)}";

        return Task.FromResult(new PaymentCheckoutResult(true, sessionId, redirectUrl));
    }

    public Task<PaymentVerificationResult> VerifySessionAsync(
        string sessionId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sessionId) || !sessionId.StartsWith(SessionPrefix, StringComparison.Ordinal))
        {
            return Task.FromResult(new PaymentVerificationResult(false, null, "Invalid payment session."));
        }

        var paymentIntentId = $"pi_{Guid.NewGuid():N}";
        return Task.FromResult(new PaymentVerificationResult(true, paymentIntentId));
    }
}
