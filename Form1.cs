using BCrypt.Net;
using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Restoran
{
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=restaurant.db";

        private const string AdminKey = "Insane_Admin";
        private const string AdminLogin = "020598_Anna";
        private const string AdminPassword = "020598";
        private const string GuestLogin = "030707_Anna";
        private const string GuestPassword = "030707";

        Color colorBrown = Color.FromArgb(139, 90, 43);
        Color colorOlive = Color.FromArgb(99, 107, 47);
        Color colorOliveDark = Color.FromArgb(75, 82, 35);
        Color colorOliveLight = Color.FromArgb(130, 140, 70);
        Color colorCream = Color.FromArgb(245, 245, 220);
        Color colorInputBg = Color.FromArgb(255, 255, 255);
        Color colorTextDark = Color.FromArgb(50, 50, 40);

        private TextBox loginTextBox;
        private TextBox passwordTextBox;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Ресторан — Авторизация";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 700);
            this.MinimumSize = new Size(800, 600);
            this.DoubleBuffered = true;
            this.Font = new Font("Segoe UI", 11);
            this.BackColor = colorCream;

            SetupUI();
            CreateDatabase();
        }

        private void SetupUI()
        {
            // Фон
            PictureBox background = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = colorCream
            };

            string bgPath = System.IO.Path.Combine(Application.StartupPath, "restaurant-dineout.gif");
            if (System.IO.File.Exists(bgPath))
            {
                try { background.Image = Image.FromFile(bgPath); } catch { }
            }
            this.Controls.Add(background);

            // Панель авторизации (КВАДРАТНАЯ, БЕЗ СКРУГЛЕНИЙ)
            Panel mainPanel = new Panel();
            mainPanel.Size = new Size(420, 560);
            mainPanel.Location = new Point((this.ClientSize.Width - mainPanel.Width) / 2, (this.ClientSize.Height - mainPanel.Height) / 2);
            mainPanel.BackColor = Color.Transparent;
            mainPanel.Anchor = AnchorStyles.None;

            mainPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.None; // Отключаем сглаживание для ровных углов

                // Тень
                Rectangle shadowRect = new Rectangle(4, 6, mainPanel.Width, mainPanel.Height);
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                    e.Graphics.FillRectangle(shadowBrush, shadowRect);

                // Фон панели (прямоугольник)
                Rectangle rect = new Rectangle(0, 0, mainPanel.Width, mainPanel.Height);
                using (LinearGradientBrush bgBrush = new LinearGradientBrush(rect, colorOliveLight, colorOliveDark, 135f))
                    e.Graphics.FillRectangle(bgBrush, rect);
            };
            this.Controls.Add(mainPanel);
            mainPanel.BringToFront();

            Label iconLabel = new Label { Text = "🍽", Font = new Font("Segoe UI Emoji", 32), ForeColor = Color.White, AutoSize = false, Size = new Size(mainPanel.Width, 60), Location = new Point(0, 20), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
            mainPanel.Controls.Add(iconLabel);

            Label titleLabel = new Label { Text = "Вход в систему", Font = new Font("Segoe UI Semibold", 22, FontStyle.Bold), ForeColor = Color.White, AutoSize = false, Size = new Size(mainPanel.Width, 40), Location = new Point(0, 85), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
            mainPanel.Controls.Add(titleLabel);

            Label subTitle = new Label { Text = "Пожалуйста, авторизуйтесь", Font = new Font("Segoe UI Light", 10.5f), ForeColor = Color.FromArgb(220, 230, 200), AutoSize = false, Size = new Size(mainPanel.Width, 25), Location = new Point(0, 125), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
            mainPanel.Controls.Add(subTitle);

            Label lblLogin = new Label { Text = "👤  Логин", Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), ForeColor = Color.FromArgb(235, 240, 220), Location = new Point(50, 175), AutoSize = true, BackColor = Color.Transparent };
            mainPanel.Controls.Add(lblLogin);

            Panel loginPanel = CreateInputPanel(205);
            loginTextBox = new TextBox
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(14, 11),
                Size = new Size(290, 26),
                BorderStyle = BorderStyle.None, // Убирает стандартную рамку Windows
                BackColor = colorInputBg,
                ForeColor = colorTextDark
            };
            AddPlaceholder(loginTextBox, "Введите логин");
            loginPanel.Controls.Add(loginTextBox);
            mainPanel.Controls.Add(loginPanel);

            Label lblPassword = new Label { Text = "🔒  Пароль", Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), ForeColor = Color.FromArgb(235, 240, 220), Location = new Point(50, 270), AutoSize = true, BackColor = Color.Transparent };
            mainPanel.Controls.Add(lblPassword);

            Panel passPanel = CreateInputPanel(300);
            passwordTextBox = new TextBox
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(14, 11),
                Size = new Size(290, 26),
                UseSystemPasswordChar = true,
                BorderStyle = BorderStyle.None, // Убирает стандартную рамку Windows
                BackColor = colorInputBg,
                ForeColor = colorTextDark
            };
            AddPlaceholder(passwordTextBox, "Введите пароль");
            passPanel.Controls.Add(passwordTextBox);
            mainPanel.Controls.Add(passPanel);

            // Кнопка "Войти" (теперь это Label, чтобы вообще не было рамок)
            Label btnLogin = CreateLabelButton("Войти в систему", 370, colorBrown);
            btnLogin.Click += (s, e) => LoginButton_Click(loginTextBox.Text, passwordTextBox.Text);
            mainPanel.Controls.Add(btnLogin);

            // Кнопка "Создать аккаунт"
            Label btnRegister = CreateLabelButton("Создать аккаунт", 450, colorBrown);
            btnRegister.Click += (s, e) => OpenRegisterForm();
            mainPanel.Controls.Add(btnRegister);

            this.AcceptButton = null; // Убираем кнопку по умолчанию, чтобы не было белой рамки при нажатии Enter
        }

        private Panel CreateInputPanel(int yPosition)
        {
            Panel panel = new Panel { Location = new Point(50, yPosition), Size = new Size(320, 48), BackColor = Color.Transparent };
            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using (GraphicsPath path = GetRoundedRect(rect, 12))
                {
                    Rectangle shadowRect = new Rectangle(2, 3, panel.Width - 1, panel.Height - 1);
                    using (GraphicsPath shadowPath = GetRoundedRect(shadowRect, 12))
                    using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                        e.Graphics.FillPath(shadowBrush, shadowPath);

                    using (SolidBrush brush = new SolidBrush(colorInputBg))
                        e.Graphics.FillPath(brush, path);

                    using (Pen pen = new Pen(Color.FromArgb(200, 210, 180), 1f))
                        e.Graphics.DrawPath(pen, path);
                }
            };
            return panel;
        }

        // НОВЫЙ МЕТОД: Создание кнопки на основе Label (вообще без рамок)
        private Label CreateLabelButton(string text, int topPosition, Color baseColor)
        {
            Label btn = new Label();
            btn.Text = text;
            btn.Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
            btn.Size = new Size(320, 58);
            btn.Location = new Point(50, topPosition);
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.BackColor = Color.Transparent;
            btn.TextAlign = ContentAlignment.MiddleCenter;

            bool isHovered = false;
            btn.MouseEnter += (s, e) => { isHovered = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { isHovered = false; btn.Invalidate(); };

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
                using (GraphicsPath path = GetRoundedRect(rect, 26))
                {
                    int shadowOffset = isHovered ? 5 : 3;
                    Rectangle shadowRect = new Rectangle(shadowOffset, shadowOffset, btn.Width - 1, btn.Height - 1);
                    using (GraphicsPath shadowPath = GetRoundedRect(shadowRect, 26))
                    using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(isHovered ? 100 : 60, 0, 0, 0)))
                        e.Graphics.FillPath(shadowBrush, shadowPath);

                    Color topColor = isHovered ? Lighten(baseColor, 25) : Lighten(baseColor, 10);
                    Color bottomColor = isHovered ? baseColor : Darken(baseColor, 20);
                    using (LinearGradientBrush brush = new LinearGradientBrush(rect, topColor, bottomColor, 90f))
                        e.Graphics.FillPath(brush, path);

                    using (Pen pen = new Pen(Color.FromArgb(80, 255, 255, 255), 1.2f))
                        e.Graphics.DrawPath(pen, path);

                    TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, rect, btn.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };

            return btn;
        }

        private void AddPlaceholder(TextBox tb, string placeholder)
        {
            tb.ForeColor = Color.Gray;
            tb.Text = placeholder;
            tb.Tag = placeholder;
            tb.Enter += (s, e) => { if (tb.Text == (string)tb.Tag) { tb.Text = ""; tb.ForeColor = colorTextDark; if (tb == passwordTextBox) tb.UseSystemPasswordChar = true; } };
            tb.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { if (tb == passwordTextBox) tb.UseSystemPasswordChar = false; tb.ForeColor = Color.Gray; tb.Text = (string)tb.Tag; } };
        }

        private void OpenRegisterForm()
        {
            Form regForm = new Form()
            {
                Text = "Регистрация",
                Size = new Size(440, 720),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = colorCream,
                Font = new Font("Segoe UI", 11),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Panel header = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = colorOlive };
            header.Paint += (s, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using (LinearGradientBrush brush = new LinearGradientBrush(header.ClientRectangle, colorOliveLight, colorOliveDark, 90f)) e.Graphics.FillRectangle(brush, header.ClientRectangle); };
            regForm.Controls.Add(header);

            Label lblIcon = new Label { Text = "🍽", Font = new Font("Segoe UI Emoji", 22), ForeColor = Color.White, AutoSize = false, Size = new Size(60, 50), Location = new Point(20, 25), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
            header.Controls.Add(lblIcon);
            Label lblTitle = new Label { Text = "Новый аккаунт", Font = new Font("Segoe UI Semibold", 17, FontStyle.Bold), ForeColor = Color.White, Location = new Point(90, 20), AutoSize = true, BackColor = Color.Transparent };
            header.Controls.Add(lblTitle);
            Label lblSub = new Label { Text = "Создайте учётную запись для входа", Font = new Font("Segoe UI Light", 9.5f), ForeColor = Color.FromArgb(220, 230, 200), Location = new Point(92, 52), AutoSize = true, BackColor = Color.Transparent };
            header.Controls.Add(lblSub);

            regForm.Controls.Add(new Label { Text = "👤  Имя", Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), ForeColor = colorOliveDark, Location = new Point(50, 115), AutoSize = true });
            Panel namePanel = CreateLightInputPanel(new Point(50, 145), new Size(155, 46));
            TextBox txtName = new TextBox { Font = new Font("Segoe UI", 12), Location = new Point(14, 10), Size = new Size(125, 26), BorderStyle = BorderStyle.None, BackColor = colorInputBg, ForeColor = colorTextDark };
            AddPlaceholderSimple(txtName, "Иван");
            namePanel.Controls.Add(txtName);
            regForm.Controls.Add(namePanel);

            regForm.Controls.Add(new Label { Text = "👤  Фамилия", Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), ForeColor = colorOliveDark, Location = new Point(235, 115), AutoSize = true });
            Panel surnamePanel = CreateLightInputPanel(new Point(235, 145), new Size(155, 46));
            TextBox txtSurname = new TextBox { Font = new Font("Segoe UI", 12), Location = new Point(14, 10), Size = new Size(125, 26), BorderStyle = BorderStyle.None, BackColor = colorInputBg, ForeColor = colorTextDark };
            AddPlaceholderSimple(txtSurname, "Иванов");
            surnamePanel.Controls.Add(txtSurname);
            regForm.Controls.Add(surnamePanel);

            regForm.Controls.Add(new Label { Text = "👤  Логин", Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), ForeColor = colorOliveDark, Location = new Point(50, 205), AutoSize = true });
            Panel userPanel = CreateLightInputPanel(new Point(50, 235), new Size(340, 46));
            TextBox txtUser = new TextBox { Font = new Font("Segoe UI", 12), Location = new Point(14, 10), Size = new Size(310, 26), BorderStyle = BorderStyle.None, BackColor = colorInputBg, ForeColor = colorTextDark };
            AddPlaceholderSimple(txtUser, "Придумайте логин");
            userPanel.Controls.Add(txtUser);
            regForm.Controls.Add(userPanel);

            regForm.Controls.Add(new Label { Text = "🔒  Пароль", Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), ForeColor = colorOliveDark, Location = new Point(50, 295), AutoSize = true });
            Panel passPanel = CreateLightInputPanel(new Point(50, 325), new Size(340, 46));
            TextBox txtPass = new TextBox { Font = new Font("Segoe UI", 12), Location = new Point(14, 10), Size = new Size(310, 26), UseSystemPasswordChar = true, BorderStyle = BorderStyle.None, BackColor = colorInputBg, ForeColor = colorTextDark };
            AddPlaceholderSimple(txtPass, "Минимум 4 символа");
            passPanel.Controls.Add(txtPass);
            regForm.Controls.Add(passPanel);

            regForm.Controls.Add(new Label { Text = "🗝  Ключ администратора", Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold), ForeColor = colorOliveDark, Location = new Point(50, 385), AutoSize = true });
            regForm.Controls.Add(new Label { Text = "только для регистрации админов", Font = new Font("Segoe UI Light", 8.5f), ForeColor = Color.FromArgb(130, 130, 120), Location = new Point(228, 388), AutoSize = true });
            Panel keyPanel = CreateLightInputPanel(new Point(50, 415), new Size(340, 46));
            TextBox txtKey = new TextBox { Font = new Font("Segoe UI", 12), Location = new Point(14, 10), Size = new Size(310, 26), BorderStyle = BorderStyle.None, BackColor = colorInputBg, ForeColor = colorTextDark };
            AddPlaceholderSimple(txtKey, "Оставьте пустым, если вы гость");
            keyPanel.Controls.Add(txtKey);
            regForm.Controls.Add(keyPanel);

            // Кнопка регистрации тоже делаем через Label
            Label btnSave = CreateLabelButton("Зарегистрироваться", 500, colorBrown);
            btnSave.Size = new Size(340, 52);
            btnSave.Location = new Point(50, 500);

            btnSave.Click += (s, e) =>
            {
                string name = txtName.Text.Trim();
                string surname = txtSurname.Text.Trim();
                string login = txtUser.Text.Trim();
                string password = txtPass.Text;
                string key = txtKey.Text.Trim();

                if (name == "Иван") name = "";
                if (surname == "Иванов") surname = "";
                if (login == "Придумайте логин") login = "";
                if (password == "Минимум 4 символа") password = "";
                if (key == "Оставьте пустым, если вы гость") key = "";

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(login) || password.Length < 4)
                {
                    ShowInlineError(regForm, "Заполните все поля (пароль от 4 символов)!");
                    return;
                }

                string role = (key == AdminKey) ? "Admin" : "User";
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO Users (Login, PasswordHash, Role, FirstName, LastName) VALUES (@login, @hash, @role, @name, @surname)";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", login);
                        command.Parameters.AddWithValue("@hash", passwordHash);
                        command.Parameters.AddWithValue("@role", role);
                        command.Parameters.AddWithValue("@name", name);
                        command.Parameters.AddWithValue("@surname", surname);
                        try
                        {
                            command.ExecuteNonQuery();
                            regForm.Close();
                            TransitionToMainMenu(login, role == "Admin");
                        }
                        catch (SqliteException)
                        {
                            ShowInlineError(regForm, "Этот логин уже занят!");
                        }
                    }
                }
            };

            regForm.Controls.Add(btnSave);
            regForm.ShowDialog();
        }

        private Panel CreateLightInputPanel(Point location, Size size)
        {
            Panel panel = new Panel { Location = location, Size = size, BackColor = Color.White };
            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using (GraphicsPath path = GetRoundedRect(rect, 12))
                {
                    using (SolidBrush brush = new SolidBrush(Color.White)) e.Graphics.FillPath(brush, path);
                    using (Pen pen = new Pen(Color.FromArgb(200, 210, 180), 1.2f)) e.Graphics.DrawPath(pen, path);
                }
            };
            return panel;
        }

        private void AddPlaceholderSimple(TextBox tb, string placeholder)
        {
            tb.ForeColor = Color.Gray;
            tb.Text = placeholder;
            tb.Tag = placeholder;
            tb.Enter += (s, e) => { if (tb.Text == (string)tb.Tag) { tb.Text = ""; tb.ForeColor = colorTextDark; } };
            tb.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { tb.ForeColor = Color.Gray; tb.Text = (string)tb.Tag; } };
        }

        private void ShowInlineError(Form form, string message)
        {
            Label error = new Label() { Text = "⚠  " + message, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(180, 50, 50), AutoSize = false, Size = new Size(340, 26), Location = new Point(50, 460), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(255, 235, 235) };
            form.Controls.Add(error);
            error.BringToFront();
            var timer = new Timer() { Interval = 3000 };
            timer.Tick += (s, e) => { error.Visible = false; timer.Stop(); timer.Dispose(); };
            timer.Start();
        }

        private void CreateDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = @"CREATE TABLE IF NOT EXISTS Users (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Login TEXT UNIQUE NOT NULL,
                                    PasswordHash TEXT NOT NULL,
                                    Role TEXT DEFAULT 'User',
                                    FirstName TEXT,
                                    LastName TEXT,
                                    Avatar BLOB
                                );";
                using (var command = new SqliteCommand(query, connection))
                    command.ExecuteNonQuery();

                try { using (var cmd = new SqliteCommand("ALTER TABLE Users ADD COLUMN Avatar BLOB;", connection)) cmd.ExecuteNonQuery(); } catch { }
            }
        }

        private void LoginButton_Click(string login, string password)
        {
            if (login == "Введите логин") login = "";
            if (password == "Введите пароль") password = "";

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ShowInlineError(this, "Заполните все поля!");
                return;
            }

            if (login == AdminLogin && password == AdminPassword) { TransitionToMainMenu(login, true); return; }
            if (login == GuestLogin && password == GuestPassword) { TransitionToMainMenu(login, false); return; }

            this.Cursor = Cursors.WaitCursor;
            Application.DoEvents();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT PasswordHash, Role FROM Users WHERE Login = @login";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", login);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedHash = reader["PasswordHash"].ToString();
                                string role = reader["Role"] != DBNull.Value ? reader["Role"].ToString() : "User";

                                if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                                    TransitionToMainMenu(login, role == "Admin");
                                else
                                    ShowInlineError(this, "Неверный пароль!");
                            }
                            else
                                ShowInlineError(this, "Пользователь не найден!");
                        }
                    }
                }
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void TransitionToMainMenu(string login, bool isAdmin)
        {
            Point currentPos = this.Location;
            MainMenu menu = new MainMenu(login, isAdmin);
            menu.StartPosition = FormStartPosition.Manual;
            menu.Location = currentPos;
            menu.Size = this.Size;
            menu.Opacity = 0;
            menu.Show();
            this.Hide();

            var timer = new Timer() { Interval = 15 };
            timer.Tick += (s, e) =>
            {
                menu.Opacity += 0.08;
                if (menu.Opacity >= 1.0) { menu.Opacity = 1.0; timer.Stop(); timer.Dispose(); }
            };
            timer.Start();
        }

        private Color Lighten(Color c, int amount) => Color.FromArgb(Math.Min(255, c.R + amount), Math.Min(255, c.G + amount), Math.Min(255, c.B + amount));
        private Color Darken(Color c, int amount) => Color.FromArgb(Math.Max(0, c.R - amount), Math.Max(0, c.G - amount), Math.Max(0, c.B - amount));

        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}