using TicketHub.Domain.Exceptions;

namespace TicketHub.Domain.Errors
{
    public static class SeatErrors
    {
        public static class Codes
        {
            public const string SeatNotAvailable = "Seat.NotAvailable";
            public const string SeatNotReserved = "Seat.NotReserved";
        }
        public static DomainException SeatNotAvailable(int seatId) =>
            new DomainException(Codes.SeatNotAvailable, $"Seat '{seatId}' is not available.", DomainErrorKind.Conflict);
        public static DomainException SeatNotReserved(int seatId) =>
            new DomainException(Codes.SeatNotReserved, $"Seat '{seatId}' is not reserved.", DomainErrorKind.InvalidOperation);
    }

}
