using TicketHub.Load.Reservations;

var reservationLoad = new ReservationLoad();

Console.WriteLine("Starting reservation load...");
var results = await reservationLoad.StartReservationLoad();

foreach (var result in results)
{
    Console.WriteLine($"Response: {result.StatusCode}");
    await result.Content.ReadAsStringAsync().ContinueWith(task =>
    {
        if (task.IsCompletedSuccessfully)
        {
            Console.WriteLine($"Response Content: {task.Result}");
        }
        else
        {
            Console.WriteLine($"Error reading response content: {task.Exception?.Message}");
        }
    });
}

Console.ReadKey();