using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace Restoran
{
    public partial class ProfileForm : Form
    {
        Color colorOliveDark = Color.FromArgb(72, 79, 32);
        Color colorOliveLight = Color.FromArgb(130, 140, 70);
        Color colorBrown = Color.FromArgb(139, 90, 43);
        Color colorCream = Color.FromArgb(245, 243, 235);
        Color colorTextDark = Color.FromArgb(50, 50, 40);
        Color colorTextMuted = Color.FromArgb(120, 120, 110);
        Color colorSidebar = Color.FromArgb(250, 250, 248);

        string userDb = "Data Source=restaurant.db";
        private string currentLogin;
        private bool isAdmin;

        private PictureBox pbAvatar;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private Panel contentHost;

        public ProfileForm(string login, bool isAdmin)
        {
            this.currentLogin = login;
            this.isAdmin = isAdmin;

            this.Text = "Личный кабинет — " + login;
            this.WindowState = FormWindowState.Maximized; // Окно на весь экран
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = colorCream;
            this.Font = new Font("Segoe UI", 11);
            this.DoubleBuffered = true;

            SetupUI();
            LoadUserProfile();
        }

        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void SetupUI()
        {
            // ===== Шапка =====
            Panel header = new Panel { Dock = DockStyle.Top, Height = 80 };
            header.Paint += (s, e) => { using (var brush = new LinearGradientBrush(header.ClientRectangle, colorOliveLight, colorOliveDark, 0f)) e.Graphics.FillRectangle(brush, header.ClientRectangle); };
            this.Controls.Add(header);

            Label title = new Label { Text = "👤  Личный кабинет", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(30, 20), BackColor = Color.Transparent };
            header.Controls.Add(title);

            Button btnLogout = new Button { Text = "Выйти", Font = new Font("Segoe UI", 11, FontStyle.Bold), Size = new Size(120, 40), Location = new Point(this.Width - 160, 20), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(200, 60, 60), ForeColor = Color.White, Cursor = Cursors.Hand, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, btnLogout.Width - 1, btnLogout.Height - 1), 10))
                {
                    using (var brush = new SolidBrush(btnLogout.BackColor)) e.Graphics.FillPath(brush, path);
                    btnLogout.Region = new Region(path);
                }
                TextRenderer.DrawText(e.Graphics, btnLogout.Text, btnLogout.Font, btnLogout.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            btnLogout.Click += (s, e) => { this.Close(); };
            header.Controls.Add(btnLogout);

            // ===== Боковое меню (Сайдбар) =====
            Panel sidebar = new Panel { Dock = DockStyle.Left, Width = 260, BackColor = colorSidebar, Padding = new Padding(20) };
            sidebar.Paint += (s, e) => { using (var pen = new Pen(Color.FromArgb(220, 215, 200), 1f)) e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height); };
            this.Controls.Add(sidebar);
            sidebar.BringToFront();

            // Аватарка
            pbAvatar = new PictureBox { Size = new Size(180, 180), Location = new Point(40, 30), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White, Cursor = Cursors.Hand };
            pbAvatar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, pbAvatar.Width - 1, pbAvatar.Height - 1), 90))
                using (var pen = new Pen(Color.FromArgb(200, 210, 180), 2f))
                {
                    pbAvatar.Region = new Region(path);
                    e.Graphics.DrawPath(pen, path);
                }
            };
            pbAvatar.Click += (s, e) => ChangeAvatar();
            sidebar.Controls.Add(pbAvatar);

            // Имя и Фамилия
            Label lblName = new Label { Text = "Имя и Фамилия", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = colorOliveDark, Location = new Point(20, 230), AutoSize = true };
            sidebar.Controls.Add(lblName);

            txtFirstName = new TextBox { Font = new Font("Segoe UI", 11), Location = new Point(20, 255), Size = new Size(100, 28), BorderStyle = BorderStyle.FixedSingle };
            txtLastName = new TextBox { Font = new Font("Segoe UI", 11), Location = new Point(125, 255), Size = new Size(100, 28), BorderStyle = BorderStyle.FixedSingle };
            sidebar.Controls.Add(txtFirstName);
            sidebar.Controls.Add(txtLastName);

            Button btnSaveName = new Button { Text = "💾 Сохранить", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(20, 295), Size = new Size(220, 35), FlatStyle = FlatStyle.Flat, BackColor = colorBrown, ForeColor = Color.White, Cursor = Cursors.Hand };
            btnSaveName.FlatAppearance.BorderSize = 0;
            btnSaveName.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, btnSaveName.Width - 1, btnSaveName.Height - 1), 8))
                {
                    using (var brush = new SolidBrush(btnSaveName.BackColor)) e.Graphics.FillPath(brush, path);
                    btnSaveName.Region = new Region(path);
                }
                TextRenderer.DrawText(e.Graphics, btnSaveName.Text, btnSaveName.Font, btnSaveName.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            btnSaveName.Click += (s, e) => SaveUserProfile();
            sidebar.Controls.Add(btnSaveName);

            // Навигация
            int navY = 370;
            CreateNavButton(sidebar, "🛒  Мои заказы", navY, () => ShowOrders()); navY += 55;
            CreateNavButton(sidebar, "📅  Бронирования", navY, () => ShowBookings()); navY += 55;

            // ===== Рабочая область =====
            contentHost = new Panel { Dock = DockStyle.Fill, BackColor = colorCream, Padding = new Padding(40) };
            this.Controls.Add(contentHost);
            contentHost.BringToFront();

            // По умолчанию открываем заказы
            ShowOrders();
        }

        private void CreateNavButton(Panel parent, string text, int y, Action onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(220, 45),
                Location = new Point(20, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = colorTextDark,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                Padding = new Padding(10, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 235, 230);
            btn.Click += (s, e) => onClick();
            parent.Controls.Add(btn);
        }

        // ======================== ЗАГРУЗКА И СОХРАНЕНИЕ ПРОФИЛЯ ========================
        private void LoadUserProfile()
        {
            using (var conn = new SqliteConnection(userDb))
            {
                conn.Open();

                // АВТОМАТИЧЕСКОЕ ИСПРАВЛЕНИЕ БАЗЫ (добавляем колонки, если их нет)
                try { using (var cmd = new SqliteCommand("ALTER TABLE Users ADD COLUMN FirstName TEXT;", conn)) cmd.ExecuteNonQuery(); } catch { }
                try { using (var cmd = new SqliteCommand("ALTER TABLE Users ADD COLUMN LastName TEXT;", conn)) cmd.ExecuteNonQuery(); } catch { }
                try { using (var cmd = new SqliteCommand("ALTER TABLE Users ADD COLUMN Avatar BLOB;", conn)) cmd.ExecuteNonQuery(); } catch { }

                using (var cmd = new SqliteCommand("SELECT FirstName, LastName, Avatar FROM Users WHERE Login=@login", conn))
                {
                    cmd.Parameters.AddWithValue("@login", currentLogin);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtFirstName.Text = reader["FirstName"] != DBNull.Value ? reader["FirstName"].ToString() : "";
                            txtLastName.Text = reader["LastName"] != DBNull.Value ? reader["LastName"].ToString() : "";

                            if (reader["Avatar"] != DBNull.Value)
                            {
                                byte[] imgBytes = (byte[])reader["Avatar"];
                                using (var ms = new MemoryStream(imgBytes))
                                {
                                    pbAvatar.Image = Image.FromStream(ms);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void SaveUserProfile()
        {
            using (var conn = new SqliteConnection(userDb))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("UPDATE Users SET FirstName=@fname, LastName=@lname WHERE Login=@login", conn))
                {
                    cmd.Parameters.AddWithValue("@fname", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@lname", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@login", currentLogin);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Данные профиля успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ChangeAvatar()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Отображаем
                        pbAvatar.Image = Image.FromFile(ofd.FileName);

                        // Сохраняем в БД
                        using (var conn = new SqliteConnection(userDb))
                        {
                            conn.Open();
                            byte[] imgBytes = File.ReadAllBytes(ofd.FileName);
                            using (var cmd = new SqliteCommand("UPDATE Users SET Avatar=@img WHERE Login=@login", conn))
                            {
                                cmd.Parameters.AddWithValue("@img", imgBytes);
                                cmd.Parameters.AddWithValue("@login", currentLogin);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    catch { MessageBox.Show("Ошибка загрузки фото."); }
                }
            }
        }

        // ======================== ВКЛАДКИ ========================

        private Label CreatePageTitle(string text, string sub)
        {
            Label lbl = new Label { Text = text, Font = new Font("Segoe UI", 26, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(0, 0) };
            Label lblSub = new Label { Text = sub, Font = new Font("Segoe UI", 12), ForeColor = colorTextMuted, AutoSize = true, Location = new Point(2, 45), Tag = "sub" };

            lbl.Tag = lblSub;
            return lbl;
        }

        private void ShowOrders()
        {
            contentHost.Controls.Clear();
            var title = CreatePageTitle("🛒 Мои заказы", "Нажмите на заказ, чтобы посмотреть подробности");
            contentHost.Controls.Add(title);
            contentHost.Controls.Add((Label)title.Tag);

            var ordersPanel = new FlowLayoutPanel { Location = new Point(0, 100), Size = new Size(contentHost.Width, contentHost.Height - 120), AutoScroll = true, BackColor = Color.Transparent, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            contentHost.Controls.Add(ordersPanel);

            using (var conn = new SqliteConnection(userDb))
            {
                conn.Open();
                // ФИЛЬТРУЕМ ПО ЛОГИНУ
                using (var cmd = new SqliteCommand("SELECT OrderNumber, OrderDate, TotalAmount, PaymentMethod FROM Orders WHERE Login=@login ORDER BY Id DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@login", currentLogin);
                    using (var reader = cmd.ExecuteReader())
                    {
                        bool any = false;
                        while (reader.Read())
                        {
                            any = true;
                            int num = Convert.ToInt32(reader["OrderNumber"]);
                            string date = reader["OrderDate"].ToString();
                            double amount = Convert.ToDouble(reader["TotalAmount"]);
                            string pay = reader["PaymentMethod"].ToString();

                            Panel card = new Panel { Size = new Size(800, 80), BackColor = Color.White, Margin = new Padding(0, 0, 0, 15), Cursor = Cursors.Hand };
                            card.Paint += (s, e) =>
                            {
                                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                                using (var path = GetRoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 12))
                                using (var brush = new SolidBrush(card.BackColor)) e.Graphics.FillPath(brush, path);
                            };

                            card.Controls.Add(new Label { Text = $"Заказ №{num}", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = colorTextDark, Location = new Point(20, 15), AutoSize = true, Cursor = Cursors.Hand });
                            card.Controls.Add(new Label { Text = $"{date}", Font = new Font("Segoe UI", 10), ForeColor = colorTextMuted, Location = new Point(20, 45), AutoSize = true, Cursor = Cursors.Hand });
                            card.Controls.Add(new Label { Text = $"Сумма: {amount:F2} BYN", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = colorBrown, Location = new Point(450, 20), AutoSize = true, Cursor = Cursors.Hand });
                            card.Controls.Add(new Label { Text = $"Оплата: {pay}", Font = new Font("Segoe UI", 10), ForeColor = colorTextDark, Location = new Point(450, 45), AutoSize = true, Cursor = Cursors.Hand });
                            card.Controls.Add(new Label { Text = "Подробнее ›", Font = new Font("Segoe UI", 10, FontStyle.Underline), ForeColor = colorOliveDark, Location = new Point(700, 30), AutoSize = true, Cursor = Cursors.Hand });

                            card.Click += (s, e) => ShowOrderDetails(num);
                            foreach (Control c in card.Controls) c.Click += (s, e) => ShowOrderDetails(num);

                            ordersPanel.Controls.Add(card);
                        }
                        if (!any) ordersPanel.Controls.Add(new Label { Text = "У вас пока нет заказов.", Font = new Font("Segoe UI", 12, FontStyle.Italic), ForeColor = colorTextMuted, AutoSize = true });
                    }
                }
            }
        }

        // Окно с подробностями заказа
        private void ShowOrderDetails(int orderNumber)
        {
            Form detailsForm = new Form
            {
                Text = $"Детали заказа №{orderNumber}",
                Size = new Size(500, 700), // Увеличили высоту окна
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = colorCream,
                Font = new Font("Segoe UI", 11)
            };

            Panel header = new Panel { Dock = DockStyle.Top, Height = 80 };
            header.Paint += (s, e) => { using (var brush = new LinearGradientBrush(header.ClientRectangle, colorOliveLight, colorOliveDark, 0f)) e.Graphics.FillRectangle(brush, header.ClientRectangle); };
            detailsForm.Controls.Add(header);

            Label lblTitle = new Label { Text = $"🧾 Заказ №{orderNumber}", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(20, 25), BackColor = Color.Transparent };
            header.Controls.Add(lblTitle);

            RichTextBox rtbDetails = new RichTextBox
            {
                Location = new Point(20, 100),
                Size = new Size(445, 480), // Увеличили высоту поля с текстом
                Font = new Font("Consolas", 12),
                ReadOnly = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            detailsForm.Controls.Add(rtbDetails);

            using (var conn = new SqliteConnection(userDb))
            {
                conn.Open();

                // Получаем данные о заказе
                string date = "";
                double total = 0;
                string pay = "";
                using (var cmd = new SqliteCommand("SELECT OrderDate, TotalAmount, PaymentMethod FROM Orders WHERE OrderNumber=@num LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("@num", orderNumber);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            date = reader["OrderDate"].ToString();
                            total = Convert.ToDouble(reader["TotalAmount"]);
                            pay = reader["PaymentMethod"].ToString();
                        }
                    }
                }

                rtbDetails.SelectionFont = new Font("Segoe UI", 12, FontStyle.Bold);
                rtbDetails.AppendText($"Дата: {date}\n");
                rtbDetails.AppendText($"Оплата: {pay}\n");
                rtbDetails.AppendText("----------------------------------\n\n");
                rtbDetails.SelectionFont = new Font("Segoe UI", 11, FontStyle.Bold);
                rtbDetails.AppendText("Состав заказа:\n");
                rtbDetails.SelectionFont = new Font("Consolas", 11);

                // Получаем состав
                using (var cmd = new SqliteCommand("SELECT DishName, Price FROM OrderItems WHERE OrderNumber=@num", conn))
                {
                    cmd.Parameters.AddWithValue("@num", orderNumber);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dish = reader["DishName"].ToString();
                            double price = Convert.ToDouble(reader["Price"]);
                            rtbDetails.AppendText($"• {dish.PadRight(25)} {price:F2} BYN\n");
                        }
                    }
                }

                rtbDetails.AppendText("\n----------------------------------\n");
                rtbDetails.SelectionFont = new Font("Segoe UI", 13, FontStyle.Bold);
                rtbDetails.AppendText($"ИТОГО: {total:F2} BYN");
            }

            Button btnClose = new Button
            {
                Text = "Закрыть",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(445, 50),
                Location = new Point(20, 595), // Подняли кнопку, чтобы она не обрезалась
                FlatStyle = FlatStyle.Flat,
                BackColor = colorBrown,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, btnClose.Width - 1, btnClose.Height - 1), 12))
                {
                    using (var brush = new SolidBrush(btnClose.BackColor)) e.Graphics.FillPath(brush, path);
                    btnClose.Region = new Region(path);
                }
                TextRenderer.DrawText(e.Graphics, btnClose.Text, btnClose.Font, btnClose.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            btnClose.Click += (s, e) => detailsForm.Close();
            detailsForm.Controls.Add(btnClose);
            detailsForm.AcceptButton = btnClose;

            detailsForm.ShowDialog();
        }

        private void ShowBookings()
        {
            contentHost.Controls.Clear();
            var title = CreatePageTitle("📅 Мои бронирования", "История ваших визитов");
            contentHost.Controls.Add(title);
            contentHost.Controls.Add((Label)title.Tag);

            var panel = new FlowLayoutPanel { Location = new Point(0, 100), Size = new Size(contentHost.Width, contentHost.Height - 120), AutoScroll = true, BackColor = Color.Transparent, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            contentHost.Controls.Add(panel);

            using (var conn = new SqliteConnection(userDb))
            {
                conn.Open();
                // ФИЛЬТРУЕМ ПО ЛОГИНУ
                using (var cmd = new SqliteCommand("SELECT GuestName, BookingDate, BookingTime, GuestsCount FROM Bookings WHERE Login=@login ORDER BY BookingDate DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@login", currentLogin);
                    using (var reader = cmd.ExecuteReader())
                    {
                        bool any = false;
                        while (reader.Read())
                        {
                            any = true;
                            string name = reader["GuestName"].ToString();
                            string date = reader["BookingDate"].ToString();
                            string time = reader["BookingTime"].ToString();
                            int count = Convert.ToInt32(reader["GuestsCount"]);

                            Panel card = new Panel { Size = new Size(800, 80), BackColor = Color.White, Margin = new Padding(0, 0, 0, 15) };
                            card.Paint += (s, e) =>
                            {
                                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                                using (var path = GetRoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 12))
                                using (var brush = new SolidBrush(card.BackColor)) e.Graphics.FillPath(brush, path);
                            };

                            card.Controls.Add(new Label { Text = $"Бронь на имя: {name}", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = colorTextDark, Location = new Point(20, 15), AutoSize = true });
                            card.Controls.Add(new Label { Text = $"Дата: {date} | Время: {time}", Font = new Font("Segoe UI", 10), ForeColor = colorTextMuted, Location = new Point(20, 45), AutoSize = true });
                            card.Controls.Add(new Label { Text = $"Гостей: {count}", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = colorBrown, Location = new Point(450, 20), AutoSize = true });

                            panel.Controls.Add(card);
                        }
                        if (!any) panel.Controls.Add(new Label { Text = "У вас пока нет бронирований.", Font = new Font("Segoe UI", 12, FontStyle.Italic), ForeColor = colorTextMuted, AutoSize = true });
                    }
                }
            }
        }

    }
}