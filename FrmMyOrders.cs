using CinemaBooking;
using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmMyOrders : Form
    {
        private DataGridView dgvOrders;
        private Button btnCancelOrder;
        private Button btnRefundOrder;
        private Button btnPayOrder;
        private Button btnRefresh;
        private Panel topBar;
        private Label lblTitle;
        private Label lblEmpty;

        public FrmMyOrders()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void InitializeComponent()
        {
            Text = "我的订单";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(880, 600);
            BackColor = Theme.BgLight;
            Font = Theme.FrmDefault;

            topBar = Theme.CreateTitleBar(880, $"📋  我的订单  —  {CurrentUser.Username}", false);
            Controls.Add(topBar);
            // Add close button manually since CreateTitleBar with showClose=false
            var btnClose = new Label
            {
                Text = "✕", Font = new Font(Theme.FontName, 12f, FontStyle.Bold),
                ForeColor = Theme.TextLight, Location = new Point(848, 12),
                Size = new Size(24, 24), TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => Close();
            btnClose.MouseEnter += (s, e) => btnClose.ForeColor = Color.White;
            btnClose.MouseLeave += (s, e) => btnClose.ForeColor = Theme.TextLight;
            topBar.Controls.Add(btnClose);

            lblEmpty = new Label
            {
                Text = "暂无订单，快去购票吧~", Font = Theme.Heading12,
                ForeColor = Theme.TextMuted, Location = new Point(0, 200), Size = new Size(880, 40),
                TextAlign = ContentAlignment.MiddleCenter, Visible = false
            };

            dgvOrders = new DataGridView
            {
                Location = new Point(15, 65), Size = new Size(850, 450),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            Theme.StyleDataGridView(dgvOrders);
            dgvOrders.RowTemplate.Height = 36;
            dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;

            btnCancelOrder = Theme.CreateDangerButton("取消订单", 130, 38);
            btnCancelOrder.Location = new Point(150, 530);
            btnCancelOrder.Enabled = false;
            btnCancelOrder.Click += BtnCancelOrder_Click;

            btnPayOrder = Theme.CreatePrimaryButton("去支付", 130, 38);
            btnPayOrder.Location = new Point(300, 530);
            btnPayOrder.Enabled = false;
            btnPayOrder.Click += BtnPayOrder_Click;

            btnRefundOrder = Theme.CreateDangerButton("申  退", 130, 38);
            btnRefundOrder.Location = new Point(450, 530);
            btnRefundOrder.Enabled = false;
            btnRefundOrder.Click += BtnRefundOrder_Click;

            btnRefresh = Theme.CreateSecondaryButton("刷  新", 130, 38);
            btnRefresh.Location = new Point(600, 530);
            btnRefresh.Click += (s, e) => LoadOrders();

            Controls.AddRange(new Control[] { dgvOrders, btnCancelOrder, btnPayOrder, btnRefundOrder, btnRefresh, lblEmpty });
        }

        private bool _cellFormattingWired;

        private void LoadOrders()
        {
            ExpireTimedOutOrders();

            DataTable dt = DBHelper.GetDataTable(
                @"SELECT o.id, o.order_no, o.total_amount, o.pay_amount, o.order_status, o.order_time,
                         m.title AS movie_title, c.name AS cinema_name,
                         ch.hall_name, s.show_date, s.start_time,
                         (SELECT GROUP_CONCAT(oi.seat_code ORDER BY oi.seat_code SEPARATOR ',')
                          FROM order_items oi WHERE oi.order_id = o.id) AS seat_info
                  FROM orders o
                  JOIN screenings s ON s.id = o.screening_id
                  JOIN movies m ON m.id = s.movie_id
                  JOIN cinema_halls ch ON ch.id = s.hall_id
                  JOIN cinemas c ON c.id = ch.cinema_id
                  WHERE o.user_id = " + CurrentUser.UserId + @"
                  ORDER BY o.order_time DESC");

            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvOrders.DataSource = dt;

            if (dt.Rows.Count == 0)
            { dgvOrders.Visible = false; lblEmpty.Visible = true; btnCancelOrder.Enabled = false; btnPayOrder.Enabled = false; return; }
            dgvOrders.Visible = true; lblEmpty.Visible = false;

            if (dgvOrders.Columns.Contains("id")) dgvOrders.Columns["id"].Visible = false;
            if (dgvOrders.Columns.Contains("order_no")) dgvOrders.Columns["order_no"].HeaderText = "订单号";
            if (dgvOrders.Columns.Contains("movie_title")) dgvOrders.Columns["movie_title"].HeaderText = "电影";
            if (dgvOrders.Columns.Contains("cinema_name")) dgvOrders.Columns["cinema_name"].HeaderText = "影院";
            if (dgvOrders.Columns.Contains("hall_name")) dgvOrders.Columns["hall_name"].HeaderText = "影厅";
            if (dgvOrders.Columns.Contains("show_date")) dgvOrders.Columns["show_date"].HeaderText = "日期";
            if (dgvOrders.Columns.Contains("start_time")) dgvOrders.Columns["start_time"].HeaderText = "时间";
            if (dgvOrders.Columns.Contains("seat_info")) dgvOrders.Columns["seat_info"].HeaderText = "座位";
            if (dgvOrders.Columns.Contains("total_amount"))
            { dgvOrders.Columns["total_amount"].HeaderText = "金额"; dgvOrders.Columns["total_amount"].DefaultCellStyle.Format = "¥#0.00"; }
            if (dgvOrders.Columns.Contains("order_status"))
            { dgvOrders.Columns["order_status"].HeaderText = "状态"; dgvOrders.Columns["order_status"].Width = 80; }
            if (dgvOrders.Columns.Contains("order_time")) dgvOrders.Columns["order_time"].HeaderText = "下单时间";

            if (!_cellFormattingWired)
            {
                dgvOrders.CellFormatting += DgvOrders_CellFormatting;
                _cellFormattingWired = true;
            }

            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void DgvOrders_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            var col = dgvOrders.Columns["order_status"];
            if (col == null || e.ColumnIndex != col.Index || e.Value == null) return;
            int status = Convert.ToInt32(e.Value);
            e.Value = status switch { 0 => "待支付", 1 => "已支付", 2 => "已取消", 3 => "已退款", _ => "未知" };
            e.CellStyle ??= new DataGridViewCellStyle();
            e.CellStyle.ForeColor = status switch
            {
                0 => Theme.StatusPending, 1 => Theme.StatusPaid,
                2 => Theme.StatusCancelled, 3 => Theme.StatusRefunded, _ => Color.Black
            };
        }

        private void DgvOrders_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) { btnCancelOrder.Enabled = false; btnPayOrder.Enabled = false; btnRefundOrder.Enabled = false; return; }
            var row = dgvOrders.SelectedRows[0].DataBoundItem as DataRowView;
            if (row == null) { btnCancelOrder.Enabled = false; btnPayOrder.Enabled = false; btnRefundOrder.Enabled = false; return; }
            int status = Convert.ToInt32(row["order_status"]);
            btnCancelOrder.Enabled = status == 0;
            btnPayOrder.Enabled = status == 0;
            btnRefundOrder.Enabled = status == 1 && CanRefund(row);
        }

        private bool CanRefund(DataRowView row)
        {
            int screeningId = 0;
            DataTable dt = DBHelper.GetDataTable("SELECT screening_id FROM orders WHERE id=" + Convert.ToInt32(row["id"]));
            if (dt.Rows.Count > 0) screeningId = Convert.ToInt32(dt.Rows[0]["screening_id"]);
            if (screeningId == 0) return false;

            DataTable check = DBHelper.GetDataTable(
                "SELECT CONCAT(show_date, ' ', start_time) AS show_time FROM screenings WHERE id=" + screeningId);
            if (check.Rows.Count == 0) return false;

            if (DateTime.TryParse(check.Rows[0]["show_time"]?.ToString(), out DateTime showTime))
                return DateTime.Now < showTime;
            return false;
        }

        private void BtnCancelOrder_Click(object? sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            var row = dgvOrders.SelectedRows[0].DataBoundItem as DataRowView;
            if (row == null) return;
            int orderId = Convert.ToInt32(row["id"]);
            string orderNo = row["order_no"]?.ToString() ?? "";

            if (MessageBox.Show($"确定取消订单 {orderNo}？\n取消后不可恢复。", "确认取消",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            DataTable items = DBHelper.GetDataTable("SELECT COUNT(*) AS cnt FROM order_items WHERE order_id=" + orderId);
            int seatCount = items.Rows.Count > 0 ? Convert.ToInt32(items.Rows[0]["cnt"]) : 0;
            DataTable orderDt = DBHelper.GetDataTable("SELECT screening_id FROM orders WHERE id=" + orderId);
            int screeningId = orderDt.Rows.Count > 0 ? Convert.ToInt32(orderDt.Rows[0]["screening_id"]) : 0;

            DBHelper.ExecuteNonQuery("UPDATE orders SET order_status=2, updated_at=NOW() WHERE id=" + orderId);
            if (screeningId > 0 && seatCount > 0)
                DBHelper.ExecuteNonQuery("UPDATE screenings SET remaining_seats=remaining_seats+" + seatCount + " WHERE id=" + screeningId);

            // 回退积分
            decimal totalAmount = Convert.ToDecimal(row["total_amount"]);
            int earnedPoints = Math.Max(1, (int)(totalAmount / 10));
            DBHelper.ExecuteNonQuery("UPDATE users SET points = GREATEST(points - " + earnedPoints + ", 0) WHERE id=" + CurrentUser.UserId);
            CurrentUser.Points = Math.Max(CurrentUser.Points - earnedPoints, 0);

            // 恢复优惠券
            DBHelper.ExecuteNonQuery("UPDATE user_coupons SET status=0, use_time=NULL, order_id=NULL WHERE order_id=" + orderId);

            MessageBox.Show("订单已取消", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }

        private void BtnPayOrder_Click(object? sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            var row = dgvOrders.SelectedRows[0].DataBoundItem as DataRowView;
            if (row == null) return;
            int orderId = Convert.ToInt32(row["id"]);
            string orderNo = row["order_no"]?.ToString() ?? "";
            decimal payAmount = Convert.ToDecimal(row["pay_amount"]);

            if (MessageBox.Show($"确认支付订单 {orderNo}？\n支付金额：¥{payAmount:F2}", "确认支付",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            DBHelper.ExecuteNonQuery("UPDATE orders SET order_status=1, pay_time=NOW(), updated_at=NOW() WHERE id=" + orderId);

            decimal totalAmount = Convert.ToDecimal(row["total_amount"]);
            int earnPoints = Math.Max(1, (int)(totalAmount / 10));
            CurrentUser.Points += earnPoints;
            DBHelper.ExecuteNonQuery("UPDATE users SET points = points + " + earnPoints + " WHERE id=" + CurrentUser.UserId);

            MessageBox.Show($"支付成功！\n获得积分：+{earnPoints}", "支付成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }

        private void BtnRefundOrder_Click(object? sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            var row = dgvOrders.SelectedRows[0].DataBoundItem as DataRowView;
            if (row == null) return;

            int orderId = Convert.ToInt32(row["id"]);
            string orderNo = row["order_no"]?.ToString() ?? "";
            decimal payAmount = Convert.ToDecimal(row["total_amount"]);

            // 从数据库检查场次放映时间
            DataTable screeningDt = DBHelper.GetDataTable(
                @"SELECT CONCAT(s.show_date, ' ', s.start_time) AS show_time
                  FROM orders o JOIN screenings s ON s.id = o.screening_id WHERE o.id=" + orderId);
            if (screeningDt.Rows.Count == 0) return;
            if (!DateTime.TryParse(screeningDt.Rows[0]["show_time"]?.ToString(), out DateTime showTime) || DateTime.Now >= showTime)
            {
                MessageBox.Show("场次已开始放映，无法退款", "退款失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"确定退款订单 {orderNo}？\n退款金额：¥{payAmount:F2}\n退款后不可恢复。", "确认退款",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            // 恢复场次余座
            DataTable items = DBHelper.GetDataTable("SELECT COUNT(*) AS cnt FROM order_items WHERE order_id=" + orderId);
            int seatCount = items.Rows.Count > 0 ? Convert.ToInt32(items.Rows[0]["cnt"]) : 0;
            DataTable orderDt = DBHelper.GetDataTable("SELECT screening_id, pay_amount, discount_amount FROM orders WHERE id=" + orderId);
            if (orderDt.Rows.Count == 0) return;
            int screeningId = Convert.ToInt32(orderDt.Rows[0]["screening_id"]);
            decimal orderPayAmount = Convert.ToDecimal(orderDt.Rows[0]["pay_amount"]);

            // 更新订单状态为已退款
            DBHelper.ExecuteNonQuery("UPDATE orders SET order_status=3, updated_at=NOW() WHERE id=" + orderId);

            // 恢复场次余座
            if (screeningId > 0 && seatCount > 0)
                DBHelper.ExecuteNonQuery("UPDATE screenings SET remaining_seats=remaining_seats+" + seatCount + " WHERE id=" + screeningId);

            // 回退积分（按 total_amount 计算，与下单时一致）
            decimal totalAmount = Convert.ToDecimal(row["total_amount"]);
            int earnedPoints = Math.Max(1, (int)(totalAmount / 10));
            DBHelper.ExecuteNonQuery("UPDATE users SET points = GREATEST(points - " + earnedPoints + ", 0) WHERE id=" + CurrentUser.UserId);
            CurrentUser.Points = Math.Max(CurrentUser.Points - earnedPoints, 0);

            // 恢复优惠券（如果使用了优惠券）
            DBHelper.ExecuteNonQuery("UPDATE user_coupons SET status=0, use_time=NULL, order_id=NULL WHERE order_id=" + orderId);

            MessageBox.Show($"退款成功！\n退款金额：¥{orderPayAmount:F2}\n已回退积分：{earnedPoints}", "退款成功",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }

        private void ExpireTimedOutOrders()
        {
            DBHelper.ExpireTimedOutOrders();
            // 刷新当前用户积分
            DataTable userDt = DBHelper.GetDataTable("SELECT points FROM users WHERE id=" + CurrentUser.UserId);
            if (userDt.Rows.Count > 0)
                CurrentUser.Points = Convert.ToInt32(userDt.Rows[0]["points"]);
        }
    }
}
