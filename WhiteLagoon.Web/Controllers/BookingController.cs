using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Application.Services.Interfaces;
using WhiteLagoon.Domain.Constants;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Domain.Enums;
using WhiteLagoon.Web.ViewModels;

namespace WhiteLagoon.Web.Controllers;

[Authorize]
public sealed class BookingController(
    IBookingService bookingService,
    IVillaService villaService,
    IAuthService authService,
    IPaymentService paymentService) : Controller
{
    public async Task<IActionResult> Index(BookingStatus? status, CancellationToken cancellationToken)
    {
        var userId = User.IsInRole(AppRoles.Admin) ? null : GetCurrentUserId();
        var bookings = await bookingService.GetBookingsAsync(userId, status, cancellationToken);
        ViewBag.SelectedStatus = status;
        return View(bookings);
    }

    public async Task<IActionResult> FinalizeBooking(
        int villaId,
        DateOnly checkInDate,
        int nights,
        CancellationToken cancellationToken)
    {
        if (nights < 1)
        {
            nights = 1;
        }

        var villa = await villaService.GetVillaByIdAsync(villaId, cancellationToken);
        if (villa is null)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();
        var profile = await authService.GetUserProfileAsync(userId);

        var model = new FinalizeBookingVM
        {
            VillaId = villa.Id,
            Villa = villa,
            CheckInDate = checkInDate,
            CheckOutDate = checkInDate.AddDays(nights),
            Nights = nights,
            TotalCost = villa.Price * nights,
            Name = profile?.Name ?? string.Empty,
            Email = profile?.Email ?? string.Empty,
            Phone = profile?.PhoneNumber
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FinalizeBooking(FinalizeBookingVM model, CancellationToken cancellationToken)
    {
        var villa = await villaService.GetVillaByIdAsync(model.VillaId, cancellationToken);
        if (villa is null)
        {
            return NotFound();
        }

        model.Villa = villa;
        model.CheckOutDate = model.CheckInDate.AddDays(model.Nights);
        model.TotalCost = villa.Price * model.Nights;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var booking = new Booking
        {
            UserId = GetCurrentUserId(),
            VillaId = model.VillaId,
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone,
            CheckInDate = model.CheckInDate,
            Nights = model.Nights
        };

        var createResult = await bookingService.CreateBookingAsync(booking, cancellationToken);
        if (!createResult.Success || createResult.Data is null)
        {
            TempData["error"] = createResult.ErrorMessage ?? "Could not create booking.";
            return View(model);
        }

        var successUrl = Url.Action(
            nameof(BookingConfirmation),
            "Booking",
            new { bookingId = createResult.Data.Id },
            Request.Scheme)!;
        var cancelUrl = Url.Action(
            nameof(FinalizeBooking),
            "Booking",
            new { villaId = model.VillaId, checkInDate = model.CheckInDate, nights = model.Nights },
            Request.Scheme)!;

        var checkout = await paymentService.CreateCheckoutSessionAsync(
            createResult.Data,
            villa.Name,
            successUrl,
            cancelUrl,
            cancellationToken);

        if (!checkout.Success || string.IsNullOrWhiteSpace(checkout.RedirectUrl))
        {
            TempData["error"] = checkout.ErrorMessage ?? "Payment checkout failed.";
            return View(model);
        }

        return Redirect(checkout.RedirectUrl);
    }

    public async Task<IActionResult> BookingConfirmation(
        int bookingId,
        string? session_id,
        CancellationToken cancellationToken)
    {
        var booking = await bookingService.GetBookingByIdAsync(bookingId, cancellationToken);
        if (booking is null)
        {
            return NotFound();
        }

        if (!User.IsInRole(AppRoles.Admin) && booking.UserId != GetCurrentUserId())
        {
            return Forbid();
        }

        if (!booking.IsPaymentSuccessful && !string.IsNullOrWhiteSpace(session_id))
        {
            var verification = await paymentService.VerifySessionAsync(session_id, cancellationToken);
            if (verification.IsPaid && !string.IsNullOrWhiteSpace(verification.PaymentIntentId))
            {
                await bookingService.MarkPaymentSuccessfulAsync(
                    bookingId,
                    session_id,
                    verification.PaymentIntentId,
                    cancellationToken);
                booking = await bookingService.GetBookingByIdAsync(bookingId, cancellationToken);
            }
        }

        return View(booking);
    }

    public async Task<IActionResult> BookingDetails(int bookingId, CancellationToken cancellationToken)
    {
        var booking = await bookingService.GetBookingByIdAsync(bookingId, cancellationToken);
        if (booking is null)
        {
            return NotFound();
        }

        if (!User.IsInRole(AppRoles.Admin) && booking.UserId != GetCurrentUserId())
        {
            return Forbid();
        }

        var availableRooms = User.IsInRole(AppRoles.Admin) && booking.Status == BookingStatus.Approved
            ? await bookingService.GetAvailableVillaNumbersForBookingAsync(bookingId, cancellationToken)
            : [];

        return View(new BookingDetailsVM
        {
            Booking = booking,
            AvailableVillaNumbers = availableRooms,
            SelectedVillaNumber = availableRooms.FirstOrDefault()
        });
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(int bookingId, int selectedVillaNumber, CancellationToken cancellationToken)
    {
        var result = await bookingService.CheckInAsync(bookingId, selectedVillaNumber, cancellationToken);
        TempData[result.Success ? "success" : "error"] = result.Success
            ? "Guest checked in successfully."
            : (result.ErrorMessage ?? "Check-in failed.");

        return RedirectToAction(nameof(BookingDetails), new { bookingId });
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut(int bookingId, CancellationToken cancellationToken)
    {
        var result = await bookingService.CompleteBookingAsync(bookingId, cancellationToken);
        TempData[result.Success ? "success" : "error"] = result.Success
            ? "Booking marked as completed."
            : (result.ErrorMessage ?? "Check-out failed.");

        return RedirectToAction(nameof(BookingDetails), new { bookingId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelBooking(int bookingId, CancellationToken cancellationToken)
    {
        var booking = await bookingService.GetBookingByIdAsync(bookingId, cancellationToken);
        if (booking is null)
        {
            return NotFound();
        }

        if (!User.IsInRole(AppRoles.Admin) && booking.UserId != GetCurrentUserId())
        {
            return Forbid();
        }

        if (!User.IsInRole(AppRoles.Admin) && booking.Status == BookingStatus.CheckedIn)
        {
            TempData["error"] = "Checked-in bookings can only be cancelled by an administrator.";
            return RedirectToAction(nameof(BookingDetails), new { bookingId });
        }

        var result = await bookingService.CancelBookingAsync(bookingId, cancellationToken);
        TempData[result.Success ? "success" : "error"] = result.Success
            ? "Booking cancelled."
            : (result.ErrorMessage ?? "Cancellation failed.");

        return RedirectToAction(nameof(BookingDetails), new { bookingId });
    }

    private string GetCurrentUserId()
        => User.FindFirstValue(ClaimTypes.NameIdentifier)
           ?? throw new InvalidOperationException("Authenticated user ID claim missing.");
}
