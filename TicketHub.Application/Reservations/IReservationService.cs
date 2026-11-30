using TicketHub.Application.Reservations.AddReservation;

namespace TicketHub.Application.Reservations
{
    public interface IReservationService
    {
        Task<ReservationDto> AddAsync(AddReservationCommand command, CancellationToken cancellationToken);
    }
}
