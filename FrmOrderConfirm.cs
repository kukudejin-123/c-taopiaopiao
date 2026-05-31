using CinemaBooking;
using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmOrderConfirm : Form
    {
        private int _screeningId;
        private string _movieTitle;
        private List<(int seatId, string seatCode, decimal price)> _seatDetails;
        private decimal _totalAmount;
        private decimal _payAmount;
        private decimal _discountAmount;
        private int _usedCouponId;
        private bool _useCoupon;

        private Label lblMovie, lblCinema, lblHall, lblTime, lblUser, lblSeats;
        private Label lblTotalPrice, lblDiscount, lblPayPrice, lblCouponTip, lblPoints;
        private Button btnCoupon, btnConfirm, btnCancel;

        public FrmOrderConfirm(int screeningId, string movieTitle,
            List<(int seatId, string seatCode, decimal price)> seatDetails, decimal totalAmount)
        {
            _screeningId = screeningId;
            _movieTitle = movieTitle;
            _seatDetails = seatDetails;
            _totalAmount = totalAmount;
            _payAmount = totalAmount;
            _discountAmount = 0;
            _useCoupon = false;
            _usedCouponId = 0;
            InitializeComponent();
            LoadOrderInfo();
        }

        private void InitializeComponent()
        {
            Text = "确认订单";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(480, 620);
            BackColor = Theme.BgLight;
            Font = Theme.FrmDefault;
            FormBorderStyle = FormBorderStyle.None;

            var titleBar = Theme.CreateTitleBar(480, "✓  订单确认");
            Controls.Add(titleBar);

            // 订单详情卡片
            var card = Theme.CreateCard(20, 62, 440, 200);
            int lineY = 14;
            lblMovie = AddInfoRow(card, "电  影", lineY); lineY += 26;
            lblCinema = AddInfoRow(card, "影  院", lineY); lineY += 26;
            lblHall = AddInfoRow(card, "影  厅", lineY); lineY += 26;
            lblTime = AddInfoRow(card, "时  间", lineY); lineY += 26;
            lblUser = AddInfoRow(card, "用  户", lineY); lineY += 26;
            lblSeats = AddInfoRow(card, "座  位", lineY);
            Controls.Add(card);

            // 金额卡片
            var priceCard = Theme.CreateCard(20, 275, 440, 100);
            lblTotalPrice = new Label
            {
                Text = $"原价：¥{_totalAmount:F2}", Font = Theme.FrmDefault,
                ForeColor = Theme.TextMuted, Location = new Point(20, 14), Size = new Size(400, 22)
            };
            priceCard.Controls.Add(lblTotalPrice);

            lblDiscount = new Label
            {
                Text = "优惠：-¥0.00", Font = Theme.FrmDefault,
                ForeColor = Theme.Success, Location = new Point(20, 38), Size = new Size(300, 22)
            };
            priceCard.Controls.Add(lblDiscount);

            lblPayPrice = new Label
            {
                Text = $"实付：¥{_payAmount:F2}", Font = new Font(Theme.FontName, 16f, FontStyle.Bold),
                ForeColor = Theme.Danger, Location = new Point(20, 62), Size = new Size(400, 30)
            };
            priceCard.Controls.Add(lblPayPrice);
            Controls.Add(priceCard);

            // 优惠券入口卡片
            var couponPanel = Theme.CreateCard(20, 388, 440, 50);
            lblCouponTip = new Label
            {
                Text = "🎫  选择优惠券", Font = Theme.FrmDefault,
                ForeColor = Theme.Gold, Location = new Point(18, 12), Size = new Size(300, 26),
                Cursor = Cursors.Hand
            };
            lblCouponTip.Click += (s, e) => OpenCouponSelect();
            lblCouponTip.MouseEnter += (s, e) => lblCouponTip.ForeColor = Theme.GoldHover;
            lblCouponTip.MouseLeave += (s, e) => lblCouponTip.ForeColor = Theme.Gold;
            couponPanel.Controls.Add(lblCouponTip);

            btnCoupon = new Button
            {
                Text = "选券 〉", Font = Theme.Body8, Location = new Point(330, 8), Size = new Size(90, 32),
                FlatStyle = FlatStyle.Flat, BackColor = Theme.Gold, ForeColor = Color.White,
                Cursor = Cursors.Hand, FlatAppearance = { BorderSize = 0 }
            };
            btnCoupon.Click += (s, e) => OpenCouponSelect();
            btnCoupon.MouseEnter += (s, e) => btnCoupon.BackColor = Theme.GoldHover;
            btnCoupon.MouseLeave += (s, e) => btnCoupon.BackColor = Theme.Gold;
            couponPanel.Controls.Add(btnCoupon);
            Controls.Add(couponPanel);

            // 积分
            lblPoints = new Label
            {
                Text = $"⭐ 当前积分：{CurrentUser.Points}  |  本单可得 +{Math.Max(1, (int)(_totalAmount / 10))} 积分",
                Font = Theme.Body8, ForeColor = Theme.TextMuted,
                Location = new Point(20, 445), Size = new Size(440, 20)
            };

            // 按钮
            btnConfirm = Theme.CreatePrimaryButton("✓  确认下单", 210, 46);
            btnConfirm.Location = new Point(20, 475);
            btnConfirm.Click += (s, e) => { CreateOrder(); };

            btnCancel = Theme.CreateSecondaryButton("返回修改", 210, 46);
            btnCancel.Location = new Point(250, 475);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var lblFooter = new Label
            {
                Text = "放映前可退款，放映开始后不可退。请在30分钟内完成支付",
                Font = Theme.Body8, ForeColor = Theme.TextMuted,
                Location = new Point(0, 535), Size = new Size(480, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.AddRange(new Control[] { lblPoints, btnConfirm, btnCancel, lblFooter });
        }

        private Label AddInfoRow(Panel parent, string label, int y)
        {
            var lbl = new Label
            {
                Text = label, Font = Theme.Body9, ForeColor = Theme.TextMuted,
                Location = new Point(16, y), Size = new Size(50, 24)
            };
            parent.Controls.Add(lbl);

            var val = new Label
            {
                Font = Theme.FrmDefault, ForeColor = Theme.TextBody,
                Location = new Point(66, y), Size = new Size(358, 24)
            };
            parent.Controls.Add(val);
            return val;
        }

        private void LoadOrderInfo()
        {
            DataTable dt = DBHelper.GetDataTable(
                @"SELECT s.show_date, s.start_time, s.end_time, s.base_price,
                         c.name AS cinema_name, c.address, ch.hall_name, ch.hall_type
                  FROM screenings s
                  JOIN cinema_halls ch ON ch.id = s.hall_id
                  JOIN cinemas c ON c.id = ch.cinema_id
                  WHERE s.id = " + _screeningId);
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];

            lblMovie.Text = _movieTitle;
            lblCinema.Text = $"{row["cinema_name"]}（{row["address"]}）";
            lblHall.Text = $"{row["hall_name"]}  |  {row["hall_type"]}";
            lblTime.Text = $"{row["show_date"]}   {row["start_time"]} ~ {row["end_time"]}";
            lblUser.Text = $"{CurrentUser.Username}  |  {CurrentUser.Phone}";

            var seatLines = new List<string>();
            foreach (var s in _seatDetails) seatLines.Add($"{s.seatCode}(¥{s.price:F2})");
            lblSeats.Text = string.Join("、", seatLines);

            int earnPoints = Math.Max(1, (int)(_totalAmount / 10));
            lblPoints.Text = $"⭐ 积分：{CurrentUser.Points}  |  本单可得 +{earnPoints} 积分";
        }

        private void OpenCouponSelect()
        {
            var couponForm = new FrmCouponSelect(_totalAmount);
            if (couponForm.ShowDialog() == DialogResult.OK && couponForm.UseCoupon)
            {
                _useCoupon = true;
                _usedCouponId = couponForm.SelectedUserCouponId;
                _discountAmount = couponForm.DiscountAmount;
                _payAmount = _totalAmount - _discountAmount;
                if (_payAmount < 0) _payAmount = 0;

                lblDiscount.Text = $"优惠：-¥{_discountAmount:F2}";
                lblPayPrice.Text = $"实付：¥{_payAmount:F2}";
                lblCouponTip.Text = "🎫  已使用优惠券";
                lblCouponTip.ForeColor = Theme.Success;
                btnCoupon.Text = "已选 ✓";
                btnCoupon.BackColor = Theme.Success;
            }
        }

        private void CreateOrder()
        {
            string orderNo = "OD" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(10, 99);
            var orderParams = new Dictionary<string, object>
            {
                ["@order_no"] = orderNo, ["@user_id"] = CurrentUser.UserId,
                ["@screening_id"] = _screeningId, ["@total_amount"] = _totalAmount,
                ["@pay_amount"] = _payAmount, ["@discount_amount"] = _discountAmount,
                ["@order_status"] = 0,
                ["@order_time"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            DBHelper.ExecuteNonQuery(
                @"INSERT INTO orders (order_no, user_id, screening_id, total_amount, pay_amount,
                  discount_amount, order_status, order_time, created_at, updated_at)
                  VALUES (@order_no, @user_id, @screening_id, @total_amount, @pay_amount,
                  @discount_amount, @order_status, @order_time, NOW(), NOW())", orderParams);

            object? orderIdObj = DBHelper.ExecuteScalar("SELECT LAST_INSERT_ID()", new Dictionary<string, object>());
            if (orderIdObj == null || orderIdObj == DBNull.Value)
            { MessageBox.Show("订单创建失败", "错误"); return; }
            int orderId = Convert.ToInt32(orderIdObj);

            foreach (var seat in _seatDetails)
            {
                DBHelper.ExecuteNonQuery(
                    @"INSERT INTO order_items (order_id, seat_id, seat_price, seat_code, created_at)
                      VALUES (@order_id, @seat_id, @seat_price, @seat_code, NOW())",
                    new Dictionary<string, object> { ["@order_id"] = orderId, ["@seat_id"] = seat.seatId,
                        ["@seat_price"] = seat.price, ["@seat_code"] = seat.seatCode });
            }

            DBHelper.ExecuteNonQuery(
                @"UPDATE screenings SET remaining_seats = remaining_seats - @count
                  WHERE id = @screening_id AND remaining_seats >= @count",
                new Dictionary<string, object> { ["@count"] = _seatDetails.Count, ["@screening_id"] = _screeningId });

            if (_useCoupon && _usedCouponId > 0)
                DBHelper.ExecuteNonQuery(
                    @"UPDATE user_coupons SET status=1, use_time=NOW(), order_id=@order_id WHERE id=@id",
                    new Dictionary<string, object> { ["@id"] = _usedCouponId, ["@order_id"] = orderId });

            string couponMsg = _useCoupon ? $"\n已使用优惠券，省 ¥{_discountAmount:F2}" : "";
            var result = MessageBox.Show(
                $"订单已创建，请在30分钟内完成支付！\n订单号：{orderNo}\n实付：¥{_payAmount:F2}{couponMsg}\n\n是否立即支付？",
                "订单创建成功", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                PayOrder(orderId, orderNo);
            }
            else
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void PayOrder(int orderId, string orderNo)
        {
            DBHelper.ExecuteNonQuery(
                "UPDATE orders SET order_status=1, pay_time=NOW(), updated_at=NOW() WHERE id=" + orderId);

            int earnPoints = Math.Max(1, (int)(_totalAmount / 10));
            CurrentUser.Points += earnPoints;
            DBHelper.ExecuteNonQuery("UPDATE users SET points = points + @points WHERE id = @uid",
                new Dictionary<string, object> { ["@points"] = earnPoints, ["@uid"] = CurrentUser.UserId });

            string couponMsg = _useCoupon ? $"\n已使用优惠券，省 ¥{_discountAmount:F2}" : "";
            MessageBox.Show($"支付成功！\n订单号：{orderNo}\n实付：¥{_payAmount:F2}{couponMsg}\n获得积分：+{earnPoints}",
                "支付成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
