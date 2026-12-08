
namespace TICKET_interface
{
    public class ConcertTicketFactory : TicketFactory
    {
        public override Ticket CreateTicket(
            int id, string name, double price)
        {
            return new ConcertTicket(id, name, price);
        }
    }
}
