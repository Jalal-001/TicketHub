using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TicketHub.Application.Events;
using TicketHub.Application.Reservations;

namespace TicketHub.Application
{
    public static class Application
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddSingleton(TimeProvider.System);

            // Add application services
            services.AddScoped<IEventService, EventService>();
            services.AddScoped<IReservationService, ReservationService>();

            services.AddValidatorsFromAssembly(typeof(Application).Assembly);


            return services;
        }
    }
}
