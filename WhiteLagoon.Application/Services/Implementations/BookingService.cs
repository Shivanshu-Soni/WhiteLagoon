using WhiteLagoon.Application.Common.DTOs;
using WhiteLagoon.Application.Common.Helpers;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Application.Services.Interfaces;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Domain.Enums;

namespace WhiteLagoon.Application.Services.Implementations;

public sealed class BookingService(IUnitOfWork unitOfWork) : IBookingService
{
    public async Task<ServiceResult<Booking>> CreateBookingAsync(
        Booking booking,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(booking);

        if (booking.Nights <= 0)
        {
            return ServiceResult<Booking>.Fail("Stay duration must be at least 1 night.");
        }

        var villa = await unitOfWork.Villa.GetAsync(v => v.Id == booking.VillaId, cancellationToken: cancellationToken);
        if (villa is null)
        {
            return ServiceResult<Booking>.Fail("Selected villa does not exist.");
        }

        var villaNumbers = await unitOfWork.VillaNumber.GetAllAsync(
            vn => vn.VillaId == booking.VillaId,
            cancellationToken: cancellationToken);
        var activeBookings = await unitOfWork.Booking.GetAllAsync(
            AvailabilityCalculator.ActiveVillaBookingsFilter(booking.VillaId),
            cancellationToken: cancellationToken);

        var availableRooms = AvailabilityCalculator.GetAvailableRoomsCount(
            booking.VillaId,
            villaNumbers,
            booking.CheckInDate,
            booking.Nights,
            activeBookings);

        if (availableRooms <= 0)
        {
            return ServiceResult<Booking>.Fail("No rooms are available for the selected dates.");
        }

        booking.CheckOutDate = booking.CheckInDate.AddDays(booking.Nights);
        booking.TotalCost = villa.Price * booking.Nights;
        booking.BookingDate = DateTime.UtcNow;
        booking.Status = BookingStatus.Pending;
        booking.IsPaymentSuccessful = false;

        await unitOfWork.Booking.AddAsync(booking, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult<Booking>.Ok(booking);
    }

    public Task<Booking?> GetBookingByIdAsync(int bookingId, CancellationToken cancellationToken = default)
        => unitOfWork.Booking.GetAsync(b => b.Id == bookingId, includeProperties: "Villa", cancellationToken: cancellationToken);

    public async Task<IReadOnlyList<Booking>> GetBookingsAsync(
        string? userId = null,
        BookingStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var bookings = await unitOfWork.Booking.GetAllAsync(
            filter: b => (userId == null || b.UserId == userId) && (status == null || b.Status == status),
            includeProperties: "Villa",
            cancellationToken: cancellationToken);

        return bookings.OrderByDescending(b => b.BookingDate).ToList();
    }

    public async Task<ServiceResult> MarkPaymentSuccessfulAsync(
        int bookingId,
        string sessionId,
        string paymentIntentId,
        CancellationToken cancellationToken = default)
    {
        var booking = await unitOfWork.Booking.GetAsync(
            b => b.Id == bookingId,
            tracked: true,
            cancellationToken: cancellationToken);
        if (booking is null)
        {
            return ServiceResult.Fail("Booking was not found.");
        }

        booking.SessionId = sessionId;
        booking.PaymentIntentId = paymentIntentId;
        booking.IsPaymentSuccessful = true;
        booking.PaymentDate = DateTime.UtcNow;
        booking.Status = BookingStatus.Approved;

        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<IReadOnlyList<int>> GetAvailableVillaNumbersForBookingAsync(
        int bookingId,
        CancellationToken cancellationToken = default)
    {
        var booking = await unitOfWork.Booking.GetAsync(b => b.Id == bookingId, cancellationToken: cancellationToken);
        if (booking is null)
        {
            return [];
        }

        var allVillaNumbers = await unitOfWork.VillaNumber.GetAllAsync(
            vn => vn.VillaId == booking.VillaId,
            cancellationToken: cancellationToken);

        var checkedInNumbers = (await unitOfWork.Booking.GetAllAsync(
            b => b.VillaId == booking.VillaId
                 && b.Status == BookingStatus.CheckedIn
                 && b.CheckInDate < booking.CheckOutDate
                 && b.CheckOutDate > booking.CheckInDate,
            cancellationToken: cancellationToken))
            .Select(b => b.VillaNumber)
            .ToHashSet();

        return allVillaNumbers
            .Select(vn => vn.Villa_Number)
            .Where(num => !checkedInNumbers.Contains(num))
            .OrderBy(num => num)
            .ToList();
    }

    public async Task<ServiceResult> CheckInAsync(
        int bookingId,
        int villaNumber,
        CancellationToken cancellationToken = default)
    {
        var booking = await unitOfWork.Booking.GetAsync(
            b => b.Id == bookingId,
            tracked: true,
            cancellationToken: cancellationToken);
        if (booking is null)
        {
            return ServiceResult.Fail("Booking was not found.");
        }

        if (booking.Status != BookingStatus.Approved)
        {
            return ServiceResult.Fail("Only approved bookings can be checked in.");
        }

        var validRoom = await unitOfWork.VillaNumber.AnyAsync(
            vn => vn.VillaId == booking.VillaId && vn.Villa_Number == villaNumber,
            cancellationToken);
        if (!validRoom)
        {
            return ServiceResult.Fail("Selected villa number does not belong to this villa.");
        }

        booking.VillaNumber = villaNumber;
        booking.Status = BookingStatus.CheckedIn;
        booking.ActualCheckInDate = DateTime.UtcNow;

        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> CompleteBookingAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        var booking = await unitOfWork.Booking.GetAsync(
            b => b.Id == bookingId,
            tracked: true,
            cancellationToken: cancellationToken);
        if (booking is null)
        {
            return ServiceResult.Fail("Booking was not found.");
        }

        if (booking.Status != BookingStatus.CheckedIn)
        {
            return ServiceResult.Fail("Only checked-in bookings can be completed.");
        }

        booking.Status = BookingStatus.Completed;
        booking.ActualCheckOutDate = DateTime.UtcNow;

        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        var booking = await unitOfWork.Booking.GetAsync(
            b => b.Id == bookingId,
            tracked: true,
            cancellationToken: cancellationToken);
        if (booking is null)
        {
            return ServiceResult.Fail("Booking was not found.");
        }

        if (booking.Status is BookingStatus.Completed or BookingStatus.Cancelled or BookingStatus.Refunded)
        {
            return ServiceResult.Fail($"Booking in {booking.Status} state cannot be cancelled.");
        }

        booking.Status = booking.IsPaymentSuccessful ? BookingStatus.Refunded : BookingStatus.Cancelled;
        await unitOfWork.SaveAsync(cancellationToken);
        return ServiceResult.Ok();
    }
}
