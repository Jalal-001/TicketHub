using TicketHub.Api.Endpoints.Reservations.AddReservation;
using TicketHub.Application.Reservations;
using TicketHub.Application.Reservations.AddReservationWithManySeats;

namespace TicketHub.Api.Endpoints.Reservations.AddReservationWithManySeats
{
    public class AddReservationWithManySeatsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/events/{eventId:int}/reservations", Handle)
                .WithTags("Reservations");
        }

        public async Task<IResult> Handle(int eventId, AddReservationWithManySeatsRequest request, IReservationService reservationService, CancellationToken cancellationToken)
        {
            var reservations = await reservationService.AddWithManySeatsAsync(new AddReservationWithManySeatsCommand { EventId = eventId, SeatIds = request.SeatIds }, cancellationToken);

            IReadOnlyList<AddReservationResponse> response = reservations.ToAddReservationResponse();

            return Results.Created($"/reservations", response);
        }
    }
}
