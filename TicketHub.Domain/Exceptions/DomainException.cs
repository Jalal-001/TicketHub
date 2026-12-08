namespace TicketHub.Domain.Exceptions
{
    public enum DomainErrorKind
    {
        InvalidOperation,
        Conflict,
    }

    public class DomainException(string code, string message, DomainErrorKind errorKind) : Exception(message)
    {
        public string Code { get; } = code;
        public DomainErrorKind ErrorKind { get; } = errorKind;
    }
}
