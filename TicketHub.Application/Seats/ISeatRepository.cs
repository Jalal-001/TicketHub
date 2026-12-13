using TicketHub.Application.Abstractions;
using TicketHub.Domain.Entities;

namespace TicketHub.Application.Seats
{
    public interface ISeatRepository : IRepository<Seat>
    {
        Task<Seat?> GetAsync(int eventId, int seatId, CancellationToken cancellationToken);
        Task<Seat?> GetWithForUpdateAsync(int eventId, int seatId, CancellationToken cancellationToken);
        Task<bool> TryReserveAsync(int eventId, int seatId, CancellationToken cancellationToken);
        Task<bool> ExistsAsync(int eventId, int seatId, CancellationToken cancellationToken);
        Task<List<Seat>> GetManyAsync(int eventId, int[] seatIds, CancellationToken cancellationToken);
    }
}
