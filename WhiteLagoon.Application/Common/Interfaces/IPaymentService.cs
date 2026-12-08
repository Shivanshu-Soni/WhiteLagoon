using WhiteLagoon.Application.Common.DTOs;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Application.Common.Interfaces;

/// <summary>
/// Abstracts payment gateway checkout and verification operations.
/// </summary>
public interface IPaymentService
{
    Task<PaymentCheckoutResult> CreateCheckoutSessionAsync(
        Booking booking,
        string villaName,
        string successUrl,
        string cancelUrl,
        CancellationToken cancellationToken = default);

    Task<PaymentVerificationResult> VerifySessionAsync(
        string sessionId,
        CancellationToken cancellationToken = default);
}
