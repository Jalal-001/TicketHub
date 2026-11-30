namespace TicketHub.Application.Reservations.AddReservation
{
    public record AddReservationCommand
    {
        public int EventId { get; init; }
        public int SeatId { get; init; }
    }
}
