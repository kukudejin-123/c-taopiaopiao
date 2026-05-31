using CinemaBooking;
using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmRegister : Form
    {
        private TextBox tbUsername, tbPhone, tbPassword, tbPassword2;
        private Button btnRegister;

        public FrmRegister()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "用户注册";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(420, 470);
            BackColor = Theme.BgLight;
            FormBorderStyle = FormBorderStyle.None;

            var titleBar = Theme.CreateTitleBar(420, "注册新用户");
            Controls.Add(titleBar);

            var card = Theme.CreateCard(30, 75, 360, 340);

            int y = 20, gap = 52;
            AddField(card, "姓  名", ref tbUsername, "输入姓名", ref y, gap);
            AddField(card, "手机号", ref tbPhone, "输入手机号", ref y, gap);

            var lblPwd = new Label { Text = "密  码", Font = Theme.FrmDefault, ForeColor = Theme.TextMuted, Location = new Point(28, y + 10), Size = new Size(55, 24) };
            tbPassword = new TextBox { Font = new Font(Theme.FontName, 11f), Location = new Point(83, y + 6), Size = new Size(235, 30), PasswordChar = '●', PlaceholderText = "6-20位密码" };
            card.Controls.Add(lblPwd); card.Controls.Add(tbPassword);
            y += gap;

            var lblPwd2 = new Label { Text = "确认密码", Font = Theme.FrmDefault, ForeColor = Theme.TextMuted, Location = new Point(28, y + 10), Size = new Size(55, 24) };
            tbPassword2 = new TextBox { Font = new Font(Theme.FontName, 11f), Location = new Point(83, y + 6), Size = new Size(235, 30), PasswordChar = '●', PlaceholderText = "再次输入密码" };
            card.Controls.Add(lblPwd2); card.Controls.Add(tbPassword2);
            y += 62;

            btnRegister = Theme.CreatePrimaryButton("注  册", 270, 38);
            btnRegister.Location = new Point(45, y);
            btnRegister.Click += BtnRegister_Click;
            card.Controls.Add(btnRegister);

            var lblFooter = new Label
            {
                Text = "注册即送新人优惠券 + 100积分",
                Font = Theme.Body8, ForeColor = Theme.TextMuted,
                Location = new Point(0, 440), Size = new Size(420, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.AddRange(new Control[] { card, lblFooter });
        }

        private void AddField(Panel card, string label, ref TextBox tb, string hint, ref int y, int gap)
        {
            var lbl = new Label { Text = label, Font = Theme.FrmDefault, ForeColor = Theme.TextMuted, Location = new Point(28, y + 10), Size = new Size(55, 24) };
            tb = new TextBox { Font = new Font(Theme.FontName, 11f), Location = new Point(83, y + 6), Size = new Size(235, 30), PlaceholderText = hint };
            card.Controls.Add(lbl); card.Controls.Add(tb);
            y += gap;
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            string name = tbUsername.Text.Trim();
            string phone = tbPhone.Text.Trim();
            string pwd1 = tbPassword.Text.Trim();
            string pwd2 = tbPassword2.Text.Trim();

            if (string.IsNullOrEmpty(name)) { MessageBox.Show("请输入姓名"); return; }
            if (string.IsNullOrEmpty(phone)) { MessageBox.Show("请输入手机号"); return; }
            if (string.IsNullOrEmpty(pwd1) || pwd1.Length < 6) { MessageBox.Show("密码至少6位"); return; }
            if (pwd1 != pwd2) { MessageBox.Show("两次密码不一致"); return; }

            DataTable exist = DBHelper.GetDataTable("SELECT id FROM users WHERE phone='" + phone.Replace("'", "''") + "'");
            if (exist.Rows.Count > 0) { MessageBox.Show("该手机号已注册"); return; }

            var pars = new Dictionary<string, object>
            {
                ["@username"] = name, ["@phone"] = phone, ["@password"] = pwd1,
                ["@avatar"] = "https://example.com/avatars/default.jpg",
                ["@status"] = 1, ["@points"] = 100
            };
            DBHelper.ExecuteNonQuery(
                @"INSERT INTO users (username, phone, password, avatar_url, status, points, register_time, created_at, updated_at)
                  VALUES (@username, @phone, @password, @avatar, @status, @points, NOW(), NOW(), NOW())", pars);

            object? newId = DBHelper.ExecuteScalar("SELECT LAST_INSERT_ID()", new Dictionary<string, object>());
            if (newId != null && newId != DBNull.Value)
            {
                int uid = Convert.ToInt32(newId);
                CurrentUser.UserId = uid;
                CurrentUser.Username = name;
                CurrentUser.Phone = phone;
                CurrentUser.Points = 100;
                DBHelper.ExecuteNonQuery(
                    "INSERT INTO user_coupons (user_id, coupon_id, status, get_time) " +
                    "SELECT " + uid + ", id, 0, NOW() FROM coupons WHERE status=1 LIMIT 3");
            }

            MessageBox.Show("注册成功！赠送100积分 + 3张优惠券", "欢迎", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
