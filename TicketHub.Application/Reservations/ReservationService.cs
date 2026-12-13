using FluentValidation;
using Microsoft.Extensions.Options;
using TicketHub.Application.Abstractions;
using TicketHub.Application.Exceptions;
using TicketHub.Application.Options;
using TicketHub.Application.Reservations.AddReservation;
using TicketHub.Application.Reservations.AddReservationWithManySeats;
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
        private readonly IValidator<AddReservationWithManySeatsCommand> _addReservationWithManySeatsValidator;
        private readonly IOptions<RaceTestOptions> _options;
        private readonly TimeProvider _timeProvider;
        public ReservationService(IReservationRepository reservationRepository,
                                  IUnitOfWork unitOfWork,
                                  ISeatRepository seatRepository,
                                  TimeProvider timeProvider,
                                  IOptions<RaceTestOptions> options,
                                  IValidator<AddReservationWithManySeatsCommand> addReservationWithManySeatsValidator)
        {
            _reservationRepository = reservationRepository;
            _unitOfWork = unitOfWork;
            _seatRepository = seatRepository;
            _timeProvider = timeProvider;
            _options = options;
            _addReservationWithManySeatsValidator = addReservationWithManySeatsValidator;
        }

        public async Task<ReservationDto> AddAsync(AddReservationCommand command, CancellationToken cancellationToken)
        {
            var seat = await _seatRepository.GetAsync(eventId: command.EventId, seatId: command.SeatId, cancellationToken);

            if (seat is null)
            {
                throw new NotFoundException("NOT_FOUND", $"Seat {command.SeatId} not found.");
            }
            await Task.Delay(_options.Value.DelayMs, cancellationToken);
            var reservation = seat.Reserve("test-user", _timeProvider.GetUtcNow().UtcDateTime);

            await _reservationRepository.AddAsync(reservation, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ReservationDto { Id = reservation.Id, SeatId = reservation.SeatId, ExpiresAt = reservation.ExpiresAt };
        }

        public async Task<ReservationDto> AddWithTransactionAsync(AddReservationCommand command, CancellationToken cancellationToken)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var seat = await _seatRepository.GetWithForUpdateAsync(eventId: command.EventId, seatId: command.SeatId, cancellationToken);
            if (seat is null)
            {
                throw new NotFoundException("NOT_FOUND", $"Seat {command.SeatId} not found.");
            }
            await Task.Delay(_options.Value.DelayMs, cancellationToken);
            var reservation = seat.Reserve("test-user", _timeProvider.GetUtcNow().UtcDateTime);

            await _reservationRepository.AddAsync(reservation, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new ReservationDto { Id = reservation.Id, SeatId = reservation.SeatId, ExpiresAt = reservation.ExpiresAt };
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
                                                : new NotFoundException("NOT_FOUND", $"Seat {command.SeatId} not found.");
            }

            var reservation = Reservation.CreateForReservedSeat("test-user", command.SeatId, _timeProvider.GetUtcNow().UtcDateTime);
            await _reservationRepository.AddAsync(reservation, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new ReservationDto { Id = reservation.Id, SeatId = reservation.SeatId, ExpiresAt = reservation.ExpiresAt };
        }

        public async Task<IReadOnlyList<ReservationDto>> AddWithManySeatsAsync(AddReservationWithManySeatsCommand command, CancellationToken cancellationToken)
        {
            var validationResult = await _addReservationWithManySeatsValidator.ValidateAsync(command, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new ValidationException("Invalid reservation request.", validationResult.Errors);
            }

            var seats = await _seatRepository.GetManyAsync(eventId: command.EventId, seatIds: command.SeatIds, cancellationToken);

            if (seats.Count != command.SeatIds.Length)
            {
                throw new NotFoundException("NOT_FOUND", $"Seats {string.Join(", ", command.SeatIds.Except(seats.Select(s => s.Id)))} not found.");
            }

            await Task.Delay(_options.Value.DelayMs, cancellationToken);

            var reservationTime = _timeProvider.GetUtcNow().UtcDateTime;

            var reservations = seats.Select(seat => seat.Reserve("test-user", reservationTime)).ToList();

            await _reservationRepository.AddRangeAsync(reservations, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return reservations.Select(r => new ReservationDto { Id = r.Id, SeatId = r.SeatId, ExpiresAt = r.ExpiresAt }).ToList();
        }
    }
}
