using Microsoft.Extensions.DependencyInjection;
using WhiteLagoon.Application.Services.Implementations;
using WhiteLagoon.Application.Services.Interfaces;

namespace WhiteLagoon.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IVillaService, VillaService>();
        services.AddScoped<IVillaNumberService, VillaNumberService>();
        services.AddScoped<IAmenityService, AmenityService>();
        services.AddScoped<IBookingService, BookingService>();
        return services;
    }
}
