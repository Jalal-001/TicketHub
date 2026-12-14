namespace TicketHub.Application.Exceptions
{
    public sealed class NotFoundException : Exception
    {
        public string Code { get; }

        private NotFoundException(string code, string message) : base(message)
        {
            Code = code;
        }

        public static NotFoundException For<TEntity>(object key) =>
                new NotFoundException($"{typeof(TEntity).Name}.NotFound", $"{typeof(TEntity).Name} '{key}' was not found.");

        public static NotFoundException For<TEntity>(IEnumerable<int> keys) =>
            For<TEntity>(string.Join(", ", keys));
    }
}
