using TicketHub.Load.Reservations;


Console.WriteLine("Starting reservation load with many seats...");

var reservationLoader = new ReservationLoad();
var responses = await reservationLoader.StartReservationLoadWithManySeats();

foreach (var response in responses)
{
    Console.WriteLine($"Response: {response.StatusCode}|{response.Content.ReadAsStringAsync().Result}");
}

Console.ReadKey();