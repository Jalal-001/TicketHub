namespace TicketHub.Api.Endpoints.Reservations.AddReservation
{
    public record AddReservationResponse
    {
        public int Id { get; init; }
        public int SeatId { get; init; }
        public DateTime ExpiresAt { get; init; }
    }
}
