namespace WhiteLagoon.Domain.Enums;

/// <summary>
/// Lifecycle states for a villa booking.
/// </summary>
public enum BookingStatus
{
    Pending,
    Approved,
    CheckedIn,
    Completed,
    Cancelled,
    Refunded
}
