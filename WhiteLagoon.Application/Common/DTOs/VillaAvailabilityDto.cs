using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Application.Common.DTOs;

/// <summary>
/// Couples a villa with its computed availability for a requested stay.
/// </summary>
public sealed record VillaAvailabilityDto(Villa Villa, int AvailableRooms, bool IsAvailable);

/// <summary>
/// Encapsulates uploaded image content passed from the presentation layer.
/// </summary>
public sealed record ImageUploadDto(Stream Content, string FileName);
