namespace TicketHub.Application.Reservations.AddReservationWithManySeats
{
    public record AddReservationWithManySeatsCommand
    {
        public int EventId { get; init; }
        public int[] SeatIds { get; init; } = [];
    }
}
