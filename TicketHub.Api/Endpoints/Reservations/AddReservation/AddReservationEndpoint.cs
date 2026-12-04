using TicketHub.Application.Reservations;
using TicketHub.Application.Reservations.AddReservation;

namespace TicketHub.Api.Endpoints.Reservations.AddReservation
{
    public class AddReservationEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/events/{eventId:int}/seats/{seatId:int}/reservations", Handle)
                .WithTags("Reservations");
        }

        public async Task<IResult> Handle(int eventId, int seatId, IReservationService reservationService, CancellationToken cancellationToken)
        {
            var reservation = await reservationService.AddWithTransactionAsync(new AddReservationCommand { EventId = eventId, SeatId = seatId }, cancellationToken);
            return Results.Created($"/reservations/{reservation.Id}", new AddReservationResponse { Id = reservation.Id, ExpiresAt = reservation.ExpiresAt });
        }
    }
}
