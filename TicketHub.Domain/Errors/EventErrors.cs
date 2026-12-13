using TicketHub.Domain.Exceptions;

namespace TicketHub.Domain.Errors
{
    public static class EventErrors
    {
        public static DomainException SeatsAlreadyAdded() =>
            new DomainException(EventErrorTexts.SeatsAlreadyAdded, "Seats have already been added to this event.", DomainErrorKind.InvalidOperation);

        public static DomainException InvalidSeatInput(string message) =>
            new DomainException(EventErrorTexts.InvalidSeatInput, message, DomainErrorKind.InvalidOperation);
    }

    public static class EventErrorTexts
    {
        public const string SeatsAlreadyAdded = "Event.SeatsAlreadyAdded";
        public const string InvalidSeatInput = "Event.InvalidSeatInput";
    }
}
