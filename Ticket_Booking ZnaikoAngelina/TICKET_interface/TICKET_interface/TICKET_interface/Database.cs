
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;


namespace TICKET_interface
{
    public static class Database
    {
        private static string databasePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tickets.db");

        private static string connectionString =
            "Data Source=" + Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "tickets.db");

        public static void Initialize()
        {
            if (!File.Exists(databasePath))
            {
                SQLiteConnection.CreateFile(databasePath);
            }

            using (SQLiteConnection connection =
                new SQLiteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Tickets (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Price REAL NOT NULL,
                        IsAvailable INTEGER NOT NULL
                    );";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }




        public static void AddTicket(Ticket ticket)
        {
            using (SQLiteConnection connection =
                new SQLiteConnection(connectionString))
            {
                connection.Open();

                string sql = @"INSERT INTO Tickets
                       (Id, Name, Price, IsAvailable)
                       VALUES (@id, @name, @price, @available)";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", ticket.Id);
                    command.Parameters.AddWithValue("@name", ticket.Name);
                    command.Parameters.AddWithValue("@price", ticket.Price);
                    command.Parameters.AddWithValue(
                        "@available", ticket.IsAvailable ? 1 : 0);

                    command.ExecuteNonQuery();
                }
            }
        }


        public static SQLiteDataReader GetTickets(SQLiteConnection connection)
        {
            string sql = "SELECT * FROM Tickets";

            SQLiteCommand command = new SQLiteCommand(sql, connection);

            return command.ExecuteReader();
        }

        public static void UpdateTicket(int id, string name, double price, bool isAvailable)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string sql = @"UPDATE Tickets
                       SET Name = @name,
                           Price = @price,
                           IsAvailable = @available
                       WHERE Id = @id";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@price", price);
                    command.Parameters.AddWithValue("@available", isAvailable ? 1 : 0);

                    command.ExecuteNonQuery();
                }
            }
        }
        public static void DeleteTicket(int id)
        {
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string sql = "DELETE FROM Tickets WHERE Id = @id";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<Ticket> LoadTickets()
        {
            List<Ticket> tickets = new List<Ticket>();

            using (SQLiteConnection connection =
                new SQLiteConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT * FROM Tickets";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    using (SQLiteDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = Convert.ToInt32(reader["Id"]);
                            string name = reader["Name"].ToString();
                            double price = Convert.ToDouble(reader["Price"]);

                            bool isAvailable =
                                Convert.ToInt32(reader["IsAvailable"]) == 1;

                            Ticket ticket = new Ticket(
                                id, name, price, isAvailable);

                            tickets.Add(ticket);
                        }
                    }
                }
            }

            return tickets;
        }
    }
}
