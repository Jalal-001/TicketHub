using TicketHub.Domain.Exceptions;

namespace TicketHub.Domain.Errors
{
    public static class SeatErrors
    {
        public static DomainException SeatNotAvailable(int seatId) =>
            new DomainException("Seat.NotAvailable", $"Seat {seatId} is not available.", DomainErrorKind.Conflict);
        public static DomainException SeatNotAvailable(int row, int number) =>
            new DomainException("Seat.NotAvailable", $"Seat {row}-{number} is not available.", DomainErrorKind.Conflict);

        public static DomainException SeatNotReserved(int row, int number) =>
            new DomainException("Seat.NotReserved", $"Seat {row}-{number} is not reserved.", DomainErrorKind.InvalidOperation);

        
    }
}
