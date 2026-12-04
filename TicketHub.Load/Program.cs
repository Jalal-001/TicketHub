using System.Diagnostics;
using TicketHub.Load.Reservations;

var reservationLoad = new ReservationLoad();

Console.WriteLine("Starting reservation load...");

var stopWatch = new Stopwatch();
stopWatch.Start();

var results = await reservationLoad.StartReservationLoad();

stopWatch.Stop();
Console.WriteLine($"Total time taken: {stopWatch.ElapsedMilliseconds} ms");

foreach (var result in results)
{
    Console.WriteLine($"Response: {result.StatusCode}");

    Console.WriteLine($"Response Content: {await result.Content.ReadAsStringAsync()}");
}

Console.ReadKey();