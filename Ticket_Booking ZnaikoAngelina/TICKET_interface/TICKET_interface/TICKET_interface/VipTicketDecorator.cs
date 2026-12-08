
namespace TICKET_interface
{
    public class VipTicketDecorator : Ticket
    {
        private Ticket ticket;

        public VipTicketDecorator(Ticket ticket)
            : base(ticket.Id, ticket.Name, ticket.Price)
        {
            this.ticket = ticket;
        }

        public override string GetInfo()
        {
            return "VIP: " + ticket.GetInfo() +
                   " | VIP-обслуживание";
        }

        public override bool Book()
        {
            return ticket.Book();
        }
    }
}
