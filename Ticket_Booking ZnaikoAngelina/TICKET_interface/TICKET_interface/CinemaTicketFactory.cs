namespace TICKET_interface
{
    public class CinemaTicketFactory : TicketFactory
    {
        public override Ticket CreateTicket(
            int id, string name, double price)
        {
            return new CinemaTicket(id, name, price);
        }
    }
}