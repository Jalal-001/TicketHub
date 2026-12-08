using Microsoft.Extensions.Options;
using TicketHub.Application.Abstractions;
using TicketHub.Application.Exceptions;
using TicketHub.Application.Options;
using TicketHub.Application.Reservations.AddReservation;
using TicketHub.Application.Seats;
using TicketHub.Domain.Entities;
using TicketHub.Domain.Errors;

namespace TicketHub.Application.Reservations
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly ISeatRepository _seatRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOptions<RaceTestOptions> _options;
        private readonly TimeProvider _timeProvider;
        public ReservationService(IReservationRepository reservationRepository,
                                  IUnitOfWork unitOfWork,
                                  ISeatRepository seatRepository,
                                  TimeProvider timeProvider,
                                  IOptions<RaceTestOptions> options)
        {
            _reservationRepository = reservationRepository;
            _unitOfWork = unitOfWork;
            _seatRepository = seatRepository;
            _timeProvider = timeProvider;
            _options = options;
        }

        public async Task<ReservationDto> AddAsync(AddReservationCommand command, CancellationToken cancellationToken)
        {
            var seat = await _seatRepository.GetAsync(eventId: command.EventId, seatId: command.SeatId, cancellationToken);

            if (seat is null)
            {
                throw new NotFoundException($"Seat {command.SeatId} not found.");
            }
            await Task.Delay(_options.Value.DelayMs, cancellationToken);
            var reservation = seat.Reserve("test-user", _timeProvider.GetUtcNow().UtcDateTime);

            await _reservationRepository.AddAsync(reservation, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ReservationDto { Id = reservation.Id, ExpiresAt = reservation.ExpiresAt };
        }

        public async Task<ReservationDto> AddWithTransactionAsync(AddReservationCommand command, CancellationToken cancellationToken)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var seat = await _seatRepository.GetWithForUpdateAsync(eventId: command.EventId, seatId: command.SeatId, cancellationToken);
            if (seat is null)
            {
                throw new NotFoundException($"Seat {command.SeatId} not found.");
            }
            await Task.Delay(_options.Value.DelayMs, cancellationToken);
            var reservation = seat.Reserve("test-user", _timeProvider.GetUtcNow().UtcDateTime);

            await _reservationRepository.AddAsync(reservation, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new ReservationDto { Id = reservation.Id, ExpiresAt = reservation.ExpiresAt };
        }

        public async Task<ReservationDto> AddAtomicAsync(AddReservationCommand command, CancellationToken cancellationToken)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var seatReserved = await _seatRepository.TryReserveAsync(eventId: command.EventId, seatId: command.SeatId, cancellationToken);

            await Task.Delay(_options.Value.DelayMs, cancellationToken);

            if (!seatReserved)
            {
                throw await _seatRepository.ExistsAsync(eventId: command.EventId, seatId: command.SeatId, cancellationToken)
                                                ? SeatErrors.SeatNotAvailable(command.SeatId)
                                                : new NotFoundException($"Seat {command.SeatId} not found.");
            }

            var reservation = Reservation.CreateForReservedSeat("test-user", command.SeatId, _timeProvider.GetUtcNow().UtcDateTime);
            await _reservationRepository.AddAsync(reservation, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new ReservationDto { Id = reservation.Id, ExpiresAt = reservation.ExpiresAt };
        }
    }
}
