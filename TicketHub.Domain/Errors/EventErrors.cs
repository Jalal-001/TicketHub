using TicketHub.Domain.Exceptions;

namespace TicketHub.Domain.Errors
{
    public static class EventErrors
    {
       public static class Codes
        {
            public const string SeatsAlreadyAdded = "Event.SeatsAlreadyAdded";
            public const string InvalidSeatInput = "Event.InvalidSeatInput";
        }

        public static DomainException SeatsAlreadyAdded() =>
            new DomainException(Codes.SeatsAlreadyAdded, "Seats have already been added to this event.", DomainErrorKind.InvalidOperation);

        public static DomainException InvalidSeatInput(string message) =>
            new DomainException(Codes.InvalidSeatInput, message, DomainErrorKind.InvalidOperation);
    }
}
