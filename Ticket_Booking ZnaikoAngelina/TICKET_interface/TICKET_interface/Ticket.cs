

namespace TICKET_interface
{
    public class Ticket
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public double Price { get; protected set; }
        public bool IsAvailable { get; private set; }


        public Ticket(int id, string name, double price)
        {
            Id = id;
            Name = name;
            Price = price;
            IsAvailable = true;
        }
            public Ticket(int id, string name, double price, bool isAvailable)
        {
            Id = id;
            Name = name;
            Price = price;
            IsAvailable = isAvailable;
        }

        public virtual string GetInfo()
        {
            return Id + " - " + Name +
                   " | Цена: " + Price +
                   " | Доступен: " + IsAvailable;
        }

        public virtual bool Book()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                return true;
            }

            return false;
        }

        public override string ToString()
        {
            string status = IsAvailable
                ? "Доступен"
                : "Забронирован";

            return Id + "   |   " + Name +
                   "   |   " + Price + " руб." +
                   "   |   " + status;
        }
    }
}
