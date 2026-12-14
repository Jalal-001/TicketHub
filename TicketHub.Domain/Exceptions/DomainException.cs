namespace TicketHub.Domain.Exceptions
{
    public enum DomainErrorKind
    {
        InvalidOperation,
        Conflict,
    }

    public sealed class DomainException : Exception
    {
        public string Code { get; }
        public DomainErrorKind ErrorKind { get; init; }

        internal DomainException(string code, string message, DomainErrorKind errorKind) : base(message)
        {
            Code = code;
            ErrorKind = errorKind;
        }
    }
}
