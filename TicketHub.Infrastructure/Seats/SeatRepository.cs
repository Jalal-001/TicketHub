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
    }
}
