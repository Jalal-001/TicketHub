using TicketHub.Application.Reservations;
using TicketHub.Domain.Entities;
using TicketHub.Infrastructure.Databases.MSSQL.DbContexts;
using TicketHub.Infrastructure.Implementations;

namespace TicketHub.Infrastructure.Reservations
{
    public class ReservationRepository : Repository<Reservation>, IReservationRepository
    {
        public ReservationRepository(TicketHubDbContext dbContext):base(dbContext)
        {
            
        }
    }
}
