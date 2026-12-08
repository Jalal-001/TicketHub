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

        public async Task<IResult> Handle(int eventId, int seatId, string mode, IReservationService reservationService, CancellationToken cancellationToken)
        {
            var reservation = mode switch
            {
                "atomic" => await reservationService.AddAtomicAsync(new AddReservationCommand { EventId = eventId, SeatId = seatId }, cancellationToken),
                "optimistic" => await reservationService.AddAsync(new AddReservationCommand { EventId = eventId, SeatId = seatId }, cancellationToken),
                "pessimistic" => await reservationService.AddWithTransactionAsync(new AddReservationCommand { EventId = eventId, SeatId = seatId }, cancellationToken),
                _ => throw new NotImplementedException(),
            };
            return Results.Created($"/reservations/{reservation.Id}", new AddReservationResponse { Id = reservation.Id, ExpiresAt = reservation.ExpiresAt });
        }
    }
}
