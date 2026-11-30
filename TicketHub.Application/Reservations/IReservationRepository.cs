using TicketHub.Application.Abstractions;
using TicketHub.Domain.Entities;

namespace TicketHub.Application.Reservations
{
    public interface IReservationRepository:IRepository<Reservation>
    {
    }
}
