using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TicketHub.Application.Events;
using TicketHub.Application.Options;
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

            services.AddOptions<RaceTestOptions>()
                .BindConfiguration(RaceTestOptions.SectionName)
                .Validate(o => o.DelayMs >= 0, "DelayMs must be a non-negative value")
                .ValidateOnStart();

            return services;
        }
    }
}
