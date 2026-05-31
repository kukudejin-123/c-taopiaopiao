using CinemaBooking;
using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmCustomerLogin : Form
    {
        private TextBox tbUsername;
        private TextBox tbPassword;
        private Button btnLogin;

        public FrmCustomerLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "元宝电影院";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(420, 430);
            BackColor = Theme.BgLight;

            // 标题栏
            var titleBar = new Panel
            {
                Location = new Point(0, 0), Size = new Size(420, 90),
                BackColor = Theme.DarkNavy
            };
            var lblTitle = new Label
            {
                Text = "元宝电影院",
                Font = new Font(Theme.FontName, 22, FontStyle.Bold),
                ForeColor = Theme.GoldLight,
                Location = new Point(0, 18), Size = new Size(420, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblSubtitle = new Label
            {
                Text = "YUANBAO CINEMA",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Theme.TextLight,
                Location = new Point(0, 55), Size = new Size(420, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            titleBar.Controls.AddRange(new Control[] { lblSubtitle, lblTitle });

            var btnClose = new Label
            {
                Text = "✕", Font = new Font(Theme.FontName, 12f, FontStyle.Bold),
                ForeColor = Theme.TextLight, Location = new Point(388, 8),
                Size = new Size(24, 24), TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnClose.MouseEnter += (s, e) => btnClose.ForeColor = Color.White;
            btnClose.MouseLeave += (s, e) => btnClose.ForeColor = Theme.TextLight;
            titleBar.Controls.Add(btnClose);

            // 卡片
            var card = Theme.CreateCard(30, 115, 360, 270);
            var lblIcon = new Label { Text = "🎬", Font = new Font("Segoe UI Emoji", 28), Location = new Point(155, 12), Size = new Size(50, 50), TextAlign = ContentAlignment.MiddleCenter };

            int y = 70;
            var lblUser = new Label { Text = "账  号", Font = Theme.FrmDefault, ForeColor = Theme.TextMuted, Location = new Point(40, y + 10), Size = new Size(55, 24) };
            tbUsername = new TextBox { Font = new Font(Theme.FontName, 11f), Location = new Point(95, y + 6), Size = new Size(220, 30), PlaceholderText = "输入姓名" };
            card.Controls.Add(lblUser); card.Controls.Add(tbUsername);
            y += 50;

            var lblPwd = new Label { Text = "密  码", Font = Theme.FrmDefault, ForeColor = Theme.TextMuted, Location = new Point(40, y + 10), Size = new Size(55, 24) };
            tbPassword = new TextBox { Font = new Font(Theme.FontName, 11f), Location = new Point(95, y + 6), Size = new Size(220, 30), PasswordChar = '●', PlaceholderText = "输入密码" };
            card.Controls.Add(lblPwd); card.Controls.Add(tbPassword);
            y += 55;

            btnLogin = Theme.CreatePrimaryButton("登  录", 270, 38);
            btnLogin.Location = new Point(45, y);
            btnLogin.Click += BtnLogin_Click;
            card.Controls.Add(btnLogin);
            y += 50;

            var lblRegister = new Label
            {
                Text = "还没有账户？注册新用户 →",
                Font = new Font(Theme.FontName, 9f, FontStyle.Underline),
                ForeColor = Theme.Gold, Location = new Point(90, y), Size = new Size(180, 24),
                TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand
            };
            lblRegister.Click += (s, e) =>
            {
                var reg = new FrmRegister();
                if (reg.ShowDialog() == DialogResult.OK)
                { DialogResult = DialogResult.OK; Close(); }
            };
            lblRegister.MouseEnter += (s, e) => lblRegister.ForeColor = Theme.GoldHover;
            lblRegister.MouseLeave += (s, e) => lblRegister.ForeColor = Theme.Gold;
            card.Controls.Add(lblRegister);
            card.Controls.Add(lblIcon);

            var lblFooter = new Label
            {
                Text = "支持在线选座 · 快捷购票 · 积分优惠",
                Font = Theme.Body8, ForeColor = Theme.TextMuted,
                Location = new Point(0, 400), Size = new Size(420, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.AddRange(new Control[] { titleBar, card, lblFooter });

            tbPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e); };
            tbUsername.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) tbPassword.Focus(); };

            bool dragging = false; Point dragStart = Point.Empty;
            titleBar.MouseDown += (s, e) => { dragging = true; dragStart = e.Location; };
            titleBar.MouseMove += (s, e) => { if (dragging) Location = new Point(Location.X + e.X - dragStart.X, Location.Y + e.Y - dragStart.Y); };
            titleBar.MouseUp += (s, e) => dragging = false;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = tbUsername.Text.Trim();
            string password = tbPassword.Text.Trim();
            if (string.IsNullOrEmpty(username)) { MessageBox.Show("请输入账号"); return; }
            if (string.IsNullOrEmpty(password)) { MessageBox.Show("请输入密码"); return; }

            string safeUser = username.Replace("'", "''");
            string safePwd = password.Replace("'", "''");
            DataTable dt = DBHelper.GetDataTable(
                "SELECT id, username, phone, points FROM users WHERE username='" + safeUser +
                "' AND password='" + safePwd + "' AND status=1");
            if (dt.Rows.Count == 0) { MessageBox.Show("账号或密码错误", "登录失败"); return; }

            var row = dt.Rows[0];
            CurrentUser.UserId = Convert.ToInt32(row["id"]);
            CurrentUser.Username = row["username"].ToString() ?? "";
            CurrentUser.Phone = row["phone"].ToString() ?? "";
            CurrentUser.Points = Convert.ToInt32(row["points"]);
            DBHelper.ExecuteNonQuery("UPDATE users SET last_login_time=NOW() WHERE id=" + CurrentUser.UserId);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
