
using System.Collections.Generic;

namespace  TICKET_interface
{
    public class BookingSystem
    {
        private static BookingSystem instance;

        public static BookingSystem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BookingSystem();
                }

                return instance;
            }
        }

        private List<Ticket> tickets = new List<Ticket>();

        private BookingSystem()
        {
            tickets = Database.LoadTickets();
        }

        public void AddTicket(Ticket ticket)
        {
            Database.AddTicket(ticket);
            tickets.Add(ticket);
        }
        public void DeleteTicket(Ticket ticket)
        {
            Database.DeleteTicket(ticket.Id);
            tickets.Remove(ticket);
        }

        public List<Ticket> GetTickets()
        {
            return tickets;
        }

        public Ticket FindTicket(int id)
        {
            foreach (Ticket ticket in tickets)
            {
                if (ticket.Id == id)
                {
                    return ticket;
                }
            }

            return null;
        }

        public void BookTicket(int id)
        {
            Ticket ticket = FindTicket(id);

            if (ticket == null)
            {
                System.Console.WriteLine("Билет не найден.");
            }
            else if (ticket.Book())
            {
                System.Console.WriteLine(
                    "Билет успешно забронирован!");
            }
            else
            {
                System.Console.WriteLine(
                    "Билет уже забронирован.");
            }
        }
    }
}
