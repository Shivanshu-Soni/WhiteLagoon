using WhiteLagoon.Domain.Enums;

namespace WhiteLagoon.Domain.Entities;

/// <summary>
/// Represents a guest reservation for a villa.
/// </summary>
public class Booking
{
    public int Id { get; set; }
    public required string UserId { get; set; }
    public int VillaId { get; set; }
    public Villa? Villa { get; set; }

    public required string Name { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }

    public double TotalCost { get; set; }
    public int Nights { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public DateTime BookingDate { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }

    public bool IsPaymentSuccessful { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? SessionId { get; set; }
    public string? PaymentIntentId { get; set; }

    public DateTime? ActualCheckInDate { get; set; }
    public DateTime? ActualCheckOutDate { get; set; }
    public int VillaNumber { get; set; }
}
