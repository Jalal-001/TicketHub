namespace TicketHub.Api.Endpoints.Reservations.AddReservationWithManySeats
{
    public record AddReservationWithManySeatsRequest
    {
        public int[] SeatIds { get; init; } = [];
    }
}
