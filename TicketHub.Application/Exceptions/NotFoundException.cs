namespace TicketHub.Application.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException()
        {

        }
        public NotFoundException(string code, string message) : base(message)
        {
            Code = code;
        }
        public NotFoundException(string code, string message, Exception innerException) : base(message, innerException)
        {
            Code = code;
        }

        public string Code { get; init; } = null!;
    }
}
