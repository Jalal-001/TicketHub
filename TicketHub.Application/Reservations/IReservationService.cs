using TicketHub.Application.Reservations.AddReservation;

namespace TicketHub.Application.Reservations
{
    public interface IReservationService
    {
        Task<ReservationDto> AddAsync(AddReservationCommand command, CancellationToken cancellationToken);
        Task<ReservationDto> AddWithTransactionAsync(AddReservationCommand command, CancellationToken cancellationToken);
        Task<ReservationDto> AddAtomicAsync(AddReservationCommand command, CancellationToken cancellationToken);
    }
}
