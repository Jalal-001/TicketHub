namespace TicketHub.Application.Exceptions
{
    public class ConflictException : Exception
    {
        public ConflictException(string code, string message) : base(message)
        {
            Code = code;
        }

        public ConflictException(string code, string message, Exception innerException) : base(message, innerException)
        {
            Code = code;
        }

        public string Code { get; init; } = null!;
    }
}
