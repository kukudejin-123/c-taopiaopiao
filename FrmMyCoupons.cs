using CinemaBooking;
using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmMyCoupons : Form
    {
        private DataGridView dgv;
        private Label lblSummary;

        public FrmMyCoupons()
        {
            InitializeComponent();
            LoadCoupons();
        }

        private void InitializeComponent()
        {
            Text = "我的优惠券";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 520);
            BackColor = Theme.BgLight;
            FormBorderStyle = FormBorderStyle.None;

            var titleBar = Theme.CreateTitleBar(560, $"🎫  我的优惠券  |  ⭐{CurrentUser.Points}积分");
            Controls.Add(titleBar);

            // 统计摘要
            lblSummary = new Label
            {
                Font = Theme.FrmDefault,
                ForeColor = Theme.TextBody,
                Location = new Point(15, 58),
                Size = new Size(530, 24),
                TextAlign = ContentAlignment.MiddleLeft
            };
            Controls.Add(lblSummary);

            dgv = new DataGridView
            {
                Location = new Point(15, 86),
                Size = new Size(530, 340),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            Theme.StyleDataGridView(dgv);

            var btnClose = Theme.CreateSecondaryButton("关  闭", 160, Theme.BtnSecH);
            btnClose.Location = new Point(200, 438);
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblSummary, dgv, btnClose });
        }

        private void LoadCoupons()
        {
            DataTable dt = DBHelper.GetDataTable(
                @"SELECT uc.id, c.name, c.type, c.value, c.min_amount, uc.status, uc.get_time
                  FROM user_coupons uc
                  JOIN coupons c ON c.id = uc.coupon_id
                  WHERE uc.user_id = " + CurrentUser.UserId + @"
                  ORDER BY uc.status, uc.get_time DESC");

            // 统计可用数量
            int available = 0, used = 0, expired = 0;
            foreach (DataRow r in dt.Rows)
            {
                int st = Convert.ToInt32(r["status"]);
                if (st == 0) available++;
                else if (st == 1) used++;
                else if (st == 2) expired++;
            }
            lblSummary.Text = $"共 {dt.Rows.Count} 张优惠券  |  可用 {available} 张  |  已使用 {used} 张  |  已过期 {expired} 张";
            if (available > 0)
                lblSummary.ForeColor = Theme.StatusPaid;
            else if (dt.Rows.Count > 0)
                lblSummary.ForeColor = Theme.TextMuted;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.DataSource = dt;

            if (dgv.Columns.Contains("id")) dgv.Columns["id"].Visible = false;
            if (dgv.Columns.Contains("name")) dgv.Columns["name"].HeaderText = "优惠券";
            if (dgv.Columns.Contains("type")) dgv.Columns["type"].Visible = false;
            if (dgv.Columns.Contains("value")) { dgv.Columns["value"].HeaderText = "面值"; dgv.Columns["value"].Width = 60; }
            if (dgv.Columns.Contains("min_amount")) { dgv.Columns["min_amount"].HeaderText = "最低消费"; dgv.Columns["min_amount"].Width = 70; dgv.Columns["min_amount"].DefaultCellStyle.Format = "¥#0"; }
            if (dgv.Columns.Contains("status")) { dgv.Columns["status"].HeaderText = "状态"; dgv.Columns["status"].Width = 60; }
            if (dgv.Columns.Contains("get_time")) { dgv.Columns["get_time"].HeaderText = "领取时间"; dgv.Columns["get_time"].Width = 100; }

            var descCol = new DataGridViewTextBoxColumn
            { Name = "desc", HeaderText = "优惠说明", FillWeight = 150, ReadOnly = true };
            dgv.Columns.Add(descCol);

            dgv.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var drv = dgv.Rows[e.RowIndex].DataBoundItem as DataRowView;
                if (drv == null) return;

                if (e.ColumnIndex == dgv.Columns["status"].Index)
                {
                    int st = Convert.ToInt32(drv["status"]);
                    e.Value = st switch { 0 => "可用", 1 => "已使用", 2 => "已过期", _ => "" };
                    e.CellStyle ??= new DataGridViewCellStyle();
                    e.CellStyle.ForeColor = st switch
                    {
                        0 => Theme.StatusPaid,
                        1 => Theme.StatusCancelled,
                        2 => Color.FromArgb(200, 180, 150),
                        _ => Color.Black
                    };
                }

                if (e.ColumnIndex == dgv.Columns["desc"].Index)
                {
                    string type = drv["type"].ToString() ?? "";
                    decimal val = Convert.ToDecimal(drv["value"]);
                    decimal min = Convert.ToDecimal(drv["min_amount"]);
                    e.Value = type == "discount"
                        ? $"打{val * 100:F0}折" + (min > 0 ? $"，满¥{min:F0}可用" : "")
                        : $"立减¥{val:F0}" + (min > 0 ? $"，满¥{min:F0}可用" : "");
                }

                if (e.ColumnIndex == dgv.Columns["value"].Index)
                {
                    string type = drv["type"].ToString() ?? "";
                    decimal val = Convert.ToDecimal(drv["value"]);
                    e.Value = type == "discount" ? $"{val * 100:F0}折" : $"¥{val:F0}";
                }
            };

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
