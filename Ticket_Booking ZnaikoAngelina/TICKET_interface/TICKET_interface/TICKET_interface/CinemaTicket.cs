
using System;

namespace TICKET_interface
{
    public class CinemaTicket : Ticket
    {
        public CinemaTicket(int id, string name, double price)
            : base(id, name, price)
        {
        }

        public override string GetInfo()
        {
            return "Билет в кино: " + base.GetInfo();
        }
    }
}
