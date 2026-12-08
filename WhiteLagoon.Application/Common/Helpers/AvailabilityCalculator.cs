using System.Linq.Expressions;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Domain.Enums;

namespace WhiteLagoon.Application.Common.Helpers;

/// <summary>
/// Computes available villa rooms across overlapping booking date ranges.
/// </summary>
internal static class AvailabilityCalculator
{
    public static Expression<Func<Booking, bool>> ActiveBookingsFilter
        => b => b.Status == BookingStatus.Approved || b.Status == BookingStatus.CheckedIn;

    public static Expression<Func<Booking, bool>> ActiveVillaBookingsFilter(int villaId)
        => b => b.VillaId == villaId
                && (b.Status == BookingStatus.Approved || b.Status == BookingStatus.CheckedIn);

    public static int GetAvailableRoomsCount(
        int villaId,
        IReadOnlyList<VillaNumber> allVillaNumbers,
        DateOnly checkInDate,
        int nights,
        IReadOnlyList<Booking> activeBookings)
    {
        var roomsInVilla = allVillaNumbers.Count(vn => vn.VillaId == villaId);
        if (roomsInVilla == 0 || nights <= 0)
        {
            return 0;
        }

        var villaBookings = activeBookings
            .Where(b => b.VillaId == villaId
                        && (b.Status == BookingStatus.Approved || b.Status == BookingStatus.CheckedIn))
            .ToList();

        var minAvailable = roomsInVilla;
        for (var day = 0; day < nights; day++)
        {
            var currentNight = checkInDate.AddDays(day);
            var bookedOnNight = villaBookings.Count(b =>
                b.CheckInDate <= currentNight && b.CheckOutDate > currentNight);

            var availableOnNight = Math.Max(0, roomsInVilla - bookedOnNight);
            if (availableOnNight < minAvailable)
            {
                minAvailable = availableOnNight;
            }
        }

        return minAvailable;
    }
}
