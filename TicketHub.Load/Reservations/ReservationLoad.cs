namespace TicketHub.Load.Reservations
{
    public class ReservationLoad
    {
        public async Task<HttpResponseMessage[]> StartReservationLoad()
        {
            const string mode = "optimistic"; // Change this to "atomic" or "pessimistic" to test different modes
            Console.WriteLine($"Starting reservation load with mode: {mode}");

            using var httpClient = new HttpClient();

            var start = new TaskCompletionSource();

            var baseUrl = "http://localhost:5043";
            var tasks = Enumerable.Range(0, 50).Select(async _ =>
            {
                await start.Task;
                return await httpClient.PostAsync($"{baseUrl}/events/1/seats/10/reservations?mode={mode}", null);
            }).ToList();

            start.SetResult();
            var responses = await Task.WhenAll(tasks);

            return responses;
        }

        public async Task<HttpResponseMessage[]> StartReservationLoadWithManySeats()
        {
            const string mode = "Sequential"; // Change this to "atomic" or "pessimistic" to test different modes
            Console.WriteLine($"Starting reservation load with many seats with mode: {mode}");

            using var httpClient = new HttpClient();
            var start = new TaskCompletionSource();
            var baseUrl = "http://localhost:5043";

            int[][] seatGroups =
            [
                [5, 6],
                [6, 5],
            ];

            var task = seatGroups.Select(async seatIds =>
            {
                await start.Task;
                var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(new { seatIds }), System.Text.Encoding.UTF8, "application/json");
                return await httpClient.PostAsync($"{baseUrl}/events/1/reservations?mode={mode}", content);
            }).ToArray();

            start.SetResult();
            var responses = await Task.WhenAll(task);
            return responses;
        }
    }
}
