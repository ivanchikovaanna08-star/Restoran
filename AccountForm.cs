using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace Restoran
{
    public partial class AccountForm : Form
    {
        // Сюда мы передадим логин текущего пользователя
        private string currentUserLogin;

        public AccountForm(string login)
        {
            InitializeComponent();
            this.currentUserLogin = login;

            this.Text = "Личный кабинет - " + currentUserLogin;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(600, 500);
            this.BackColor = Color.FromArgb(230, 215, 195); // Светло-коричневый
            this.Font = new Font("Segoe UI", 12);

            SetupUI();
            LoadOrders();
        }

        private void SetupUI()
        {
            Label title = new Label() { Text = $"Здравствуйте, {currentUserLogin}!", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.FromArgb(99, 107, 47), AutoSize = true, Location = new Point(30, 20) };
            this.Controls.Add(title);

            Label subTitle = new Label() { Text = "История ваших заказов:", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(139, 90, 43), AutoSize = true, Location = new Point(30, 70) };
            this.Controls.Add(subTitle);

            // Таблица для вывода заказов
            DataGridView dgv = new DataGridView()
            {
                Location = new Point(30, 110),
                Size = new Size(520, 300),
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                RowHeadersVisible = false
            };
            this.Controls.Add(dgv);

            // Загружаем заказы в таблицу
            LoadOrdersToGrid(dgv);
        }

        private void LoadOrders()
        {
            // Этот метод нужен только для вызова из конструктора
        }

        private void LoadOrdersToGrid(DataGridView dgv)
        {
            string userDb = "Data Source=restaurant.db";
            using (var connection = new SqliteConnection(userDb))
            {
                connection.Open();
                // Ищем заказы, привязанные к этому пользователю (по логину)
                // Мы добавили столбец UserLogin в таблицу Orders (см. MainMenu)
                string query = "SELECT OrderNumber AS 'Номер заказа', OrderDate AS 'Дата', TotalAmount AS 'Сумма (BYN)' FROM Orders WHERE UserLogin = @login ORDER BY Id DESC";
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", currentUserLogin);
                    using (var reader = command.ExecuteReader())
                    {
                        var dt = new System.Data.DataTable();
                        dt.Load(reader);
                        dgv.DataSource = dt;
                    }
                }
            }
        }
    }
}