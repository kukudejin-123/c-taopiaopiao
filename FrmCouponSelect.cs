using CinemaBooking;
using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmCouponSelect : Form
    {
        private decimal _orderTotal;
        private DataGridView dgvCoupons;
        private Label lblNoCoupon;
        private Label lblHint;
        private Button btnUse;
        private Button btnSkip;
        private Panel topBar;

        public int SelectedUserCouponId { get; private set; }
        public decimal DiscountAmount { get; private set; }
        public bool UseCoupon { get; private set; }

        public FrmCouponSelect(decimal orderTotal)
        {
            _orderTotal = orderTotal;
            UseCoupon = false;
            DiscountAmount = 0;
            InitializeComponent();
            LoadCoupons();
        }

        private void InitializeComponent()
        {
            Text = "选择优惠券";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(500, 450);
            BackColor = Theme.BgLight;
            FormBorderStyle = FormBorderStyle.None;

            topBar = Theme.CreateTitleBar(500, "🎫  选择优惠券");
            Controls.Add(topBar);

            lblNoCoupon = new Label
            {
                Text = "暂无可用优惠券",
                Font = Theme.Body9,
                ForeColor = Theme.TextMuted,
                Location = new Point(0, 150),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };

            lblHint = new Label
            {
                Font = Theme.Body9,
                ForeColor = Theme.Danger,
                Location = new Point(20, 310),
                Size = new Size(460, 22),
                TextAlign = ContentAlignment.MiddleLeft
            };

            dgvCoupons = new DataGridView
            {
                Location = new Point(15, 60),
                Size = new Size(470, 250),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            Theme.StyleDataGridView(dgvCoupons);
            dgvCoupons.SelectionChanged += (s, e) =>
            {
                btnUse.Enabled = false;
                DiscountAmount = 0;
                lblHint.Text = "";
                if (dgvCoupons.SelectedRows.Count == 0) return;

                var row = dgvCoupons.SelectedRows[0].DataBoundItem as DataRowView;
                if (row == null) return;

                decimal minAmount = Convert.ToDecimal(row["min_amount"]);
                string type = row["type"]?.ToString() ?? "";
                decimal value = Convert.ToDecimal(row["value"]);

                if (_orderTotal < minAmount)
                {
                    lblHint.Text = $"⚠ 订单金额 ¥{_orderTotal:F2} 未满 ¥{minAmount:F2}，无法使用此优惠券";
                    btnUse.BackColor = Theme.BtnCancelBg;
                }
                else
                {
                    if (type == "discount")
                        DiscountAmount = _orderTotal - _orderTotal * value;
                    else
                        DiscountAmount = value;
                    if (DiscountAmount > _orderTotal) DiscountAmount = _orderTotal;
                    btnUse.Enabled = true;
                    lblHint.Text = $"当前优惠：-¥{DiscountAmount:F2}";
                    btnUse.BackColor = Theme.Gold;
                }
            };

            btnUse = Theme.CreatePrimaryButton("使用优惠券", 150, 38);
            btnUse.Location = new Point(95, 340);
            btnUse.Enabled = false;
            btnUse.Click += (s, e) =>
            {
                if (dgvCoupons.SelectedRows.Count == 0) return;
                var row = dgvCoupons.SelectedRows[0].DataBoundItem as DataRowView;
                if (row == null) return;
                decimal minAmount = Convert.ToDecimal(row["min_amount"]);
                if (_orderTotal < minAmount)
                {
                    MessageBox.Show($"订单金额 ¥{_orderTotal:F2} 未达到优惠券最低消费 ¥{minAmount:F2}，无法使用。",
                        "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                SelectedUserCouponId = Convert.ToInt32(row["id"]);
                UseCoupon = true;
                DialogResult = DialogResult.OK;
                Close();
            };

            btnSkip = Theme.CreateSecondaryButton("不使用优惠券", 150, 38);
            btnSkip.Location = new Point(255, 340);
            btnSkip.Click += (s, e) => { UseCoupon = false; DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { dgvCoupons, btnUse, btnSkip, lblNoCoupon, lblHint });
        }

        private void LoadCoupons()
        {
            DataTable dt = DBHelper.GetDataTable(
                @"SELECT uc.id, c.name, c.type, c.value, c.min_amount
                  FROM user_coupons uc
                  JOIN coupons c ON c.id = uc.coupon_id
                  WHERE uc.user_id = " + CurrentUser.UserId + @" AND uc.status = 0
                    AND c.status = 1
                  ORDER BY c.min_amount DESC");

            if (dt.Rows.Count == 0)
            {
                dgvCoupons.Visible = false;
                lblNoCoupon.Visible = true;
                btnUse.Enabled = false;
                return;
            }

            dgvCoupons.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvCoupons.DataSource = dt;

            if (dgvCoupons.Columns.Contains("id")) dgvCoupons.Columns["id"].Visible = false;
            if (dgvCoupons.Columns.Contains("name")) dgvCoupons.Columns["name"].HeaderText = "优惠券";
            if (dgvCoupons.Columns.Contains("type")) dgvCoupons.Columns["type"].Visible = false;
            if (dgvCoupons.Columns.Contains("value")) dgvCoupons.Columns["value"].Visible = false;
            if (dgvCoupons.Columns.Contains("min_amount"))
            {
                dgvCoupons.Columns["min_amount"].HeaderText = "最低消费";
                dgvCoupons.Columns["min_amount"].DefaultCellStyle.Format = "¥#0.00";
            }

            var descCol = new DataGridViewTextBoxColumn
            { Name = "desc", HeaderText = "优惠描述", FillWeight = 200, ReadOnly = true };
            dgvCoupons.Columns.Add(descCol);

            dgvCoupons.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == dgvCoupons.Columns["desc"].Index && e.RowIndex >= 0)
                {
                    var drv = dgvCoupons.Rows[e.RowIndex].DataBoundItem as DataRowView;
                    if (drv == null) return;
                    string type = drv["type"].ToString() ?? "";
                    decimal val = Convert.ToDecimal(drv["value"]);
                    decimal min = Convert.ToDecimal(drv["min_amount"]);
                    if (type == "discount")
                        e.Value = $"打{val * 100:F0}折" + (min > 0 ? $"（满¥{min:F0}可用）" : "");
                    else
                        e.Value = $"立减¥{val:F0}" + (min > 0 ? $"（满¥{min:F0}可用）" : "");
                    if (_orderTotal < min)
                    {
                        e.CellStyle ??= new DataGridViewCellStyle();
                        e.CellStyle.ForeColor = Theme.TextMuted;
                    }
                }
            };

            dgvCoupons.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
