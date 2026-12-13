using TicketHub.Domain.Exceptions;

namespace TicketHub.Domain.Errors
{
    public static class SeatErrors
    {
        public static DomainException SeatNotAvailable(int seatId) =>
            new DomainException(SeatErrorTexts.SeatNotAvailable, $"Seat {seatId} is not available.", DomainErrorKind.Conflict);
        public static DomainException SeatNotAvailable(int row, int number) =>
            new DomainException(SeatErrorTexts.SeatNotAvailable, $"Seat {row}-{number} is not available.", DomainErrorKind.Conflict);

        public static DomainException SeatNotReserved(int row, int number) =>
            new DomainException(SeatErrorTexts.SeatNotReserved, $"Seat {row}-{number} is not reserved.", DomainErrorKind.InvalidOperation);
    }
    public static class SeatErrorTexts
    {
        public const string SeatNotAvailable = "Event.SeatNotAvailable";
        public const string SeatNotReserved = "Event.SeatNotReserved";
    }
}
