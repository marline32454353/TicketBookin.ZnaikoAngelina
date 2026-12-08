
using System;
using System.Drawing;
using System.Windows.Forms;


namespace TICKET_interface
{
    public partial class Form1 : Form
    {
        private BookingSystem system;
        private ListBox ticketList;
        private TextBox searchBox;
        private Label messageLabel;

        public Form1()
        {
            InitializeComponent();

            system = BookingSystem.Instance;

            if (system.GetTickets().Count == 0)
            {
                TicketFactory concertFactory =
                    new ConcertTicketFactory();

                TicketFactory cinemaFactory =
                    new CinemaTicketFactory();

                system.AddTicket(
                    concertFactory.CreateTicket(
                        101, "Концерт", 1500));

                system.AddTicket(
                    cinemaFactory.CreateTicket(
                        102, "Кино", 500));

                system.AddTicket(
                    concertFactory.CreateTicket(
                        103, "Фестиваль", 2500));
            }

            CreateInterface();
            ShowTickets();
        }

        private void CreateInterface()
        {
            Text = "Ticket Booking | Бронирование билетов";
            Size = new Size(700, 600);
            StartPosition = FormStartPosition.CenterScreen;

            BackColor = Color.FromArgb(22, 27, 38);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            Label title = new Label();
            title.Text = "Бронирование билетов";
            title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Location = new Point(25, 20);
            title.AutoSize = true;
            Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Выберите мероприятие и забронируйте билет";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = Color.FromArgb(160, 175, 195);
            subtitle.Location = new Point(28, 65);
            subtitle.AutoSize = true;
            Controls.Add(subtitle);

            searchBox = new TextBox();
            searchBox.Location = new Point(28, 110);
            searchBox.Size = new Size(400, 32);
            searchBox.Font = new Font("Segoe UI", 11);
            searchBox.BackColor = Color.FromArgb(35, 43, 58);
            searchBox.ForeColor = Color.White;
            searchBox.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(searchBox);

            Button searchButton = new Button();
            searchButton.Text = "Найти";
            searchButton.Location = new Point(445, 108);
            searchButton.Size = new Size(100, 34);
            searchButton.BackColor = Color.FromArgb(55, 125, 235);
            searchButton.ForeColor = Color.White;
            searchButton.FlatStyle = FlatStyle.Flat;
            searchButton.FlatAppearance.BorderSize = 0;
            searchButton.Cursor = Cursors.Hand;
            searchButton.Click += SearchButton_Click;
            Controls.Add(searchButton);

            ticketList = new ListBox();
            ticketList.Location = new Point(28, 165);
            ticketList.Size = new Size(620, 250);
            ticketList.Font = new Font("Segoe UI", 11);
            ticketList.BackColor = Color.FromArgb(35, 43, 58);
            ticketList.ForeColor = Color.White;
            ticketList.BorderStyle = BorderStyle.FixedSingle;
            ticketList.ItemHeight = 30;
            Controls.Add(ticketList);

            Button bookButton = new Button();
            bookButton.Text = "Забронировать";
            bookButton.Location = new Point(28, 435);
            bookButton.Size = new Size(190, 42);
            bookButton.BackColor = Color.FromArgb(55, 125, 235);
            bookButton.ForeColor = Color.White;
            bookButton.FlatStyle = FlatStyle.Flat;
            bookButton.FlatAppearance.BorderSize = 0;
            bookButton.Cursor = Cursors.Hand;
            bookButton.Click += BookButton_Click;
            Controls.Add(bookButton);

            Button deleteButton = new Button();
            deleteButton.Text = "Удалить билет";
            deleteButton.Location = new Point(435, 435);
            deleteButton.Size = new Size(190, 42);
            deleteButton.BackColor = Color.FromArgb(190, 65, 75);
            deleteButton.ForeColor = Color.White;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.FlatAppearance.BorderSize = 0;
            deleteButton.Cursor = Cursors.Hand;
            deleteButton.Click += DeleteButton_Click;
            Controls.Add(deleteButton);

            Button addButton = new Button();
            addButton.Text = "Добавить билет";
            addButton.Location = new Point(28, 490);
            addButton.Size = new Size(190, 42);
            addButton.BackColor = Color.FromArgb(45, 160, 110);
            addButton.ForeColor = Color.White;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.FlatAppearance.BorderSize = 0;
            addButton.Cursor = Cursors.Hand;
            addButton.Click += AddButton_Click;
            Controls.Add(addButton);


            Button refreshButton = new Button();
            refreshButton.Text = "Обновить список";
            refreshButton.Location = new Point(230, 435);
            refreshButton.Size = new Size(190, 42);
            refreshButton.BackColor = Color.FromArgb(45, 55, 72);
            refreshButton.ForeColor = Color.White;
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.FlatAppearance.BorderSize = 0;
            refreshButton.Cursor = Cursors.Hand;
            refreshButton.Click += RefreshButton_Click;
            Controls.Add(refreshButton);

            messageLabel = new Label();
            messageLabel.Location = new Point(28, 545);
            messageLabel.AutoSize = true;
            messageLabel.Font = new Font("Segoe UI", 10);
            messageLabel.ForeColor = Color.FromArgb(100, 200, 150);
            messageLabel.Text = "Выберите билет.";
            Controls.Add(messageLabel);
        }


