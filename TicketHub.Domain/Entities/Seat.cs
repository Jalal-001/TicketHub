using TicketHub.Domain.Errors;
using TicketHub.Domain.Exceptions;

namespace TicketHub.Domain.Entities
{
    public class Seat : AuditableEntity
    {
        private Seat()
        {

        }
        internal Seat(int row, int number, decimal price)
        {
            Row = row;
            Number = number;
            Price = price;
        }

        public int EventId { get; private set; }
        public int Row { get; private set; }
        public int Number { get; private set; }
        public decimal Price { get; private set; }
        public SeatStatus Status { get; private set; }

        //navigation property for the related Event and OrderItems
        public Event Event { get; set; } = null!;
        public IList<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public void Release()
        {
            if (Status != SeatStatus.Reserved)
            {
                throw SeatErrors.SeatNotReserved(Row, Number);
            }
            Status = SeatStatus.Available;
        }

        public Reservation Reserve(string userId, DateTime nowUtc)
        {
            if (Status != SeatStatus.Available)
            {
                throw SeatErrors.SeatNotAvailable(Row, Number);
            }
            Status = SeatStatus.Reserved;

            return new Reservation(userId, Id, nowUtc);
        }

        public void Sell()
        {
            if (Status != SeatStatus.Reserved)
            {
                throw SeatErrors.SeatNotReserved(Row, Number);
            }
            Status = SeatStatus.Sold;
        }
    }

    public enum SeatStatus
    {
        Available = 0,
        Reserved = 1,
        Sold = 2
    }
}
