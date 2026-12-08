using TicketHub.Domain.Exceptions;

namespace TicketHub.Domain.Errors
{
    public static class EventErrors
    {
        public static DomainException SeatsAlreadyAdded() =>
            new DomainException("Seat.AlreadyAdded", "Seats have already been added to this event.", DomainErrorKind.InvalidOperation);

        public static DomainException InvalidSeatInput(string message) =>
            new DomainException("Seat.InvalidSeatInput", message, DomainErrorKind.InvalidOperation);
    }
}
