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

        public async Task<IResult> Handle(int eventId, int seatId, IReservationService reservationService, CancellationToken cancellationToken, ReservationMode mode = ReservationMode.Optimistic)
        {
            var reservation = mode switch
            {
                ReservationMode.Optimistic => await reservationService.AddAsync(new AddReservationCommand { EventId = eventId, SeatId = seatId }, cancellationToken),
                ReservationMode.Pessimistic => await reservationService.AddWithTransactionAsync(new AddReservationCommand { EventId = eventId, SeatId = seatId }, cancellationToken),
                ReservationMode.Atomic => await reservationService.AddAtomicAsync(new AddReservationCommand { EventId = eventId, SeatId = seatId }, cancellationToken),
                _ => throw new NotImplementedException(),
            };
            return Results.Created($"/reservations/{reservation.Id}", new AddReservationResponse { Id = reservation.Id, SeatId = reservation.SeatId, ExpiresAt = reservation.ExpiresAt });
        }

        public enum ReservationMode
        {
            Atomic,
            Optimistic,
            Pessimistic
        }
    }
}
