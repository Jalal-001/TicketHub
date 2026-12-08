namespace TicketHub.Domain.Entities
{
    public class Reservation : AuditableEntity
    {
        private static readonly TimeSpan HoldDuration = TimeSpan.FromMinutes(10);
        private Reservation()
        {
        }

        internal Reservation(string userId, int seatId, DateTime nowUtc)
        {
            UserId = userId;
            SeatId = seatId;
            ExpiresAt = nowUtc.Add(HoldDuration);
            Status = ReservationStatus.Active;
        }

        public string UserId { get; private set; } = null!;
        public int SeatId { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public ReservationStatus Status { get; private set; }

        //Navigation property for Seat
        public Seat Seat { get; private set; } = null!;


        public static Reservation CreateForReservedSeat(string userId, int seatId, DateTime nowUtc)
        {
            return new Reservation(userId, seatId, nowUtc);
        }

    }
    public enum ReservationStatus
    {
        Active,
        Confirmed,
        Expired,
        Cancelled
    }
}
