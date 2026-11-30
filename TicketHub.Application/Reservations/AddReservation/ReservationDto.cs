namespace TicketHub.Application.Reservations.AddReservation
{
    public record ReservationDto
    {
        public int Id { get; init; }
        public DateTime ExpiresAt { get; init; }
    }
}
