using FluentValidation;

namespace TicketHub.Application.Reservations.AddReservationWithManySeats
{
    public class AddReservationWithManySeatsCommandValidator : AbstractValidator<AddReservationWithManySeatsCommand>
    {
        public AddReservationWithManySeatsCommandValidator()
        {
            RuleFor(x => x.EventId)
                .GreaterThan(0).WithMessage("EventId must be a positive integer.");
            RuleFor(x => x.SeatIds)
                .NotEmpty().WithMessage("SeatIds cannot be empty.")
                .Must(seatIds => seatIds.All(id => id > 0)).WithMessage("All SeatIds must be positive integers.")
                .Must(seatIds => seatIds.Distinct().Count() == seatIds.Length).WithMessage("SeatIds must be unique.")
                .Must(seatIds => seatIds.Length <= 10).WithMessage("You can reserve a maximum of 10 seats at once.");
        }
    }
}
