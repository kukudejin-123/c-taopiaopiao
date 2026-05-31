using CinemaBooking;
using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmSeatSelection : Form
    {
        private int _screeningId;
        private string _movieTitle;
        private int _hallId;
        private decimal _basePrice;

        private Panel seatPanel;
        private Panel infoPanel;
        private Panel screenBar;
        private Label lblTitle;
        private Label lblSelected;
        private Label lblPrice;
        private Label lblSeatCount;
        private Button btnConfirm;
        private Button btnCancel;
        private Panel topBar;

        private Dictionary<int, Button> seatButtons = new();
        private HashSet<int> selectedSeatIds = new();
        private DataTable seatsData;

        public FrmSeatSelection(int screeningId, string movieTitle)
        {
            _screeningId = screeningId;
            _movieTitle = movieTitle;
            InitializeComponent();
            LoadScreeningInfo();
            LoadSeats();
        }

        private void InitializeComponent()
        {
            Text = $"选座 - {_movieTitle}";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(880, 660);
            BackColor = Theme.BgLight;
            Font = new Font("微软雅黑", 9);

            // 顶部栏
            topBar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(880, 48),
                BackColor = Theme.DarkNavy
            };

            var lblTopLogo = new Label
            {
                Text = "元宝电影院",
                Font = new Font("微软雅黑", 12, FontStyle.Bold),
                ForeColor = Theme.GoldLight,
                Location = new Point(20, 10),
                Size = new Size(120, 28)
            };
            topBar.Controls.Add(lblTopLogo);

            lblTitle = new Label
            {
                Location = new Point(150, 12),
                Size = new Size(700, 26),
                Font = new Font("微软雅黑", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 200, 220),
                TextAlign = ContentAlignment.MiddleLeft
            };
            topBar.Controls.Add(lblTitle);

            // 座位区域
            var seatContainer = new Panel
            {
                Location = new Point(15, 60),
                Size = new Size(610, 540),
                BackColor = Color.FromArgb(40, 40, 65),
                BorderStyle = BorderStyle.None
            };

            // 屏幕
            screenBar = new Panel
            {
                Location = new Point(30, 20),
                Size = new Size(550, 36),
                BackColor = Color.FromArgb(60, 60, 90)
            };
            screenBar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(Color.FromArgb(60, 60, 90));
                g.FillRectangle(brush, screenBar.ClientRectangle);
                TextRenderer.DrawText(g, "SCREEN  银  幕",
                    new Font("微软雅黑", 10, FontStyle.Bold),
                    screenBar.ClientRectangle, Color.FromArgb(180, 180, 200),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            seatContainer.Controls.Add(screenBar);

            seatPanel = new Panel
            {
                Location = new Point(10, 70),
                Size = new Size(590, 460),
                BackColor = Color.FromArgb(40, 40, 65)
            };
            seatContainer.Controls.Add(seatPanel);

            // 信息面板
            infoPanel = new Panel
            {
                Location = new Point(640, 60),
                Size = new Size(225, 490),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            infoPanel.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, infoPanel.ClientRectangle,
                    Theme.Border, ButtonBorderStyle.Solid);
            };

            var infoHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(225, 36),
                BackColor = Theme.Gold
            };
            infoHeader.Controls.Add(new Label
            {
                Text = "📋  选座信息",
                Font = new Font("微软雅黑", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(12, 8),
                Size = new Size(200, 20)
            });
            infoPanel.Controls.Add(infoHeader);

            // 图例
            int legendY = 50;
            AddLegendItem(infoPanel, "● 可选座位", Color.FromArgb(100, 200, 120), legendY);
            AddLegendItem(infoPanel, "● 已选座位", Color.FromArgb(80, 160, 255), legendY + 28);
            AddLegendItem(infoPanel, "● 已售座位", Color.FromArgb(180, 180, 190), legendY + 56);
            AddLegendItem(infoPanel, "● VIP座位", Color.FromArgb(255, 140, 60), legendY + 84);

            lblSelected = new Label
            {
                Text = "暂未选择座位",
                Location = new Point(14, 185),
                Size = new Size(200, 40),
                Font = new Font("微软雅黑", 9),
                ForeColor = Color.FromArgb(120, 120, 140)
            };
            infoPanel.Controls.Add(lblSelected);

            lblSeatCount = new Label
            {
                Text = "",
                Location = new Point(14, 220),
                Size = new Size(200, 22),
                Font = new Font("微软雅黑", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 80)
            };
            infoPanel.Controls.Add(lblSeatCount);

            var separator = new Panel
            {
                Location = new Point(15, 255),
                Size = new Size(195, 1),
                BackColor = Color.FromArgb(230, 230, 240)
            };
            infoPanel.Controls.Add(separator);

            lblPrice = new Label
            {
                Text = "¥0.00",
                Location = new Point(14, 268),
                Size = new Size(200, 36),
                Font = new Font("微软雅黑", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 80, 60)
            };
            infoPanel.Controls.Add(lblPrice);

            var lblPriceLabel = new Label
            {
                Text = "合计金额",
                Location = new Point(14, 302),
                Size = new Size(200, 18),
                Font = new Font("微软雅黑", 8),
                ForeColor = Color.FromArgb(150, 150, 170)
            };
            infoPanel.Controls.Add(lblPriceLabel);

            btnConfirm = Theme.CreatePrimaryButton("确认选座", 225, 42);
            btnConfirm.Location = new Point(0, 380);
            btnConfirm.Enabled = false;
            btnConfirm.Click += BtnConfirm_Click;
            infoPanel.Controls.Add(btnConfirm);

            btnCancel = Theme.CreateSecondaryButton("返回", 225, 36);
            btnCancel.Location = new Point(0, 430);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            infoPanel.Controls.Add(btnCancel);

            // 底部提示
            var lblTip = new Label
            {
                Text = "💡 提示：最多可选6个座位，点击座位切换选择",
                Font = new Font("微软雅黑", 8),
                ForeColor = Color.FromArgb(160, 160, 180),
                Location = new Point(20, 630),
                Size = new Size(500, 20)
            };

            Controls.AddRange(new Control[] { topBar, seatContainer, infoPanel, lblTip });
        }

        private void AddLegendItem(Panel parent, string text, Color color, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(16, y),
                Size = new Size(200, 22),
                Font = new Font("微软雅黑", 9),
                ForeColor = color
            };
            parent.Controls.Add(lbl);
        }

        private void LoadScreeningInfo()
        {
            DataTable dt = DBHelper.GetDataTable(
                @"SELECT s.hall_id, s.base_price, s.show_date, s.start_time, s.end_time,
                         ch.hall_name, ch.hall_type, c.name AS cinema_name
                  FROM screenings s
                  JOIN cinema_halls ch ON ch.id = s.hall_id
                  JOIN cinemas c ON c.id = ch.cinema_id
                  WHERE s.id = " + _screeningId);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("场次不存在");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            var row = dt.Rows[0];
            _hallId = Convert.ToInt32(row["hall_id"]);
            _basePrice = Convert.ToDecimal(row["base_price"]);
            lblTitle.Text = $"{row["cinema_name"]}  |  {row["hall_name"]}({row["hall_type"]})  |  " +
                           $"{row["show_date"]}  {row["start_time"]}~{row["end_time"]}";
        }

        private void LoadSeats()
        {
            DBHelper.ExpireTimedOutOrders();
            seatsData = DBHelper.GetDataTable(
                @"SELECT id, seat_code, row_num, col_num, seat_type, price_multiplier
                  FROM seats WHERE hall_id = " + _hallId + " ORDER BY row_num, col_num");

            DataTable soldSeats = DBHelper.GetDataTable(
                @"SELECT oi.seat_id FROM order_items oi
                  JOIN orders o ON o.id = oi.order_id
                  WHERE o.screening_id = " + _screeningId + " AND o.order_status IN (0, 1)");

            var soldSeatIds = new HashSet<int>();
            foreach (DataRow r in soldSeats.Rows)
                soldSeatIds.Add(Convert.ToInt32(r["seat_id"]));

            seatPanel.Controls.Clear();
            seatButtons.Clear();

            int btnW = 46;
            int btnH = 38;
            int gap = 4;
            int startX = 40;
            int startY = 10;

            var rows = seatsData.AsEnumerable()
                .Select(r => r["row_num"].ToString())
                .Distinct()
                .OrderBy(r => r)
                .ToList();

            int y = startY;
            foreach (string rowLabel in rows)
            {
                var rowSeats = seatsData.AsEnumerable()
                    .Where(r => r["row_num"].ToString() == rowLabel)
                    .OrderBy(r => Convert.ToInt32(r["col_num"]))
                    .ToList();

                // 行号
                var rowLbl = new Label
                {
                    Text = rowLabel,
                    Location = new Point(5, y + 8),
                    Size = new Size(30, 20),
                    Font = new Font("微软雅黑", 8, FontStyle.Bold),
                    ForeColor = Color.FromArgb(200, 200, 220),
                    TextAlign = ContentAlignment.MiddleRight
                };
                seatPanel.Controls.Add(rowLbl);

                int x = startX;
                // 座位间加走廊（中间留空隙）
                int midPoint = rowSeats.Count / 2;
                for (int i = 0; i < rowSeats.Count; i++)
                {
                    var seat = rowSeats[i];
                    int seatId = Convert.ToInt32(seat["id"]);
                    string seatCode = seat["seat_code"].ToString() ?? "";
                    string seatType = seat["seat_type"].ToString() ?? "";
                    bool isSold = soldSeatIds.Contains(seatId);
                    bool isVip = seatType.Contains("VIP", StringComparison.OrdinalIgnoreCase);

                    Color seatColor;
                    if (isSold)
                        seatColor = Color.FromArgb(180, 180, 190);
                    else if (isVip)
                        seatColor = Color.FromArgb(255, 200, 140);
                    else
                        seatColor = Color.FromArgb(80, 190, 110);

                    var btn = new Button
                    {
                        Text = seatCode.Length > 2 ? seatCode[^2..] : seatCode,
                        Size = new Size(btnW, btnH),
                        Location = new Point(x, y),
                        Tag = seatId,
                        Font = new Font("微软雅黑", 7),
                        BackColor = seatColor,
                        ForeColor = isSold ? Color.FromArgb(150, 150, 160) : Color.White,
                        Enabled = !isSold,
                        FlatStyle = FlatStyle.Flat,
                        Cursor = isSold ? Cursors.Default : Cursors.Hand,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    btn.FlatAppearance.BorderColor = Color.FromArgb(50, 50, 75);
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Click += SeatBtn_Click;
                    btn.MouseEnter += (s, e) =>
                    {
                        if (btn.Enabled && !selectedSeatIds.Contains(seatId))
                            btn.BackColor = Color.FromArgb(60, 160, 90);
                    };
                    btn.MouseLeave += (s, e) =>
                    {
                        if (btn.Enabled && !selectedSeatIds.Contains(seatId))
                            btn.BackColor = seatColor;
                    };

                    seatPanel.Controls.Add(btn);
                    seatButtons[seatId] = btn;
                    x += btnW + gap;

                    // 走廊间隙
                    if (i == midPoint - 1)
                        x += 16;
                }
                y += btnH + gap + 4;
            }
        }

        private void SeatBtn_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            int seatId = (int)btn.Tag;

            bool isVip = false;
            var seatRow = seatsData.AsEnumerable()
                .FirstOrDefault(r => Convert.ToInt32(r["id"]) == seatId);
            if (seatRow != null)
                isVip = seatRow["seat_type"].ToString()?.Contains("VIP", StringComparison.OrdinalIgnoreCase) == true;

            if (selectedSeatIds.Contains(seatId))
            {
                selectedSeatIds.Remove(seatId);
                btn.BackColor = isVip ? Color.FromArgb(255, 200, 140) : Color.FromArgb(80, 190, 110);
            }
            else
            {
                if (selectedSeatIds.Count >= 6)
                {
                    MessageBox.Show("最多选择6个座位", "提示");
                    return;
                }
                selectedSeatIds.Add(seatId);
                btn.BackColor = Color.FromArgb(80, 160, 255);
            }

            UpdateSelectionInfo();
        }

        private void UpdateSelectionInfo()
        {
            if (selectedSeatIds.Count == 0)
            {
                lblSelected.Text = "暂未选择座位";
                lblSeatCount.Text = "";
                lblPrice.Text = "¥0.00";
                btnConfirm.Enabled = false;
                btnConfirm.BackColor = Color.FromArgb(200, 200, 210);
                return;
            }

            var codes = seatsData.AsEnumerable()
                .Where(r => selectedSeatIds.Contains(Convert.ToInt32(r["id"])))
                .Select(r => r["seat_code"].ToString())
                .ToList();
            lblSelected.Text = "已选：" + string.Join("、", codes);
            lblSeatCount.Text = $"共 {selectedSeatIds.Count} 张票";

            decimal total = 0;
            foreach (var seat in seatsData.AsEnumerable())
            {
                if (selectedSeatIds.Contains(Convert.ToInt32(seat["id"])))
                    total += _basePrice * Convert.ToDecimal(seat["price_multiplier"]);
            }
            lblPrice.Text = $"¥{total:F2}";
            btnConfirm.Enabled = true;
            btnConfirm.BackColor = Theme.Gold;
        }

        private void BtnConfirm_Click(object? sender, EventArgs e)
        {
            if (selectedSeatIds.Count == 0) return;

            decimal totalAmount = 0;
            var seatDetails = new List<(int seatId, string seatCode, decimal price)>();

            foreach (var seat in seatsData.AsEnumerable())
            {
                if (selectedSeatIds.Contains(Convert.ToInt32(seat["id"])))
                {
                    int seatId = Convert.ToInt32(seat["id"]);
                    string code = seat["seat_code"].ToString() ?? "";
                    decimal price = _basePrice * Convert.ToDecimal(seat["price_multiplier"]);
                    totalAmount += price;
                    seatDetails.Add((seatId, code, price));
                }
            }

            var confirmForm = new FrmOrderConfirm(_screeningId, _movieTitle, seatDetails, totalAmount);
            if (confirmForm.ShowDialog() == DialogResult.OK)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
