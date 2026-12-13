using TicketHub.Api.Endpoints.Reservations.AddReservation;
using TicketHub.Application.Reservations.AddReservation;

namespace TicketHub.Api.Endpoints.Reservations
{
    public static class ReservationMapper
    {
        public static IReadOnlyList<AddReservationResponse> ToAddReservationResponse(this IReadOnlyList<ReservationDto> reservations)
        {
            return reservations.Select(r => new AddReservationResponse { Id = r.Id, SeatId = r.SeatId, ExpiresAt = r.ExpiresAt }).ToList();
        }
    }
}
