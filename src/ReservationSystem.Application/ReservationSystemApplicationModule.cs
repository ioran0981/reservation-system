using Microsoft.Extensions.DependencyInjection;
using ReservationSystem.Application.AppServices.Reservations;
using ReservationSystem.Application.Contracts.AppServices.Reservations;
using ReservationSystem.Domain.Reservations;

namespace ReservationSystem.Application;

public static class ReservationSystemApplicationModule
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services) =>
        services
            .AddScoped<CreateReservationManager>()
            .AddScoped<CreateReservationAppServiceBase, CreateReservationAppService>()
            .AddScoped<CancelReservationAppServiceBase, CancelReservationAppService>()
            .AddScoped<GetResourceAvailabilityAppServiceBase, GetResourceAvailabilityAppService>();
}
