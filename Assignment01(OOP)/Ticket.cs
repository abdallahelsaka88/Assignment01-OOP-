using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01_OOP_
{
    internal class Ticket
    {
        public string MovieName { get; set; }

        public string TicketType { get; set; }

        public Seat Seat { get; set; } // Corrected property name to match the Seat type

        private double Price { get; set; }

        public Ticket(string moviename, TicketType type, Seat seat, double price)
        {
            MovieName = moviename;
            TicketType = type.ToString(); // Corrected assignment to TicketType
            Seat = seat; // Corrected assignment to Seat property
            Price = price;
        }

        //public Ticket(string moviename):
        //this(moviename,TicketType.Standard,new Seat('A', 1), 50)
        //{

        //}

        public double calcTotal(double taxPercent)
        {
            return Price + (Price * taxPercent / 100);
        }

        public double ApplyDiscount(double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
            return Price;
        }

        public void PrintTicket()
        {
            Console.WriteLine("Movie: " + MovieName);
            Console.WriteLine("Type: " + TicketType);
            Console.WriteLine("Seat: " + Seat.Row + Seat.Number); // Corrected Seat property usage
            Console.WriteLine("Price: " + Price);
        }
    }
}