        private void ShowTickets(string search = "")
        {
            ticketList.Items.Clear();

            foreach (Ticket ticket in system.GetTickets())
            {
                if (ticket.Name.ToLower().Contains(
                    search.ToLower()))
                {
                    ticketList.Items.Add(ticket);
                }
            }
        }


        private void SearchButton_Click(
            object sender, EventArgs e)
        {
            ShowTickets(searchBox.Text);
            messageLabel.Text = "Поиск завершён.";
        }

        private void BookButton_Click(
            object sender, EventArgs e)
        {
            if (ticketList.SelectedItem == null)
            {
                messageLabel.Text =
                    "Сначала выберите билет.";
                return;
            }

            Ticket selectedTicket =
                (Ticket)ticketList.SelectedItem;


            if (selectedTicket.Book())
            {
                Database.UpdateTicket(
                    selectedTicket.Id,
                    selectedTicket.Name,
                    selectedTicket.Price,
                    selectedTicket.IsAvailable);

                messageLabel.Text =
                    "Билет успешно забронирован!";
            }

            else
            {
                messageLabel.Text =
                    "Билет уже забронирован.";
            }

            ShowTickets(searchBox.Text);
        }

        private void RefreshButton_Click(
            object sender, EventArgs e)
        {
            searchBox.Clear();
            ShowTickets();

        }


        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (ticketList.SelectedItem == null)
            {
                messageLabel.Text = "Сначала выберите билет.";
                return;
            }

            Ticket selectedTicket = (Ticket)ticketList.SelectedItem;

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить этот билет?",
                "Удаление билета",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                system.DeleteTicket(selectedTicket);
                ShowTickets();
                messageLabel.Text = "Билет удалён.";
            }

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            Form inputForm = new Form();
            inputForm.Text = "Добавление билета";
            inputForm.Size = new Size(350, 200);
            inputForm.StartPosition = FormStartPosition.CenterParent;
            inputForm.BackColor = Color.FromArgb(22, 27, 38);
            inputForm.ForeColor = Color.White;

            Label nameLabel = new Label();
            nameLabel.Text = "Название мероприятия:";
            nameLabel.Location = new Point(15, 15);
            nameLabel.AutoSize = true;
            inputForm.Controls.Add(nameLabel);

            TextBox nameBox = new TextBox();
            nameBox.Location = new Point(15, 40);
            nameBox.Width = 300;
            inputForm.Controls.Add(nameBox);

            Label priceLabel = new Label();
            priceLabel.Text = "Цена билета:";
            priceLabel.Location = new Point(15, 75);
            priceLabel.AutoSize = true;
            inputForm.Controls.Add(priceLabel);

            TextBox priceBox = new TextBox();
            priceBox.Location = new Point(15, 100);
            priceBox.Width = 300;
            inputForm.Controls.Add(priceBox);

            Button saveButton = new Button();
            saveButton.Text = "Добавить";
            saveButton.Location = new Point(15, 130);
            saveButton.Width = 120;
            saveButton.DialogResult = DialogResult.OK;
            inputForm.Controls.Add(saveButton);

            inputForm.AcceptButton = saveButton;

            if (inputForm.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string name = nameBox.Text.Trim();
            double price;

            if (string.IsNullOrWhiteSpace(name))
            {
                messageLabel.Text = "Введите название билета.";
                return;
            }

            if (!double.TryParse(priceBox.Text, out price) || price <= 0)
            {
                messageLabel.Text = "Введите корректную цену.";
                return;
            }
            Icon = new Icon("Custom-Icon-Design-Flatastic-8-My-tickets.ico");
            int newId = 100;

            foreach (Ticket ticket in system.GetTickets())
            {
                if (ticket.Id > newId)
                {
                    newId = ticket.Id;
                }
            }

            newId++;

            Ticket newTicket = new Ticket(newId, name, price);

            system.AddTicket(newTicket);

            searchBox.Clear();
            ShowTickets();

            messageLabel.Text = "Новый билет добавлен!";
        }
    }
    }



