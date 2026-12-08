
using System;

namespace TICKET_interface
{
    public class ConcertTicket : Ticket
    {
        public ConcertTicket(int id, string name, double price)
            : base(id, name, price)
        {
        }

        public override string GetInfo()
        {
            return "Концертный билет: " + base.GetInfo();
        }
    }
}

