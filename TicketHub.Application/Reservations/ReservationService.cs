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
                throw NotFoundException.For<Seat>(command.SeatId);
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
                throw NotFoundException.For<Seat>(command.SeatId);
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
                                                ? throw SeatErrors.SeatNotAvailable(command.SeatId)
                                                : NotFoundException.For<Seat>(command.SeatId);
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
                throw NotFoundException.For<Seat>(command.SeatIds.Except(seats.Select(s => s.Id)));
            }

            await Task.Delay(_options.Value.DelayMs, cancellationToken);

            var reservationTime = _timeProvider.GetUtcNow().UtcDateTime;

            var reservations = seats.Select(seat => seat.Reserve("test-user", reservationTime)).ToList();

            await _reservationRepository.AddRangeAsync(reservations, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return reservations.Select(r => new ReservationDto { Id = r.Id, SeatId = r.SeatId, ExpiresAt = r.ExpiresAt }).ToList();
        }

        public async Task<IReadOnlyList<ReservationDto>> AddWithManySeatsSequentiallyAsync(AddReservationWithManySeatsCommand command, CancellationToken cancellationToken)
        {
            var validationResult = await _addReservationWithManySeatsValidator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException("Invalid reservation request.", validationResult.Errors);
            }

            return await _unitOfWork.ExecuteInTransactionAsync(async (ct) =>
            {
                var seats = await _seatRepository.GetManyAsync(eventId: command.EventId, seatIds: command.SeatIds, ct);
                if (seats.Count != command.SeatIds.Length)
                {
                    throw NotFoundException.For<Seat>(command.SeatIds.Except(seats.Select(s => s.Id)));
                }
                var reservationTime = _timeProvider.GetUtcNow().UtcDateTime;
                var reservations = new List<Reservation>();
                foreach (var seatId in command.SeatIds.Order())
                {
                    var seatReserved = await _seatRepository.TryReserveAsync(eventId: command.EventId, seatId: seatId, ct);
                    if (!seatReserved)
                    {
                        throw SeatErrors.SeatNotAvailable(seatId);
                    }
                    await Task.Delay(_options.Value.DelayMs, ct);
                    reservations.Add(Reservation.CreateForReservedSeat("test-user", seatId, reservationTime));
                }
                await _reservationRepository.AddRangeAsync(reservations, ct);
                await _unitOfWork.SaveChangesAsync(ct);
                return reservations.Select(r => new ReservationDto { Id = r.Id, SeatId = r.SeatId, ExpiresAt = r.ExpiresAt }).ToList();
            }, cancellationToken);
        }
    }
}
