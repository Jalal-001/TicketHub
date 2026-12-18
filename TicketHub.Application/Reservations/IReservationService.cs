using TicketHub.Application.Reservations.AddReservation;
using TicketHub.Application.Reservations.AddReservationWithManySeats;

namespace TicketHub.Application.Reservations
{
    public interface IReservationService
    {
        Task<ReservationDto> AddAsync(AddReservationCommand command, CancellationToken cancellationToken);
        Task<ReservationDto> AddWithTransactionAsync(AddReservationCommand command, CancellationToken cancellationToken);
        Task<ReservationDto> AddAtomicAsync(AddReservationCommand command, CancellationToken cancellationToken);
        Task<IReadOnlyList<ReservationDto>> AddWithManySeatsAsync(AddReservationWithManySeatsCommand command, CancellationToken cancellationToken);
        Task<IReadOnlyList<ReservationDto>> AddWithManySeatsSequentiallyAsync(AddReservationWithManySeatsCommand command, CancellationToken cancellationToken);
    }
}
