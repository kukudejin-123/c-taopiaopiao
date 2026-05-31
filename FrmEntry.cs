using CinemaBooking;

namespace WinFormsApp1
{
    public partial class FrmEntry : Form
    {
        public FrmEntry()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "元宝电影院";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(480, 380);
            BackColor = Theme.DarkNavy;

            var lblTitle = new Label
            {
                Text = "🎬  元宝电影院",
                Font = new Font(Theme.FontName, 24, FontStyle.Bold),
                ForeColor = Theme.GoldLight,
                Location = new Point(0, 60),
                Size = new Size(480, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblSub = new Label
            {
                Text = "YUANBAO CINEMA",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Theme.TextLight,
                Location = new Point(0, 110),
                Size = new Size(480, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var line = new Panel
            {
                Location = new Point(140, 148), Size = new Size(200, 1),
                BackColor = Theme.Divider
            };

            var btnCustomer = Theme.CreatePrimaryButton("🎫  顾 客 购 票", 300, 56);
            btnCustomer.Font = new Font(Theme.FontName, 14f, FontStyle.Bold);
            btnCustomer.Location = new Point(90, 168);
            btnCustomer.Click += (s, e) =>
            {
                Hide();
                using var login = new FrmCustomerLogin();
                if (login.ShowDialog() == DialogResult.OK)
                {
                    var main = new FrmCustomerMain();
                    main.FormClosed += (_, _) => Close();
                    main.Show();
                }
                else Show();
            };

            var btnAdmin = new Button
            {
                Text = "🔧  后 台 管 理",
                Font = new Font(Theme.FontName, 14f, FontStyle.Bold),
                Location = new Point(90, 230), Size = new Size(300, 56),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 90, 130),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            btnAdmin.Click += (s, e) =>
            {
                Hide();
                using var login = new FrmLogin();
                if (login.ShowDialog() == DialogResult.OK)
                {
                    var main = new global::FrmLogin.FrmMain();
                    main.FormClosed += (_, _) => Close();
                    main.Show();
                }
                else Show();
            };
            btnAdmin.MouseEnter += (s, e) => btnAdmin.BackColor = Color.FromArgb(100, 110, 150);
            btnAdmin.MouseLeave += (s, e) => btnAdmin.BackColor = Color.FromArgb(80, 90, 130);

            var lblFooter = new Label
            {
                Text = "在线选座 · 优惠购票 · 积分好礼",
                Font = Theme.Body8, ForeColor = Color.FromArgb(120, 120, 150),
                Location = new Point(0, 330), Size = new Size(480, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.AddRange(new Control[] { lblTitle, lblSub, line, btnCustomer, btnAdmin, lblFooter });

            var btnClose = new Label
            {
                Text = "✕", Font = new Font(Theme.FontName, 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(150, 150, 170), Location = new Point(448, 10),
                Size = new Size(24, 24), TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => Application.Exit();
            btnClose.MouseEnter += (s, e) => btnClose.ForeColor = Color.White;
            btnClose.MouseLeave += (s, e) => btnClose.ForeColor = Color.FromArgb(150, 150, 170);
            Controls.Add(btnClose);

            bool dragging = false; Point dragStart = Point.Empty;
            MouseDown += (s, e) => { dragging = true; dragStart = e.Location; };
            MouseMove += (s, e) => { if (dragging) Location = new Point(Location.X + e.X - dragStart.X, Location.Y + e.Y - dragStart.Y); };
            MouseUp += (s, e) => dragging = false;
        }
    }
}
