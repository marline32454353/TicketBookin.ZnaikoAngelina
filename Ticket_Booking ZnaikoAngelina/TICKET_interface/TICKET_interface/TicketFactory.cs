
namespace TICKET_interface
{
    public abstract class TicketFactory
    {
        public abstract Ticket CreateTicket(
            int id, string name, double price);
    }
}

