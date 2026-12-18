using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TicketHub.Application.Abstractions;
using TicketHub.Application.Exceptions;
using TicketHub.Domain.Entities;

namespace TicketHub.Infrastructure.Databases.MSSQL.DbContexts
{
    public class TicketHubDbContext : DbContext, IUnitOfWork
    {
        private readonly ILogger<TicketHubDbContext> _logger;

        public TicketHubDbContext(DbContextOptions<TicketHubDbContext> options, ILogger<TicketHubDbContext> logger) : base(options)
        {
            _logger = logger;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TicketHubDbContext).Assembly);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                                                            .Where(e => typeof(AuditableEntity).IsAssignableFrom(e.ClrType)))
            {
                modelBuilder.Entity(entityType.ClrType).Property(nameof(AuditableEntity.CreatedBy)).HasMaxLength(50);
                modelBuilder.Entity(entityType.ClrType).Property(nameof(AuditableEntity.UpdatedBy)).HasMaxLength(50);
            }

            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await base.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new ConflictException("Concurrency.Conflict", "The resource was modified by another request.", ex);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                throw new ConflictException("Concurrency.Conflict", "A unique constraint was violated.", ex);
            }
        }

        public async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            var transaction = await Database.BeginTransactionAsync(cancellationToken);
            return new EfTransaction(transaction);
        }

        public async Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken = default)
        {

            var maxAttempts = 3;
            var delay = TimeSpan.FromMilliseconds(100);

            for (var attempt = 1; ; attempt++)
            {
                await using var transaction = await BeginTransactionAsync(cancellationToken);
                try
                {
                    var result = await operation(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                    return result;
                }
                catch (Exception ex) when (ex is SqlException { Number: 1205 } || ex.InnerException is SqlException { Number: 1205 })
                {
                    ChangeTracker.Clear();
                    if (attempt == maxAttempts)
                    {
                        _logger.LogError(ex, "Deadlock detected on attempt {Attempt}. Maximum attempts reached. Aborting operation.", attempt);
                        throw new ConflictException("Concurrency.Deadlock", "A deadlock was detected.", ex);
                    }
                    _logger.LogWarning(ex, "Deadlock detected on attempt {Attempt}. Retrying after {Delay} ms.", attempt, delay.TotalMilliseconds);
                    var jitter = TimeSpan.FromMilliseconds(Random.Shared.Next(0, 50));
                    delay *= 2;
                    await Task.Delay(delay + jitter, cancellationToken);
                }
            }
        }

        public DbSet<Event> Events => Set<Event>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<Seat> Seats => Set<Seat>();
    }
}
