using Microsoft.EntityFrameworkCore;
using TicketHub.Application.Seats;
using TicketHub.Domain.Entities;
using TicketHub.Infrastructure.Databases.MSSQL.DbContexts;
using TicketHub.Infrastructure.Implementations;

namespace TicketHub.Infrastructure.Seats
{
    public class SeatRepository : Repository<Seat>, ISeatRepository
    {
        public SeatRepository(TicketHubDbContext dbContext) : base(dbContext)
        {

        }

        public Task<Seat?> GetAsync(int eventId, int seatId, CancellationToken cancellationToken) =>
            _ticketHubDbContext.Seats.FirstOrDefaultAsync(s => s.Id == seatId && s.EventId == eventId, cancellationToken);

        public Task<Seat?> GetWithForUpdateAsync(int eventId, int seatId, CancellationToken cancellationToken)
        {
            return _ticketHubDbContext
                    .Seats
                    .FromSqlInterpolated($"SELECT * FROM Seats WITH (UPDLOCK, ROWLOCK) WHERE Id = {seatId} AND EventId = {eventId}")
                    .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> TryReserveAsync(int eventId, int seatId, CancellationToken cancellationToken)
        {
            var rowsAffected = await _ticketHubDbContext
                                    .Seats
                                    .Where(s => s.Id == seatId && s.EventId == eventId && s.Status == SeatStatus.Available)
                                    .ExecuteUpdateAsync(s => s.SetProperty(s => s.Status, SeatStatus.Reserved), cancellationToken);

            return rowsAffected == 1;
        }

        public async Task<bool> ExistsAsync(int eventId, int seatId, CancellationToken cancellationToken)
        {
            return await _ticketHubDbContext.Seats.AnyAsync(s => s.Id == seatId && s.EventId == eventId, cancellationToken);
        }

        public async Task<List<Seat>> GetManyAsync(int eventId, int[] seatIds, CancellationToken cancellationToken)
        {
            return await _ticketHubDbContext.Seats
                .Where(s => s.EventId == eventId && seatIds.Contains(s.Id))
                .ToListAsync(cancellationToken);
        }
    }
}
