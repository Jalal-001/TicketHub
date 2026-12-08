using System.Diagnostics;
using TicketHub.Load.Reservations;

var reservationLoad = new ReservationLoad();

var stopWatch = new Stopwatch();
stopWatch.Start();

var results = await reservationLoad.StartReservationLoad();

stopWatch.Stop();
Console.WriteLine($"Total time taken: {stopWatch.ElapsedMilliseconds} ms");

results.Select(r => r.StatusCode).GroupBy(s => s).ToList().ForEach(g =>
{
    Console.WriteLine($"Status Code: {g.Key}, Count: {g.Count()}");
});

Console.ReadKey();