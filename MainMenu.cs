using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace Restoran
{
    public partial class MainMenu : Form
    {
        Color colorOlive = Color.FromArgb(99, 107, 47);
        Color colorOliveDark = Color.FromArgb(72, 79, 32);
        Color colorOliveLight = Color.FromArgb(130, 140, 70);
        Color colorBrown = Color.FromArgb(139, 90, 43);
        Color colorBrownDark = Color.FromArgb(110, 70, 30);
        Color colorCream = Color.FromArgb(245, 243, 235);
        Color colorCard = Color.White;
        Color colorTextDark = Color.FromArgb(50, 50, 40);
        Color colorTextMuted = Color.FromArgb(120, 120, 110);

        private string IMG_1, IMG_2, IMG_3, IMG_4, IMG_5;
        private readonly bool isAdmin;
        private readonly string currentLogin;

        private Panel contentPanel;
        private Button cartFloatingButton;
        private Label cartBadge;
        private Button activeTabButton;

        private List<(int Id, string Name, double Price)> cart = new List<(int, string, double)>();

        string userDb = "Data Source=restaurant.db";
        string menuDb = "Data Source=menu.db";

        private readonly Dictionary<string, string> categoryEmoji = new Dictionary<string, string>
        {
            { "Супы", "🍲" }, { "Горячее", "🍖" }, { "Закуски", "🥗" },
            { "Десерты", "🍰" }, { "Напитки", "🥤" }
        };

        private Timer slideTimer;
        private Panel slideHost;
        private int currentSlide = 0;
        private string[] slideImages;
        private Panel[] slideDots;
        private Label slideCaption;

        public MainMenu(string login, bool isAdmin)
        {
            InitializeComponent();
            this.currentLogin = login;
            this.isAdmin = isAdmin;

            this.Text = isAdmin ? "Ресторан Insane — Главное меню (Администратор)" : "Ресторан Insane — Главное меню";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1250, 880);
            this.MinimumSize = new Size(1000, 700);
            this.BackColor = colorCream;
            this.Font = new Font("Segoe UI", 11);
            this.DoubleBuffered = true;

            InitImages();
            slideImages = new[] { IMG_1, IMG_2, IMG_3, IMG_4 };

            CreateDatabases();
            SetupUI();
            ShowHome();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void InitImages()
        {
            IMG_1 = FindImage("1", "изображение-1", "image-1", "фото-1", "photo-1", "IMG_1", "img1");
            IMG_2 = FindImage("2", "изображение-2", "image-2", "фото-2", "photo-2", "IMG_2", "img2");
            IMG_3 = FindImage("3", "изображение-3", "image-3", "фото-3", "photo-3", "IMG_3", "img3");
            IMG_4 = FindImage("4", "изображение-4", "image-4", "фото-4", "photo-4", "IMG_4", "img4");
            IMG_5 = FindImage("5", "изображение-5", "image-5", "фото-5", "photo-5", "QR", "qr", "qr-code", "QRCode");
        }

        private string FindImage(params string[] baseNames)
        {
            string exeDir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            string workDir = Environment.CurrentDirectory;

            var folders = new List<string>
            {
                exeDir, workDir,
                System.IO.Path.Combine(exeDir, "images"),
                System.IO.Path.Combine(exeDir, "Images"),
                System.IO.Path.GetFullPath(System.IO.Path.Combine(exeDir, @"..\..")),
                System.IO.Path.GetFullPath(System.IO.Path.Combine(exeDir, @"..\..\images"))
            };

            string[] extensions = { ".jpg", ".jpeg", ".jfif", ".png", ".bmp", ".gif", ".webp" };

            foreach (var folder in folders)
            {
                if (string.IsNullOrEmpty(folder) || !System.IO.Directory.Exists(folder)) continue;
                foreach (var baseName in baseNames)
                    foreach (var ext in extensions)
                    {
                        string path = System.IO.Path.Combine(folder, baseName + ext);
                        if (System.IO.File.Exists(path)) return path;
                    }
            }
            return baseNames[0] + ".jpg";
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

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label { Text = text, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(x, y), BackColor = Color.Transparent };
        }

        private TextBox MakeTextBox(Point location, Size size)
        {
            return new TextBox { Font = new Font("Segoe UI", 12), Location = location, Size = size, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
        }

        private Button MakePrimaryButton(string text, Point location, Size size)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = location,
                Size = size,
                FlatStyle = FlatStyle.Flat,
                BackColor = colorBrown,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = colorBrown;
            btn.FlatAppearance.MouseDownBackColor = colorBrownDark;

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(1, 1, btn.Width - 2, btn.Height - 2);
                using (var path = GetRoundedRect(rect, 18))
                using (var brush = new SolidBrush(btn.BackColor))
                    e.Graphics.FillPath(brush, path);

                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            btn.SizeChanged += (s, e) =>
            {
                if (btn.Width > 10 && btn.Height > 10)
                    using (var path = GetRoundedRect(new Rectangle(0, 0, btn.Width, btn.Height), 18))
                        btn.Region = new Region(path);
            };

            if (size.Width > 10 && size.Height > 10)
                using (var path = GetRoundedRect(new Rectangle(0, 0, size.Width, size.Height), 18))
                    btn.Region = new Region(path);

            return btn;
        }

        private enum ToastType { Success, Warning, Error }

        private void ShowToast(string message, ToastType type = ToastType.Success)
        {
            Color bg; string icon;
            switch (type)
            {
                case ToastType.Success: bg = Color.FromArgb(76, 140, 74); icon = "✓"; break;
                case ToastType.Warning: bg = Color.FromArgb(200, 150, 40); icon = "!"; break;
                default: bg = Color.FromArgb(180, 60, 60); icon = "✕"; break;
            }

            Form toast = new Form { FormBorderStyle = FormBorderStyle.None, StartPosition = FormStartPosition.Manual, Size = new Size(360, 60), BackColor = bg, ShowInTaskbar = false, TopMost = true };
            toast.Location = new Point(this.Location.X + (this.Width - toast.Width) / 2, this.Location.Y + this.Height - toast.Height - 40);

            Label lbl = new Label { Text = $"{icon}   {message}", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
            toast.Controls.Add(lbl);
            toast.Show(this);

            var timer = new Timer { Interval = 2500 };
            timer.Tick += (s, e) => { toast.Close(); timer.Stop(); timer.Dispose(); };
            timer.Start();
        }

        private void SetupUI()
        {
            Panel topMenu = new Panel { Height = 78, Dock = DockStyle.Top };
            topMenu.Paint += (s, e) => { using (var brush = new LinearGradientBrush(topMenu.ClientRectangle, colorOliveLight, colorOliveDark, 0f)) e.Graphics.FillRectangle(brush, topMenu.ClientRectangle); };
            this.Controls.Add(topMenu);

            Button btnBack = new Button
            {
                Text = "←",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Size = new Size(44, 44),
                Location = new Point(15, 17),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255);
            btnBack.Click += (s, e) =>
            {
                Application.Restart();
                Environment.Exit(0);
            };
            topMenu.Controls.Add(btnBack);

            Label logo = new Label { Text = "🍽  INSANE", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(70, 22), BackColor = Color.Transparent };
            topMenu.Controls.Add(logo);

            int x = 220;
            CreateTopButton(topMenu, "👤 Профиль", x, 120, () =>
            {
                ProfileForm profile = new ProfileForm(currentLogin, isAdmin);
                profile.ShowDialog();
            }); x += 130;

            CreateTopButton(topMenu, "Главная", x, 100, () => ShowHome()); x += 110;
            CreateTopButton(topMenu, "Меню", x, 100, () => ShowMenu()); x += 110;
            CreateTopButton(topMenu, "Бронь", x, 100, () => ShowBooking()); x += 110;
            CreateTopButton(topMenu, "Контакты", x, 120, () => ShowContacts()); x += 130;

            if (isAdmin)
            {
                CreateTopButton(topMenu, "Сотрудники", x, 125, () => ShowStaff()); x += 130;
                CreateTopButton(topMenu, "Чеки", x, 100, () => ShowReceipts()); x += 110;
                CreateTopButton(topMenu, "Прибыль", x, 130, () => ShowProfit()); x += 140;
            }
            else
            {
                CreateTopButton(topMenu, "Отзывы", x, 110, () => ShowReviews());
            }

            contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = colorCream, AutoScroll = true };
            this.Controls.Add(contentPanel);
            contentPanel.BringToFront();
            topMenu.SendToBack();

            cartFloatingButton = new Button
            {
                Text = "",
                Size = new Size(70, 70),
                Location = new Point(this.ClientSize.Width - 100, this.ClientSize.Height - 180),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorBrown,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Visible = false,
                TabStop = false
            };
            cartFloatingButton.FlatAppearance.BorderSize = 0;
            cartFloatingButton.FlatAppearance.MouseOverBackColor = colorBrown;
            cartFloatingButton.FlatAppearance.MouseDownBackColor = colorBrownDark;
            cartFloatingButton.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, cartFloatingButton.Width - 1, cartFloatingButton.Height - 1), 35))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(50, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(3, 4, cartFloatingButton.Width - 1, cartFloatingButton.Height - 1), 35))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(colorBrown))
                        e.Graphics.FillPath(brush, path);
                }
                using (var iconFont = new Font("Segoe UI Emoji", 22))
                    TextRenderer.DrawText(e.Graphics, "🛒", iconFont, new Rectangle(0, 0, cartFloatingButton.Width, cartFloatingButton.Height), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            cartFloatingButton.Click += (s, e) => OpenCartDialog();
            this.Controls.Add(cartFloatingButton);
            cartFloatingButton.BringToFront();

            cartBadge = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(22, 22),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false,
                Enabled = false
            };
            cartBadge.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, cartBadge.Width - 1, cartBadge.Height - 1), 11))
                {
                    using (var brush = new SolidBrush(Color.FromArgb(220, 60, 60)))
                        e.Graphics.FillPath(brush, path);
                    cartBadge.Region = new Region(path);
                }
            };
            this.Controls.Add(cartBadge);
            cartBadge.BringToFront();

            this.Resize += (s, e) => RepositionFloatingCart();
        }

        private void RepositionFloatingCart()
        {
            if (cartFloatingButton == null) return;
            int x = this.ClientSize.Width - cartFloatingButton.Width - 30;
            int y = this.ClientSize.Height - cartFloatingButton.Height - 110;
            if (x < 10) x = 10;
            if (y < 10) y = 10;
            cartFloatingButton.Location = new Point(x, y);
            if (cartBadge != null)
            {
                cartBadge.Location = new Point(cartFloatingButton.Right - 22, cartFloatingButton.Top - 6);
                cartBadge.Enabled = false;
                cartBadge.BringToFront();
            }
        }

        private void CreateTopButton(Panel parent, string text, int x, int width, Action onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(width, 44),
                Location = new Point(x, 17),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 255, 255, 255);
            btn.Click += (s, e) => { SetActiveTab(btn); onClick(); };
            parent.Controls.Add(btn);
        }

        private void SetActiveTab(Button btn)
        {
            if (activeTabButton != null && activeTabButton != btn)
            {
                activeTabButton.BackColor = Color.Transparent;
                activeTabButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255);
            }
            activeTabButton = btn;
            btn.BackColor = Color.FromArgb(35, 255, 255, 255);
            btn.FlatAppearance.MouseOverBackColor = btn.BackColor;
        }

        private void ShowHome()
        {
            if (cartFloatingButton != null) cartFloatingButton.Visible = false;
            if (cartBadge != null) cartBadge.Visible = false;
            StopSlider();
            contentPanel.Controls.Clear();

            Label title = new Label { Text = "Добро пожаловать в Insane!", Font = new Font("Segoe UI", 26, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(30, 15), BackColor = Color.Transparent };
            contentPanel.Controls.Add(title);
            Label sub = new Label { Text = "Изысканная кухня, авторские блюда и безупречный сервис", Font = new Font("Segoe UI", 11), ForeColor = colorTextMuted, AutoSize = true, Location = new Point(32, 58), BackColor = Color.Transparent };
            contentPanel.Controls.Add(sub);

            const int SLIDER_SIZE = 480, GAP = 30, LEFT_X = 30, TOP_Y = 100;

            slideHost = new Panel { Size = new Size(SLIDER_SIZE, SLIDER_SIZE), Location = new Point(LEFT_X, TOP_Y), BackColor = Color.FromArgb(230, 228, 220) };
            slideHost.Paint += SliderPaint;
            contentPanel.Controls.Add(slideHost);

            var btnPrev = MakeSliderArrow("‹", new Point(15, (SLIDER_SIZE - 60) / 2));
            btnPrev.Click += (s, e) => { StopSlider(); ChangeSlide(-1); StartSlider(); };
            slideHost.Controls.Add(btnPrev);
            var btnNext = MakeSliderArrow("›", new Point(SLIDER_SIZE - 75, (SLIDER_SIZE - 60) / 2));
            btnNext.Click += (s, e) => { StopSlider(); ChangeSlide(1); StartSlider(); };
            slideHost.Controls.Add(btnNext);

            slideCaption = new Label { Text = "", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, AutoSize = false, Size = new Size(SLIDER_SIZE - 100, 40), Location = new Point(50, SLIDER_SIZE - 55), TextAlign = ContentAlignment.MiddleLeft };
            slideHost.Controls.Add(slideCaption);

            slideDots = new Panel[slideImages.Length];
            int dotSize = 12, totalDotsWidth = slideImages.Length * (dotSize + 10), dotStartX = (SLIDER_SIZE - totalDotsWidth) / 2;
            for (int i = 0; i < slideImages.Length; i++)
            {
                int idx = i;
                var dot = new Panel { Size = new Size(dotSize, dotSize), Location = new Point(dotStartX + i * (dotSize + 10), SLIDER_SIZE - 25), BackColor = Color.White, Cursor = Cursors.Hand };
                dot.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var path = GetRoundedRect(new Rectangle(0, 0, dot.Width - 1, dot.Height - 1), dotSize / 2))
                    using (var brush = new SolidBrush(idx == currentSlide ? colorBrown : Color.FromArgb(180, 255, 255, 255)))
                        e.Graphics.FillPath(brush, path);
                };
                dot.Click += (s, e) => { StopSlider(); currentSlide = idx; slideHost.Invalidate(); UpdateDots(); StartSlider(); };
                slideHost.Controls.Add(dot);
                slideDots[i] = dot;
            }

            int infoX = LEFT_X + SLIDER_SIZE + GAP;
            int infoW = 1180 - SLIDER_SIZE - GAP;
            if (infoW < 400) infoW = 400;

            var infoCard = new Panel { Size = new Size(infoW, SLIDER_SIZE), Location = new Point(infoX, TOP_Y), BackColor = Color.White };
            infoCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, infoCard.Width - 1, infoCard.Height - 1), 24))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(4, 5, infoCard.Width - 1, infoCard.Height - 1), 24))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(infoCard.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };
            contentPanel.Controls.Add(infoCard);

            Label infoTitle = new Label { Text = "О ресторане Insane", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = false, Size = new Size(infoW - 60, 40), Location = new Point(30, 20), BackColor = Color.Transparent };
            infoCard.Controls.Add(infoTitle);
            var divider = new Panel { Size = new Size(infoW - 60, 2), Location = new Point(30, 60), BackColor = Color.FromArgb(230, 225, 210) };
            infoCard.Controls.Add(divider);

            Label infoText = new Label
            {
                Text = "Ресторан Insane — это место, где встречаются традиции и современность. Мы готовим из свежих продуктов, каждый день создаём новые блюда и стараемся, чтобы каждый гость чувствовал себя особенным. Уютные залы, приветливый персонал, авторская кухня и большая винная карта — всё для того, чтобы ваш вечер стал незабываемым.",
                Font = new Font("Segoe UI", 10),
                ForeColor = colorTextDark,
                AutoSize = false,
                Size = new Size(infoW - 60, 100),
                Location = new Point(30, 75),
                BackColor = Color.Transparent
            };
            infoCard.Controls.Add(infoText);

            Label whyTitle = new Label { Text = "Почему выбирают нас", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = colorBrown, AutoSize = false, Size = new Size(infoW - 60, 30), Location = new Point(30, 185), BackColor = Color.Transparent };
            infoCard.Controls.Add(whyTitle);

            string[,] features = new string[,] { { "🍳", "Свежие продукты" }, { "👨‍🍳", "Опытные повара" }, { "🍷", "Винная карта" }, { "⭐", "Более 5 лет" }, { "🚚", "Быстрая доставка" }, { "💳", "Удобная оплата" } };
            int fStartY = 220, fColWidth = (infoW - 60) / 2;
            for (int i = 0; i < features.GetLength(0); i++)
            {
                int col = i % 2, row = i / 2, fx = 30 + col * (fColWidth + 15), fy = fStartY + row * 55;
                infoCard.Controls.Add(new Label { Text = features[i, 0], Font = new Font("Segoe UI Emoji", 16), AutoSize = false, Size = new Size(36, 36), Location = new Point(fx, fy), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
                infoCard.Controls.Add(new Label { Text = features[i, 1], Font = new Font("Segoe UI", 10), ForeColor = colorTextDark, AutoSize = false, Size = new Size(fColWidth - 45, 30), Location = new Point(fx + 40, fy + 3), BackColor = Color.Transparent });
            }

            var btnBook = MakePrimaryButton("Забронировать столик", new Point(30, SLIDER_SIZE - 65), new Size(infoW - 60, 50));
            btnBook.Click += (s, e) => ShowBooking();
            infoCard.Controls.Add(btnBook);

            StartSlider();
            ChangeSlide(0);
        }

        private Button MakeSliderArrow(string arrow, Point location)
        {
            Button b = new Button { Text = arrow, Font = new Font("Segoe UI", 20, FontStyle.Bold), Size = new Size(55, 55), Location = location, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(150, 0, 0, 0), ForeColor = Color.White, Cursor = Cursors.Hand, TabStop = false };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 0, 0, 0);
            b.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, b.Width - 1, b.Height - 1), 27))
                using (var brush = new SolidBrush(b.BackColor))
                    e.Graphics.FillPath(brush, path);
                TextRenderer.DrawText(e.Graphics, b.Text, b.Font, new Rectangle(0, 0, b.Width, b.Height), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            return b;
        }

        private void SliderPaint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = GetRoundedRect(new Rectangle(0, 0, slideHost.Width - 1, slideHost.Height - 1), 24))
            {
                e.Graphics.SetClip(path);
                try
                {
                    string imgPath = slideImages[currentSlide];
                    if (System.IO.File.Exists(imgPath))
                    {
                        using (var img = Image.FromFile(imgPath))
                            e.Graphics.DrawImage(img, new Rectangle(0, 0, slideHost.Width, slideHost.Height));
                    }
                    else
                    {
                        using (var b = new SolidBrush(Color.FromArgb(180, 180, 170))) e.Graphics.FillPath(b, path);
                        TextRenderer.DrawText(e.Graphics, $"Фото не найдено: {System.IO.Path.GetFileName(imgPath)}", new Font("Segoe UI", 11), new Rectangle(20, 0, slideHost.Width - 40, slideHost.Height), Color.DarkSlateGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                }
                catch { }

                using (var grad = new LinearGradientBrush(new Rectangle(0, slideHost.Height - 100, slideHost.Width, 100), Color.FromArgb(0, 0, 0, 0), Color.FromArgb(180, 0, 0, 0), 90f))
                    e.Graphics.FillRectangle(grad, 0, slideHost.Height - 100, slideHost.Width, 100);

                e.Graphics.ResetClip();
                using (var pen = new Pen(Color.FromArgb(40, 0, 0, 0), 1))
                    e.Graphics.DrawPath(pen, path);
            }
            if (slideCaption != null) slideCaption.Text = $"Фото {currentSlide + 1} из {slideImages.Length}";
        }

        private void StartSlider() { StopSlider(); slideTimer = new Timer { Interval = 4000 }; slideTimer.Tick += (s, e) => ChangeSlide(1); slideTimer.Start(); }
        private void StopSlider() { if (slideTimer != null) { slideTimer.Stop(); slideTimer.Dispose(); slideTimer = null; } }
        private void ChangeSlide(int delta) { if (slideHost == null || slideImages == null) return; currentSlide = (currentSlide + delta + slideImages.Length) % slideImages.Length; slideHost.Invalidate(); UpdateDots(); }
        private void UpdateDots() { if (slideDots == null) return; for (int i = 0; i < slideDots.Length; i++) slideDots[i].Invalidate(); }

        private void ShowMenu()
        {
            StopSlider();
            contentPanel.Controls.Clear();
            if (cartFloatingButton != null) { cartFloatingButton.Visible = true; cartFloatingButton.Enabled = true; cartFloatingButton.BringToFront(); }
            UpdateCartBadge();
            RepositionFloatingCart();

            Label title = new Label { Text = "Наше меню", Font = new Font("Segoe UI", 26, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(30, 25), BackColor = Color.Transparent };
            contentPanel.Controls.Add(title);
            Label sub = new Label { Text = "Выберите блюда — они появятся в корзине справа", Font = new Font("Segoe UI", 11), ForeColor = colorTextMuted, AutoSize = true, Location = new Point(32, 68), BackColor = Color.Transparent };
            contentPanel.Controls.Add(sub);

            const int CARD_W = 250;
            const int CARD_H = 110;
            const int CARD_MARGIN = 6;
            const int COLS = 4;
            int gridWidth = COLS * (CARD_W + CARD_MARGIN * 2);

            int yOffset = 110;

            using (var connection = new SqliteConnection(menuDb))
            {
                connection.Open();
                var categories = new List<string>();
                using (var cmd = new SqliteCommand("SELECT DISTINCT Category FROM Dishes", connection))
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read()) categories.Add(reader["Category"].ToString());

                foreach (string category in categories)
                {
                    string emoji = categoryEmoji.ContainsKey(category) ? categoryEmoji[category] : "🍴";
                    Label catLabel = new Label { Text = $"{emoji}   {category}", Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = colorBrown, AutoSize = true, Location = new Point(30, yOffset), BackColor = Color.Transparent };
                    contentPanel.Controls.Add(catLabel);
                    yOffset += 40;

                    var dishes = new List<(int Id, string Name, double Price)>();
                    using (var cmd = new SqliteCommand("SELECT Id, Name, Price FROM Dishes WHERE Category=@cat", connection))
                    {
                        cmd.Parameters.AddWithValue("@cat", category);
                        using (var reader = cmd.ExecuteReader())
                            while (reader.Read())
                                dishes.Add((Convert.ToInt32(reader["Id"]), reader["Name"].ToString(), Convert.ToDouble(reader["Price"])));
                    }

                    int rows = (dishes.Count + COLS - 1) / COLS;
                    if (rows < 1) rows = 1;

                    var grid = new TableLayoutPanel
                    {
                        Location = new Point(30, yOffset),
                        Size = new Size(gridWidth, rows * (CARD_H + CARD_MARGIN * 2)),
                        ColumnCount = COLS,
                        RowCount = rows,
                        BackColor = Color.Transparent,
                        CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
                        Margin = new Padding(0),
                        Padding = new Padding(0)
                    };
                    for (int c = 0; c < COLS; c++)
                        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, CARD_W + CARD_MARGIN * 2));
                    for (int r = 0; r < rows; r++)
                        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, CARD_H + CARD_MARGIN * 2));

                    for (int i = 0; i < dishes.Count; i++)
                    {
                        var d = dishes[i];
                        var card = CreateDishCard(d.Id, d.Name, d.Price);
                        card.Anchor = AnchorStyles.None;
                        grid.Controls.Add(card, i % COLS, i / COLS);
                    }

                    contentPanel.Controls.Add(grid);
                    yOffset += grid.Height + 15;
                }
            }
        }

        private Panel CreateDishCard(int id, string name, double price)
        {
            const int CARD_W = 250;
            const int CARD_H = 110;

            var card = new Panel { Size = new Size(CARD_W, CARD_H), BackColor = Color.White, Margin = new Padding(6) };
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 16))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(3, 4, card.Width - 1, card.Height - 1), 16))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(card.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };

            Label lblName = new Label
            {
                Text = name,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = colorTextDark,
                AutoSize = false,
                Size = new Size(CARD_W - 24, 36),
                Location = new Point(12, 10),
                BackColor = Color.Transparent,
                AutoEllipsis = true
            };
            card.Controls.Add(lblName);

            Label lblPrice = new Label
            {
                Text = $"{price:F2} BYN",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = colorBrown,
                AutoSize = true,
                Location = new Point(12, 68),
                BackColor = Color.Transparent
            };
            card.Controls.Add(lblPrice);

            Button btnOrder = new Button
            {
                Text = "+ В корзину",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(100, 32),
                Location = new Point(CARD_W - 112, 64),
                FlatStyle = FlatStyle.Flat,
                BackColor = colorOlive,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnOrder.FlatAppearance.BorderSize = 0;
            btnOrder.FlatAppearance.MouseOverBackColor = colorOliveLight;
            btnOrder.FlatAppearance.MouseDownBackColor = colorOliveDark;
            btnOrder.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, btnOrder.Width - 1, btnOrder.Height - 1), 10))
                {
                    using (var brush = new SolidBrush(btnOrder.BackColor)) e.Graphics.FillPath(brush, path);
                    btnOrder.Region = new Region(path);
                }
                TextRenderer.DrawText(e.Graphics, btnOrder.Text, btnOrder.Font, new Rectangle(0, 0, btnOrder.Width, btnOrder.Height), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            btnOrder.Click += (s, e) => { cart.Add((id, name, price)); UpdateCartBadge(); ShowToast($"«{name}» добавлено", ToastType.Success); };
            card.Controls.Add(btnOrder);

            return card;
        }

        private void UpdateCartBadge()
        {
            if (cartBadge == null) return;
            if (cart.Count > 0) { cartBadge.Text = cart.Count.ToString(); cartBadge.Visible = true; cartBadge.Location = new Point(cartFloatingButton.Right - 22, cartFloatingButton.Top - 6); }
            else cartBadge.Visible = false;
        }

        private void OpenCartDialog()
        {
            try
            {
                Form cartForm = new Form { Text = "Ваша корзина", Size = new Size(560, 730), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = colorCream, Font = new Font("Segoe UI", 11), TopMost = true };

                Panel header = new Panel { Dock = DockStyle.Top, Height = 80 };
                header.Paint += (s, e) => { using (var brush = new LinearGradientBrush(header.ClientRectangle, colorOliveLight, colorOliveDark, 0f)) e.Graphics.FillRectangle(brush, header.ClientRectangle); };
                cartForm.Controls.Add(header);

                Label headerTitle = new Label { Text = "🛒   Ваша корзина", Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(20, 25), BackColor = Color.Transparent };
                header.Controls.Add(headerTitle);

                var listPanel = new FlowLayoutPanel { Location = new Point(20, 100), Size = new Size(505, 380), AutoScroll = true, BackColor = Color.White, Padding = new Padding(8) };
                listPanel.Paint += (s, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using (var path = GetRoundedRect(new Rectangle(0, 0, listPanel.Width - 1, listPanel.Height - 1), 12)) using (var pen = new Pen(Color.FromArgb(220, 215, 200), 1.2f)) e.Graphics.DrawPath(pen, path); };
                cartForm.Controls.Add(listPanel);

                Label lblEmpty = new Label { Text = "Корзина пуста", Font = new Font("Segoe UI", 12, FontStyle.Italic), ForeColor = colorTextMuted, AutoSize = false, Size = new Size(480, 60), Location = new Point(0, 150), TextAlign = ContentAlignment.MiddleCenter, Visible = cart.Count == 0 };
                listPanel.Controls.Add(lblEmpty);

                Label totalLabel = new Label { Text = "Итого: 0.00 BYN", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = colorBrown, AutoSize = false, Size = new Size(505, 40), Location = new Point(20, 490), TextAlign = ContentAlignment.MiddleRight };
                cartForm.Controls.Add(totalLabel);

                Label lblPay = new Label { Text = "Способ оплаты:", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(20, 540), BackColor = Color.Transparent };
                cartForm.Controls.Add(lblPay);

                ComboBox cmbPayment = new ComboBox { Font = new Font("Segoe UI", 11), Location = new Point(150, 537), Size = new Size(180, 30), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White };
                cmbPayment.Items.Add("Наличные"); cmbPayment.Items.Add("Безналичные"); cmbPayment.SelectedIndex = 0;
                cartForm.Controls.Add(cmbPayment);

                Action refresh = null;
                refresh = () =>
                {
                    listPanel.SuspendLayout();
                    for (int i = listPanel.Controls.Count - 1; i >= 0; i--) if (listPanel.Controls[i] != lblEmpty) listPanel.Controls.RemoveAt(i);
                    listPanel.ResumeLayout();
                    double total = 0;
                    foreach (var item in cart.ToArray())
                    {
                        var captured = item; total += item.Price;
                        var row = new Panel { Size = new Size(480, 60), BackColor = Color.FromArgb(250, 247, 240), Margin = new Padding(3) };
                        row.Paint += (s, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using (var path = GetRoundedRect(new Rectangle(0, 0, row.Width - 1, row.Height - 1), 10)) using (var brush = new SolidBrush(row.BackColor)) e.Graphics.FillPath(brush, path); };
                        Label nameLbl = new Label { Text = item.Name, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = colorTextDark, AutoSize = false, Size = new Size(280, 22), Location = new Point(15, 8), BackColor = Color.Transparent, AutoEllipsis = true };
                        row.Controls.Add(nameLbl);
                        Label priceLbl = new Label { Text = $"{item.Price:F2} BYN", Font = new Font("Segoe UI", 10), ForeColor = colorBrown, AutoSize = false, Size = new Size(280, 20), Location = new Point(15, 30), BackColor = Color.Transparent };
                        row.Controls.Add(priceLbl);
                        Button delBtn = new Button { Text = "✕ Удалить", Font = new Font("Segoe UI", 9, FontStyle.Bold), Size = new Size(100, 34), Location = new Point(365, 13), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(230, 100, 90), ForeColor = Color.White, Cursor = Cursors.Hand, TabStop = false };
                        delBtn.FlatAppearance.BorderSize = 0;
                        delBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(210, 70, 60);
                        delBtn.Click += (s, e) => { cart.Remove(captured); UpdateCartBadge(); refresh(); };
                        row.Controls.Add(delBtn);
                        listPanel.Controls.Add(row);
                    }
                    lblEmpty.Visible = cart.Count == 0;
                    totalLabel.Text = $"Итого: {total:F2} BYN";
                };
                refresh();

                var btnCheckout = MakePrimaryButton("Оформить заказ", new Point(20, 590), new Size(505, 55));
                btnCheckout.Click += (s, e) =>
                {
                    if (cart.Count == 0) { ShowToast("Корзина пуста!", ToastType.Warning); return; }
                    double total = 0; foreach (var it in cart) total += it.Price;
                    int orderNumber = new Random().Next(1000, 9999);
                    string payment = cmbPayment.SelectedItem.ToString();
                    using (var connection = new SqliteConnection(userDb))
                    {
                        connection.Open();
                        string query = "INSERT INTO Orders (Login, OrderNumber, OrderDate, TotalAmount, PaymentMethod) VALUES (@login, @num, @date, @amount, @pay)";
                        using (var command = new SqliteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@login", currentLogin);
                            command.Parameters.AddWithValue("@num", orderNumber);
                            command.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            command.Parameters.AddWithValue("@amount", total);
                            command.Parameters.AddWithValue("@pay", payment);
                            command.ExecuteNonQuery();
                        }
                        foreach (var it in cart)
                        {
                            using (var command = new SqliteCommand("INSERT INTO OrderItems (OrderNumber, DishName, Price) VALUES (@num, @name, @price)", connection))
                            {
                                command.Parameters.AddWithValue("@num", orderNumber);
                                command.Parameters.AddWithValue("@name", it.Name);
                                command.Parameters.AddWithValue("@price", it.Price);
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                    cart.Clear(); UpdateCartBadge(); refresh(); cartForm.Close();
                    ShowOrderResult(orderNumber, total);
                };
                cartForm.Controls.Add(btnCheckout);
                cartForm.ShowDialog(this);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка корзины:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ShowOrderResult(int orderNumber, double total)
        {
            Form resultForm = new Form { Text = "Заказ оформлен", Size = new Size(440, 340), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = colorCream, Font = new Font("Segoe UI", 11), TopMost = true };
            Panel header = new Panel { Dock = DockStyle.Top, Height = 90 };
            header.Paint += (s, e) => { using (var brush = new LinearGradientBrush(header.ClientRectangle, colorOliveLight, colorOliveDark, 0f)) e.Graphics.FillRectangle(brush, header.ClientRectangle); };
            resultForm.Controls.Add(header);
            resultForm.Controls.Add(new Label { Text = "✓   Заказ оформлен", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(20, 30), BackColor = Color.Transparent });
            resultForm.Controls.Add(new Label { Text = $"Номер заказа:  №{orderNumber}", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = colorBrown, AutoSize = false, Size = new Size(400, 50), Location = new Point(20, 120), TextAlign = ContentAlignment.MiddleCenter });
            resultForm.Controls.Add(new Label { Text = $"Сумма: {total:F2} BYN", Font = new Font("Segoe UI", 14), ForeColor = colorTextDark, AutoSize = false, Size = new Size(400, 30), Location = new Point(20, 180), TextAlign = ContentAlignment.MiddleCenter });
            var btnOk = MakePrimaryButton("ОК", new Point(20, 240), new Size(400, 55));
            btnOk.Click += (s, e) => resultForm.Close();
            resultForm.Controls.Add(btnOk);
            resultForm.AcceptButton = btnOk;
            resultForm.ShowDialog(this);
        }

        private void ShowBooking()
        {
            StopSlider();
            if (cartFloatingButton != null) cartFloatingButton.Visible = false;
            if (cartBadge != null) cartBadge.Visible = false;
            contentPanel.Controls.Clear();

            Label title = new Label { Text = "Бронирование столика", Font = new Font("Segoe UI", 26, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(30, 25), BackColor = Color.Transparent };
            contentPanel.Controls.Add(title);
            Label sub = new Label { Text = "Оставьте данные — мы зарезервируем лучший столик", Font = new Font("Segoe UI", 11), ForeColor = colorTextMuted, AutoSize = true, Location = new Point(32, 68), BackColor = Color.Transparent };
            contentPanel.Controls.Add(sub);

            int containerW = 1040, containerH = 470, startX = (contentPanel.Width - containerW) / 2, startY = 110;
            if (startX < 20) startX = 20;

            var formCard = new Panel { Size = new Size(620, containerH), Location = new Point(startX, startY), BackColor = Color.White };
            formCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, formCard.Width - 1, formCard.Height - 1), 24))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(4, 5, formCard.Width - 1, formCard.Height - 1), 24))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(formCard.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };
            contentPanel.Controls.Add(formCard);

            int fx = 35, fy = 25;
            formCard.Controls.Add(MakeLabel("Имя и фамилия", fx, fy)); fy += 24;
            var txtName = MakeTextBox(new Point(fx, fy), new Size(550, 32)); formCard.Controls.Add(txtName); fy += 50;

            formCard.Controls.Add(MakeLabel("Телефон", fx, fy)); fy += 24;
            var txtPhone = MakeTextBox(new Point(fx, fy), new Size(550, 32)); formCard.Controls.Add(txtPhone); fy += 50;

            formCard.Controls.Add(MakeLabel("Дата", fx, fy)); fy += 24;
            var dtpDate = new DateTimePicker { Font = new Font("Segoe UI", 11), Location = new Point(fx, fy), Size = new Size(265, 32), Format = DateTimePickerFormat.Long };
            formCard.Controls.Add(dtpDate);
            formCard.Controls.Add(MakeLabel("Время", fx + 285, fy - 24));
            var dtpTime = new DateTimePicker { Font = new Font("Segoe UI", 11), Location = new Point(fx + 285, fy), Size = new Size(265, 32), Format = DateTimePickerFormat.Time, ShowUpDown = true };
            formCard.Controls.Add(dtpTime); fy += 50;

            formCard.Controls.Add(MakeLabel("Гостей", fx, fy)); fy += 24;
            var numGuests = new NumericUpDown { Minimum = 1, Maximum = 20, Value = 2, Font = new Font("Segoe UI", 11), Location = new Point(fx, fy), Size = new Size(265, 32) };
            formCard.Controls.Add(numGuests);
            formCard.Controls.Add(MakeLabel("Комментарий", fx + 285, fy - 24));
            var txtComment = MakeTextBox(new Point(fx + 285, fy), new Size(265, 32));
            formCard.Controls.Add(txtComment); fy += 55;

            var btnBook = MakePrimaryButton("Забронировать столик", new Point(fx, fy), new Size(550, 50));
            btnBook.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text)) { ShowToast("Введите имя!", ToastType.Warning); return; }
                using (var connection = new SqliteConnection(userDb))
                {
                    connection.Open();
                    string query = "INSERT INTO Bookings (Login, GuestName, BookingDate, BookingTime, GuestsCount) VALUES (@login, @name, @date, @time, @count)";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", currentLogin);
                        command.Parameters.AddWithValue("@name", txtName.Text);
                        command.Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@time", dtpTime.Value.ToString("HH:mm"));
                        command.Parameters.AddWithValue("@count", (int)numGuests.Value);
                        command.ExecuteNonQuery();
                    }
                }
                ShowBookingResult(dtpDate.Value, dtpTime.Value, (int)numGuests.Value);
                txtName.Clear(); txtPhone.Clear(); txtComment.Clear();
            };
            formCard.Controls.Add(btnBook);

            var infoCard = new Panel { Size = new Size(400, containerH), Location = new Point(startX + 640, startY), BackColor = Color.Transparent };
            infoCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, infoCard.Width - 1, infoCard.Height - 1), 24))
                using (var brush = new LinearGradientBrush(infoCard.ClientRectangle, colorOliveLight, colorOliveDark, 135f))
                    e.Graphics.FillPath(brush, path);
            };
            contentPanel.Controls.Add(infoCard);

            infoCard.Controls.Add(new Label { Text = "🍽", Font = new Font("Segoe UI Emoji", 50), ForeColor = Color.White, AutoSize = false, Size = new Size(400, 80), Location = new Point(0, 30), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            infoCard.Controls.Add(new Label { Text = "Забронируйте\nвечер в Insane", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.White, AutoSize = false, Size = new Size(400, 90), Location = new Point(0, 120), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            infoCard.Controls.Add(new Label { Text = "Изысканные блюда, уютная\nатмосфера и безупречный\nсервис для вас.", Font = new Font("Segoe UI", 11), ForeColor = Color.FromArgb(235, 240, 220), AutoSize = false, Size = new Size(340, 80), Location = new Point(30, 230), TextAlign = ContentAlignment.TopCenter, BackColor = Color.Transparent });
            infoCard.Controls.Add(new Label { Text = "🕒  Пн–Чт: 12:00 — 23:00\n🕒  Пт–Вс: 12:00 — 02:00", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(220, 230, 200), AutoSize = false, Size = new Size(340, 55), Location = new Point(30, containerH - 85), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
        }

        private void ShowBookingResult(DateTime date, DateTime time, int guests)
        {
            Form resultForm = new Form { Text = "Бронирование оформлено", Size = new Size(460, 400), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = colorCream, Font = new Font("Segoe UI", 11), TopMost = true };
            Panel header = new Panel { Dock = DockStyle.Top, Height = 85 };
            header.Paint += (s, e) => { using (var brush = new LinearGradientBrush(header.ClientRectangle, colorOliveLight, colorOliveDark, 0f)) e.Graphics.FillRectangle(brush, header.ClientRectangle); };
            resultForm.Controls.Add(header);
            resultForm.Controls.Add(new Label { Text = "✓   Столик забронирован", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(20, 26), BackColor = Color.Transparent });
            resultForm.Controls.Add(new Label { Text = $"Дата: {date:dd.MM.yyyy}\nВремя: {time:HH:mm}\nГостей: {guests}", Font = new Font("Segoe UI", 13), ForeColor = colorTextDark, AutoSize = false, Size = new Size(420, 105), Location = new Point(20, 110), TextAlign = ContentAlignment.MiddleCenter });
            var btnOk = MakePrimaryButton("ОК", new Point(30, 260), new Size(400, 55));
            btnOk.Click += (s, e) => resultForm.Close();
            resultForm.Controls.Add(btnOk);
            resultForm.AcceptButton = btnOk;
            resultForm.ShowDialog(this);
        }

        private void ShowContacts()
        {
            StopSlider();
            if (cartFloatingButton != null) cartFloatingButton.Visible = false;
            if (cartBadge != null) cartBadge.Visible = false;
            contentPanel.Controls.Clear();

            Label title = new Label { Text = "Контакты — ресторан Insane", Font = new Font("Segoe UI", 26, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(30, 25), BackColor = Color.Transparent };
            contentPanel.Controls.Add(title);
            Label sub = new Label { Text = "Минск, Октябрьская 19 · авторская кухня и безупречный сервис", Font = new Font("Segoe UI", 11), ForeColor = colorTextMuted, AutoSize = true, Location = new Point(32, 68), BackColor = Color.Transparent };
            contentPanel.Controls.Add(sub);

            int cardH = 480;

            var infoCard = new Panel { Size = new Size(560, cardH), Location = new Point(30, 110), BackColor = Color.White };
            infoCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, infoCard.Width - 1, infoCard.Height - 1), 24))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(4, 5, infoCard.Width - 1, infoCard.Height - 1), 24))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(infoCard.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };
            contentPanel.Controls.Add(infoCard);

            infoCard.Controls.Add(new Label
            {
                Text = "📍  Адрес\n     г. Минск, ул. Октябрьская, 19\n\n📞  Телефоны\n     +375 (29) 123-45-67 — администратор\n     +375 (33) 765-43-21 — бронирование\n\n✉  Email\n     hello@insane.by\n\n🕒  Время работы\n     Пн–Чт: 12:00 — 23:00\n     Пт–Вс: 12:00 — 02:00\n\n🚗  Как добраться\n     Метро «Октябрьская»\n     Ориентир: двухуровневое пространство\n     с пивными танками",
                Font = new Font("Segoe UI", 11),
                ForeColor = colorTextDark,
                AutoSize = false,
                Size = new Size(520, 440),
                Location = new Point(25, 15),
                BackColor = Color.Transparent
            });

            var qrCard = new Panel { Size = new Size(560, cardH), Location = new Point(620, 110), BackColor = Color.White };
            qrCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, qrCard.Width - 1, qrCard.Height - 1), 24))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(4, 5, qrCard.Width - 1, qrCard.Height - 1), 24))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(qrCard.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };
            contentPanel.Controls.Add(qrCard);

            qrCard.Controls.Add(new Label { Text = "📍  Мы на карте", Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = false, Size = new Size(520, 30), Location = new Point(20, 15), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            qrCard.Controls.Add(new Label { Text = "Отсканируйте QR-код", Font = new Font("Segoe UI", 10), ForeColor = colorTextMuted, AutoSize = false, Size = new Size(520, 30), Location = new Point(20, 45), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });

            var qrImagePanel = new Panel { Size = new Size(320, 320), Location = new Point((qrCard.Width - 320) / 2, 90), BackColor = Color.FromArgb(248, 248, 245) };
            qrImagePanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, qrImagePanel.Width - 1, qrImagePanel.Height - 1), 16))
                {
                    using (var brush = new SolidBrush(qrImagePanel.BackColor)) e.Graphics.FillPath(brush, path);
                    using (var pen = new Pen(Color.FromArgb(220, 215, 200), 1.2f)) e.Graphics.DrawPath(pen, path);
                }
                if (System.IO.File.Exists(IMG_5))
                {
                    try
                    {
                        using (var img = Image.FromFile(IMG_5))
                        {
                            int maxSize = 300;
                            double ratio = Math.Min((double)maxSize / img.Width, (double)maxSize / img.Height);
                            int w = (int)(img.Width * ratio), h = (int)(img.Height * ratio);
                            e.Graphics.DrawImage(img, (qrImagePanel.Width - w) / 2, (qrImagePanel.Height - h) / 2, w, h);
                        }
                    }
                    catch { TextRenderer.DrawText(e.Graphics, "Не удалось загрузить QR", new Font("Segoe UI", 11), qrImagePanel.ClientRectangle, Color.DarkGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter); }
                }
                else TextRenderer.DrawText(e.Graphics, $"QR не найден:\n{System.IO.Path.GetFileName(IMG_5)}", new Font("Segoe UI", 10), qrImagePanel.ClientRectangle, Color.DarkSlateGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            qrCard.Controls.Add(qrImagePanel);

            qrCard.Controls.Add(new Label { Text = "QR ведёт на карту с адресом Insane", Font = new Font("Segoe UI", 9), ForeColor = colorTextMuted, AutoSize = false, Size = new Size(520, 25), Location = new Point(20, cardH - 35), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
        }

        private void ShowStaff()
        {
            StopSlider();
            if (cartFloatingButton != null) cartFloatingButton.Visible = false;
            if (cartBadge != null) cartBadge.Visible = false;
            contentPanel.Controls.Clear();
            contentPanel.AutoScroll = true;

            Label title = new Label { Text = "Сотрудники ресторана", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(30, 20), BackColor = Color.Transparent };
            contentPanel.Controls.Add(title);
            Label sub = new Label { Text = "Контакты персонала ресторана Insane", Font = new Font("Segoe UI", 11), ForeColor = colorTextMuted, AutoSize = true, Location = new Point(32, 60), BackColor = Color.Transparent };
            contentPanel.Controls.Add(sub);

            var layout = new TableLayoutPanel
            {
                Location = new Point(30, 100),
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.Transparent,
                Width = 1060
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentPanel.Controls.Add(layout);

            var cardDir = CreateStaffCard("👨‍💼  Дирекция", "Иванов Иван Иванович — Директор\nТелефон: +375 (29) 111-22-33\nEmail: director@insane.by");
            var cardKitchen = CreateStaffCard("👨‍🍳  Кухня", "Петров Петр Петрович — Шеф-повар\nТелефон: +375 (29) 222-33-44\n\nСидоров Алексей Владимирович — Повар\nТелефон: +375 (29) 333-44-55");
            var cardBar = CreateStaffCard("☕  Бар и зал", "Смирнов Дмитрий Олегович — Бариста\nТелефон: +375 (29) 555-66-77\n\nМорозов Артем Денисович — Официант\nТелефон: +375 (29) 777-88-99\n\nВолкова Екатерина Павловна — Официант\nТелефон: +375 (29) 888-99-00");

            layout.Controls.Add(cardDir, 0, 0);
            layout.Controls.Add(cardKitchen, 1, 0);
            layout.Controls.Add(cardBar, 0, 1);
            layout.SetColumnSpan(cardBar, 2);
        }

        private Panel CreateStaffCard(string caption, string text)
        {
            var card = new Panel { BackColor = Color.White, Margin = new Padding(10, 10, 10, 20), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(20) };

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 20))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(4, 5, card.Width - 1, card.Height - 1), 20))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(card.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };

            Label lblCaption = new Label { Text = caption, Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = colorBrown, AutoSize = true, Location = new Point(20, 20), BackColor = Color.Transparent };
            card.Controls.Add(lblCaption);

            Panel divider = new Panel { Size = new Size(card.Width - 40, 2), Location = new Point(20, 55), BackColor = Color.FromArgb(230, 225, 210), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top };
            card.Controls.Add(divider);

            Label lblText = new Label { Text = text, Font = new Font("Segoe UI", 11), ForeColor = colorTextDark, AutoSize = true, Location = new Point(20, 70), BackColor = Color.Transparent, MaximumSize = new Size(480, 0) };
            card.Controls.Add(lblText);

            card.Height = lblText.Bottom + 30;
            return card;
        }

        private void ShowReceipts()
        {
            StopSlider();
            if (cartFloatingButton != null) cartFloatingButton.Visible = false;
            if (cartBadge != null) cartBadge.Visible = false;
            contentPanel.Controls.Clear();

            Label title = new Label { Text = "Чеки", Font = new Font("Segoe UI", 26, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(30, 25), BackColor = Color.Transparent };
            contentPanel.Controls.Add(title);
            Label sub = new Label { Text = "Введите номер заказа, чтобы увидеть состав и бронирование", Font = new Font("Segoe UI", 11), ForeColor = colorTextMuted, AutoSize = true, Location = new Point(32, 68), BackColor = Color.Transparent };
            contentPanel.Controls.Add(sub);

            var searchCard = new Panel { Size = new Size(1060, 85), Location = new Point(30, 110), BackColor = Color.White };
            searchCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, searchCard.Width - 1, searchCard.Height - 1), 18))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(3, 4, searchCard.Width - 1, searchCard.Height - 1), 18))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(searchCard.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };
            contentPanel.Controls.Add(searchCard);

            searchCard.Controls.Add(new Label { Text = "🔎  Номер заказа:", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(25, 29), BackColor = Color.Transparent });

            var txtSearch = MakeTextBox(new Point(210, 24), new Size(300, 36));
            txtSearch.Font = new Font("Segoe UI", 13);
            searchCard.Controls.Add(txtSearch);

            var btnSearch = MakePrimaryButton("Найти", new Point(530, 20), new Size(150, 44));
            searchCard.Controls.Add(btnSearch);

            var resultCard = new Panel { Size = new Size(1060, 460), Location = new Point(30, 215), BackColor = Color.White };
            resultCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, resultCard.Width - 1, resultCard.Height - 1), 18))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(3, 4, resultCard.Width - 1, resultCard.Height - 1), 18))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(resultCard.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };
            contentPanel.Controls.Add(resultCard);

            Label lblResult = new Label
            {
                Text = "Введите номер заказа и нажмите «Найти»",
                Font = new Font("Segoe UI", 12, FontStyle.Italic),
                ForeColor = colorTextMuted,
                AutoSize = false,
                Size = new Size(1000, 400),
                Location = new Point(30, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            resultCard.Controls.Add(lblResult);

            Action doSearch = () =>
            {
                string input = txtSearch.Text.Trim();
                if (string.IsNullOrWhiteSpace(input))
                {
                    lblResult.TextAlign = ContentAlignment.MiddleCenter;
                    lblResult.ForeColor = Color.FromArgb(180, 60, 60);
                    lblResult.Font = new Font("Segoe UI", 12, FontStyle.Italic);
                    lblResult.Text = "Введите номер заказа!";
                    return;
                }

                bool found = false;
                string resultText = "";
                using (var connection = new SqliteConnection(userDb))
                {
                    connection.Open();
                    string orderDate = null;
                    double total = 0;
                    string payment = "Наличные";
                    using (var cmd = new SqliteCommand("SELECT OrderDate, TotalAmount, PaymentMethod FROM Orders WHERE OrderNumber=@num ORDER BY Id DESC LIMIT 1", connection))
                    {
                        cmd.Parameters.AddWithValue("@num", input);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                found = true;
                                orderDate = reader["OrderDate"].ToString();
                                total = Convert.ToDouble(reader["TotalAmount"]);
                                payment = reader["PaymentMethod"] != DBNull.Value ? reader["PaymentMethod"].ToString() : "Наличные";
                            }
                        }
                    }

                    if (!found)
                    {
                        lblResult.TextAlign = ContentAlignment.MiddleCenter;
                        lblResult.ForeColor = Color.FromArgb(180, 60, 60);
                        lblResult.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                        lblResult.Text = $"Заказ №{input} не найден.\nПроверьте номер и попробуйте снова.";
                        return;
                    }

                    var items = new List<string>();
                    using (var cmd = new SqliteCommand("SELECT DishName, Price FROM OrderItems WHERE OrderNumber=@num", connection))
                    {
                        cmd.Parameters.AddWithValue("@num", input);
                        using (var reader = cmd.ExecuteReader())
                            while (reader.Read())
                                items.Add($"    •  {reader["DishName"]} — {Convert.ToDouble(reader["Price"]):F2} BYN");
                    }

                    string bookingInfo = "    Бронирование: не было";
                    if (!string.IsNullOrEmpty(orderDate) && orderDate.Length >= 10)
                    {
                        string datePart = orderDate.Substring(0, 10);
                        using (var cmd = new SqliteCommand("SELECT GuestName, BookingTime, GuestsCount FROM Bookings WHERE BookingDate=@d ORDER BY Id DESC LIMIT 1", connection))
                        {
                            cmd.Parameters.AddWithValue("@d", datePart);
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string gName = reader["GuestName"].ToString();
                                    string gTime = reader["BookingTime"].ToString();
                                    int gCount = Convert.ToInt32(reader["GuestsCount"]);
                                    bookingInfo = $"    Бронирование столика на имя: {gName}\n    Время: {gTime} · Гостей: {gCount}";
                                }
                            }
                        }
                    }

                    resultText = $"🧾  ЧЕК №{input}\n    Дата: {orderDate}\n    Оплата: {payment}\n\n    Заказанные блюда:\n" + (items.Count > 0 ? string.Join("\n", items) : "    (состав заказа недоступен)") + $"\n\n    ИТОГО: {total:F2} BYN\n\n🪑  {bookingInfo}";
                }

                lblResult.TextAlign = ContentAlignment.TopLeft;
                lblResult.ForeColor = colorTextDark;
                lblResult.Font = new Font("Consolas", 12);
                lblResult.Text = resultText;
            };

            btnSearch.Click += (s, e) => doSearch();
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { doSearch(); e.SuppressKeyPress = true; } };
        }

        private void ShowProfit()
        {
            StopSlider();
            if (cartFloatingButton != null) cartFloatingButton.Visible = false;
            if (cartBadge != null) cartBadge.Visible = false;
            contentPanel.Controls.Clear();

            Label title = new Label { Text = "Прибыль", Font = new Font("Segoe UI", 26, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(30, 25), BackColor = Color.Transparent };
            contentPanel.Controls.Add(title);
            Label sub = new Label { Text = "Сводка выручки и журнал всех чеков с деталями оплаты и бронирований", Font = new Font("Segoe UI", 11), ForeColor = colorTextMuted, AutoSize = true, Location = new Point(32, 68), BackColor = Color.Transparent };
            contentPanel.Controls.Add(sub);

            CreateKpiCard("Выручка за сегодня", "0.00 BYN", 30, 100, out Label lblDay);
            CreateKpiCard("Выручка за месяц", "0.00 BYN", 330, 100, out Label lblMonth);
            CreateKpiCard("Выручка за всё время", "0.00 BYN", 630, 100, out Label lblTotal);

            Label lblFilter = new Label { Text = "Оплата:", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(950, 95), BackColor = Color.Transparent };
            contentPanel.Controls.Add(lblFilter);
            ComboBox cmbFilter = new ComboBox { Font = new Font("Segoe UI", 10), Location = new Point(950, 118), Size = new Size(140, 30), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White };
            cmbFilter.Items.Add("Все"); cmbFilter.Items.Add("Наличные"); cmbFilter.Items.Add("Безналичные"); cmbFilter.SelectedIndex = 0;
            contentPanel.Controls.Add(cmbFilter);

            var btnRefresh = MakePrimaryButton("Обновить", new Point(950, 160), new Size(140, 44));
            contentPanel.Controls.Add(btnRefresh);

            Label lblChecks = new Label { Text = "Все чеки", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = colorBrown, AutoSize = true, Location = new Point(30, 250), BackColor = Color.Transparent };
            contentPanel.Controls.Add(lblChecks);

            var listPanel = new FlowLayoutPanel { Location = new Point(30, 295), Size = new Size(1060, 410), AutoScroll = true, BackColor = Color.White, Padding = new Padding(10) };
            listPanel.Paint += (s, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using (var path = GetRoundedRect(new Rectangle(0, 0, listPanel.Width - 1, listPanel.Height - 1), 16)) using (var pen = new Pen(Color.FromArgb(220, 215, 200), 1.2f)) e.Graphics.DrawPath(pen, path); };
            contentPanel.Controls.Add(listPanel);

            Action loadChecks = () =>
            {
                listPanel.Controls.Clear();
                bool any = false;
                using (var connection = new SqliteConnection(userDb))
                {
                    connection.Open();
                    string sql = "SELECT OrderNumber, OrderDate, TotalAmount, PaymentMethod, Login FROM Orders";
                    if (cmbFilter.SelectedIndex == 1) sql += " WHERE PaymentMethod='Наличные'";
                    else if (cmbFilter.SelectedIndex == 2) sql += " WHERE PaymentMethod='Безналичные'";
                    sql += " ORDER BY Id DESC";

                    using (var cmd = new SqliteCommand(sql, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            any = true;
                            int num = Convert.ToInt32(reader["OrderNumber"]);
                            string date = reader["OrderDate"].ToString();
                            double amount = Convert.ToDouble(reader["TotalAmount"]);
                            string pay = reader["PaymentMethod"] != DBNull.Value ? reader["PaymentMethod"].ToString() : "Наличные";
                            string login = reader["Login"] != DBNull.Value && !string.IsNullOrWhiteSpace(reader["Login"].ToString()) ? reader["Login"].ToString() : "гость";
                            string payIcon = pay == "Наличные" ? "💵" : "💳";

                            string bookingLine = "🪑  Бронирования не было";
                            if (date.Length >= 10)
                            {
                                using (var bcmd = new SqliteCommand("SELECT GuestName, BookingTime, GuestsCount FROM Bookings WHERE BookingDate=@d ORDER BY Id DESC LIMIT 1", connection))
                                {
                                    bcmd.Parameters.AddWithValue("@d", date.Substring(0, 10));
                                    using (var breader = bcmd.ExecuteReader())
                                    {
                                        if (breader.Read())
                                            bookingLine = $"🪑  Столик забронирован: {breader["GuestName"]}, {breader["BookingTime"]}, {Convert.ToInt32(breader["GuestsCount"])} чел.";
                                    }
                                }
                            }

                            var row = new Panel { Size = new Size(1010, 82), BackColor = Color.FromArgb(250, 247, 240), Margin = new Padding(4) };
                            row.Paint += (s, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using (var path = GetRoundedRect(new Rectangle(0, 0, row.Width - 1, row.Height - 1), 10)) using (var brush = new SolidBrush(row.BackColor)) e.Graphics.FillPath(brush, path); };
                            Label lblRow1 = new Label { Text = $"🧾  Чек №{num}    ·    {date}    ·    Сумма: {amount:F2} BYN    ·    {payIcon} {pay}", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = colorTextDark, AutoSize = false, Size = new Size(970, 28), Location = new Point(20, 10), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent };
                            row.Controls.Add(lblRow1);
                            Label lblRow2 = new Label { Text = $"👤  Оформил: {login}          {bookingLine}", Font = new Font("Segoe UI", 9.5f), ForeColor = colorTextMuted, AutoSize = false, Size = new Size(970, 28), Location = new Point(20, 42), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent };
                            row.Controls.Add(lblRow2);
                            listPanel.Controls.Add(row);
                        }
                    }
                }
                if (!any) listPanel.Controls.Add(new Label { Text = "Чеков по выбранному фильтру нет", Font = new Font("Segoe UI", 12, FontStyle.Italic), ForeColor = colorTextMuted, AutoSize = false, Size = new Size(1010, 55), TextAlign = ContentAlignment.MiddleCenter });
            };

            btnRefresh.Click += (s, e) => { loadChecks(); RefreshTotals(lblDay, lblMonth, lblTotal); ShowToast("Данные обновлены", ToastType.Success); };
            cmbFilter.SelectedIndexChanged += (s, e) => loadChecks();

            loadChecks();
            RefreshTotals(lblDay, lblMonth, lblTotal);
        }

        private void RefreshTotals(Label lblDay, Label lblMonth, Label lblTotal)
        {
            using (var connection = new SqliteConnection(userDb))
            {
                connection.Open();
                using (var cmd = new SqliteCommand("SELECT SUM(TotalAmount) FROM Orders WHERE DATE(OrderDate)=DATE('now','localtime')", connection))
                { object r = cmd.ExecuteScalar(); double sum = (r != DBNull.Value && r != null) ? Convert.ToDouble(r) : 0; lblDay.Text = $"{sum:F2} BYN"; }
                using (var cmd = new SqliteCommand("SELECT SUM(TotalAmount) FROM Orders WHERE strftime('%Y-%m', OrderDate)=strftime('%Y-%m','now','localtime')", connection))
                { object r = cmd.ExecuteScalar(); double sum = (r != DBNull.Value && r != null) ? Convert.ToDouble(r) : 0; lblMonth.Text = $"{sum:F2} BYN"; }
                using (var cmd = new SqliteCommand("SELECT SUM(TotalAmount) FROM Orders", connection))
                { object r = cmd.ExecuteScalar(); double sum = (r != DBNull.Value && r != null) ? Convert.ToDouble(r) : 0; lblTotal.Text = $"{sum:F2} BYN"; }
            }
        }

        private void ShowReviews()
        {
            StopSlider();
            if (cartFloatingButton != null) cartFloatingButton.Visible = false;
            if (cartBadge != null) cartBadge.Visible = false;
            contentPanel.Controls.Clear();

            Label title = new Label { Text = "Отзывы о ресторане", Font = new Font("Segoe UI", 26, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(30, 25), BackColor = Color.Transparent };
            contentPanel.Controls.Add(title);
            Label sub = new Label { Text = "Расскажите о вашем визите в Insane", Font = new Font("Segoe UI", 11), ForeColor = colorTextMuted, AutoSize = true, Location = new Point(32, 68), BackColor = Color.Transparent };
            contentPanel.Controls.Add(sub);

            var formCard = new Panel { Size = new Size(500, 460), Location = new Point(30, 110), BackColor = Color.White };
            formCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, formCard.Width - 1, formCard.Height - 1), 22))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(4, 5, formCard.Width - 1, formCard.Height - 1), 22))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(formCard.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };
            contentPanel.Controls.Add(formCard);

            formCard.Controls.Add(MakeLabel("Ваше имя", 30, 25));
            var txtName = MakeTextBox(new Point(30, 55), new Size(440, 32));
            formCard.Controls.Add(txtName);

            formCard.Controls.Add(MakeLabel("Ваш отзыв", 30, 105));
            var txtReview = new TextBox { Font = new Font("Segoe UI", 11), Location = new Point(30, 135), Size = new Size(440, 180), Multiline = true, ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            formCard.Controls.Add(txtReview);

            var btnSubmit = MakePrimaryButton("Отправить отзыв", new Point(30, 350), new Size(440, 52));
            btnSubmit.Click += (s, e) =>
            {
                string author = txtName.Text.Trim();
                string text = txtReview.Text.Trim();
                if (string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(text)) { ShowToast("Заполните имя и текст отзыва!", ToastType.Warning); return; }
                using (var connection = new SqliteConnection(userDb))
                {
                    connection.Open();
                    using (var command = new SqliteCommand("INSERT INTO Reviews (Login, Author, Text, ReviewDate) VALUES (@login, @a, @t, @d)", connection))
                    {
                        command.Parameters.AddWithValue("@login", currentLogin);
                        command.Parameters.AddWithValue("@a", author);
                        command.Parameters.AddWithValue("@t", text);
                        command.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                        command.ExecuteNonQuery();
                    }
                }
                ShowToast("Спасибо за отзыв!", ToastType.Success);
                txtName.Clear(); txtReview.Clear(); loadReviews();
            };
            formCard.Controls.Add(btnSubmit);

            var listCard = new Panel { Size = new Size(540, 460), Location = new Point(550, 110), BackColor = Color.White };
            listCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, listCard.Width - 1, listCard.Height - 1), 22))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(4, 5, listCard.Width - 1, listCard.Height - 1), 22))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(listCard.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };
            contentPanel.Controls.Add(listCard);

            listCard.Controls.Add(new Label { Text = "💬  Отзывы гостей", Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = colorBrown, AutoSize = true, Location = new Point(25, 20), BackColor = Color.Transparent });

            var reviewsPanel = new FlowLayoutPanel { Location = new Point(20, 60), Size = new Size(500, 380), AutoScroll = true, BackColor = Color.Transparent };
            listCard.Controls.Add(reviewsPanel);

            Action loadRev = null;
            loadRev = () =>
            {
                reviewsPanel.Controls.Clear();
                bool any = false;
                using (var connection = new SqliteConnection(userDb))
                {
                    connection.Open();
                    using (var cmd = new SqliteCommand("SELECT Author, Text, ReviewDate FROM Reviews ORDER BY Id DESC", connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            any = true;
                            string author = reader["Author"].ToString();
                            string text = reader["Text"].ToString();
                            string date = reader["ReviewDate"].ToString();

                            var row = new Panel { Size = new Size(470, 60), BackColor = Color.FromArgb(250, 247, 240), Margin = new Padding(4) };
                            int textHeight = Math.Max(60, TextRenderer.MeasureText(text, new Font("Segoe UI", 10), new Size(430, 0), TextFormatFlags.WordBreak).Height + 55);
                            row.Size = new Size(470, textHeight);
                            row.Paint += (s, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using (var path = GetRoundedRect(new Rectangle(0, 0, row.Width - 1, row.Height - 1), 12)) using (var brush = new SolidBrush(row.BackColor)) e.Graphics.FillPath(brush, path); };

                            row.Controls.Add(new Label { Text = $"⭐  {author}", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = false, Size = new Size(440, 24), Location = new Point(15, 10), BackColor = Color.Transparent });
                            row.Controls.Add(new Label { Text = date, Font = new Font("Segoe UI", 8.5f), ForeColor = colorTextMuted, AutoSize = false, Size = new Size(440, 18), Location = new Point(15, 34), BackColor = Color.Transparent });
                            row.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 10), ForeColor = colorTextDark, AutoSize = false, Size = new Size(440, textHeight - 55), Location = new Point(15, 54), BackColor = Color.Transparent });
                            reviewsPanel.Controls.Add(row);
                        }
                    }
                }
                if (!any) reviewsPanel.Controls.Add(new Label { Text = "Отзывов пока нет — будьте первым!", Font = new Font("Segoe UI", 11, FontStyle.Italic), ForeColor = colorTextMuted, AutoSize = false, Size = new Size(470, 60), TextAlign = ContentAlignment.MiddleCenter });
            };
            Action loadReviewsLocal = () => loadRev();
            loadReviews = loadReviewsLocal;
            loadRev();

            var btnReload = MakePrimaryButton("🔄", new Point(485, 12), new Size(40, 36));
            btnReload.Click += (s, e) => loadRev();
            listCard.Controls.Add(btnReload);
        }

        private Action loadReviews;

        private void CreateKpiCard(string caption, string value, int x, int y, out Label valueLabel)
        {
            var card = new Panel { Size = new Size(280, 120), Location = new Point(x, y), BackColor = Color.White };
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetRoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 20))
                {
                    using (var shadow = new SolidBrush(Color.FromArgb(25, 0, 0, 0)))
                    using (var sp = GetRoundedRect(new Rectangle(4, 5, card.Width - 1, card.Height - 1), 20))
                        e.Graphics.FillPath(shadow, sp);
                    using (var brush = new SolidBrush(card.BackColor))
                        e.Graphics.FillPath(brush, path);
                }
            };
            contentPanel.Controls.Add(card);
            card.Controls.Add(new Label { Text = caption, Font = new Font("Segoe UI", 10), ForeColor = colorTextMuted, AutoSize = true, Location = new Point(20, 18), BackColor = Color.Transparent });
            valueLabel = new Label { Text = value, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = colorOliveDark, AutoSize = true, Location = new Point(20, 55), BackColor = Color.Transparent };
            card.Controls.Add(valueLabel);
        }

        private void CreateDatabases()
        {
            using (var connection = new SqliteConnection(userDb))
            {
                connection.Open();
                using (var command = new SqliteCommand(@"CREATE TABLE IF NOT EXISTS Bookings (Id INTEGER PRIMARY KEY AUTOINCREMENT, Login TEXT, GuestName TEXT NOT NULL, BookingDate TEXT, BookingTime TEXT, GuestsCount INTEGER);", connection)) command.ExecuteNonQuery();
                using (var command = new SqliteCommand(@"CREATE TABLE IF NOT EXISTS Orders (Id INTEGER PRIMARY KEY AUTOINCREMENT, Login TEXT, OrderNumber INTEGER, OrderDate TEXT, TotalAmount REAL, PaymentMethod TEXT);", connection)) command.ExecuteNonQuery();
                using (var command = new SqliteCommand(@"CREATE TABLE IF NOT EXISTS OrderItems (Id INTEGER PRIMARY KEY AUTOINCREMENT, OrderNumber INTEGER, DishName TEXT, Price REAL);", connection)) command.ExecuteNonQuery();
                using (var command = new SqliteCommand(@"CREATE TABLE IF NOT EXISTS Reviews (Id INTEGER PRIMARY KEY AUTOINCREMENT, Login TEXT, Author TEXT, Text TEXT, ReviewDate TEXT);", connection)) command.ExecuteNonQuery();

                try { using (var cmd = new SqliteCommand("ALTER TABLE Orders ADD COLUMN Login TEXT;", connection)) cmd.ExecuteNonQuery(); } catch { }
                try { using (var cmd = new SqliteCommand("ALTER TABLE Bookings ADD COLUMN Login TEXT;", connection)) cmd.ExecuteNonQuery(); } catch { }
                try { using (var cmd = new SqliteCommand("ALTER TABLE Reviews ADD COLUMN Login TEXT;", connection)) cmd.ExecuteNonQuery(); } catch { }
            }
            using (var connection = new SqliteConnection(menuDb))
            {
                connection.Open();
                using (var command = new SqliteCommand(@"CREATE TABLE IF NOT EXISTS Dishes (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Category TEXT, Price REAL);", connection)) command.ExecuteNonQuery();
                using (var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM Dishes", connection))
                {
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count == 0) AddTestDishes(connection);
                }
            }
        }

        private void AddTestDishes(SqliteConnection connection)
        {
            string[,] dishes = new string[,] {
                {"Супы", "Борщ с говядиной", "15.00"}, {"Супы", "Крем-суп из белых грибов", "18.00"}, {"Супы", "Том Ям с креветками", "25.00"}, {"Супы", "Уха по-фински", "22.00"},
                {"Горячее", "Стейк Рибай", "85.00"}, {"Горячее", "Паста Карбонара", "35.00"}, {"Горячее", "Пицца на дровах", "29.00"}, {"Горячее", "Лазанья", "32.00"},
                {"Закуски", "Брускетта с томатами", "15.00"}, {"Закуски", "Сырная тарелка", "30.00"}, {"Закуски", "Карпаччо из говядины", "28.00"}, {"Закуски", "Тартар из лосося", "34.00"},
                {"Десерты", "Тирамису", "15.00"}, {"Десерты", "Чизкейк", "20.00"}, {"Десерты", "Павлова", "18.00"}, {"Десерты", "Шоколадный фондан", "22.00"},
                {"Напитки", "Пиво из танка", "12.00"}, {"Напитки", "Капучино", "10.00"}, {"Напитки", "Домашний лимонад", "9.00"}, {"Напитки", "Красное вино", "25.00"}
            };
            string insertQuery = "INSERT INTO Dishes (Category, Name, Price) VALUES (@cat, @name, @price)";
            for (int i = 0; i < dishes.GetLength(0); i++)
            {
                using (var command = new SqliteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@cat", dishes[i, 0]);
                    command.Parameters.AddWithValue("@name", dishes[i, 1]);
                    command.Parameters.AddWithValue("@price", double.Parse(dishes[i, 2], System.Globalization.CultureInfo.InvariantCulture));
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}