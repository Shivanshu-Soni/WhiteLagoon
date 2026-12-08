using WhiteLagoon.Application.Common.DTOs;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Domain.Enums;

namespace WhiteLagoon.Application.Services.Interfaces;

public interface IBookingService
{
    Task<ServiceResult<Booking>> CreateBookingAsync(Booking booking, CancellationToken cancellationToken = default);
    Task<Booking?> GetBookingByIdAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetBookingsAsync(
        string? userId = null,
        BookingStatus? status = null,
        CancellationToken cancellationToken = default);
    Task<ServiceResult> MarkPaymentSuccessfulAsync(int bookingId, string sessionId, string paymentIntentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<int>> GetAvailableVillaNumbersForBookingAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<ServiceResult> CheckInAsync(int bookingId, int villaNumber, CancellationToken cancellationToken = default);
    Task<ServiceResult> CompleteBookingAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<ServiceResult> CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default);
}
