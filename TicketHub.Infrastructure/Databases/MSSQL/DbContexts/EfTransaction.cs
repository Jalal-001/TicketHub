using Microsoft.EntityFrameworkCore.Storage;
using TicketHub.Application.Abstractions;

namespace TicketHub.Infrastructure.Databases.MSSQL.DbContexts
{
    internal sealed class EfTransaction(IDbContextTransaction transaction) : ITransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken = default) => transaction.CommitAsync(cancellationToken);

        public Task RollbackAsync(CancellationToken cancellationToken = default) => transaction.RollbackAsync(cancellationToken);

        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
