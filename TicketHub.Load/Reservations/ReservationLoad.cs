using System.Buffers.Text;
using System.Text;

namespace TicketHub.Load.Reservations
{
    public class ReservationLoad
    {
        public async Task<HttpResponseMessage[]> StartReservationLoad()
        {
            using var httpClient = new HttpClient();

            var start = new TaskCompletionSource();
            var baseUrl = "http://localhost:5043";
            var tasks = Enumerable.Range(0, 50).Select(async _ =>
            {
                await start.Task;
                return await httpClient.PostAsync($"{baseUrl}/events/1/seats/10/reservations", null);
            }).ToList();

            start.SetResult();
            var responses = await Task.WhenAll(tasks);
            return responses;
        }
    }
}
