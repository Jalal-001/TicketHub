namespace TicketHub.Domain.Entities
{
    public class Reservation : AuditableEntity
    {
        private Reservation()
        {
        }

        internal Reservation(string userId, int seatId, DateTime expiresAt)
        {
            UserId = userId;
            SeatId = seatId;
            ExpiresAt = expiresAt;
            Status = ReservationStatus.Active;
        }

        public string UserId { get; private set; } = null!;
        public int SeatId { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public ReservationStatus Status { get; private set; }

        //Navigation property for Seat
        public Seat Seat { get; private set; } = null!;

    }
    public enum ReservationStatus
    {
        Active,
        Confirmed,
        Expired,
        Cancelled
    }
}
