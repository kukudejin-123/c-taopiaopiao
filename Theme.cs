using System.Drawing;
using System.Drawing.Drawing2D;

namespace CinemaBooking
{
    /// <summary>
    /// 元宝电影院统一设计系统 - 所有颜色、字体、尺寸在此定义
    /// </summary>
    public static class Theme
    {
        // ==================== 主色调 ====================
        public static readonly Color DarkNavy    = Color.FromArgb(28, 30, 58);    // 顶栏/导航深色背景
        public static readonly Color NavBar      = Color.FromArgb(48, 50, 78);    // 导航栏
        public static readonly Color BgLight     = Color.FromArgb(242, 243, 248); // 主背景（统一浅色）
        public static readonly Color BgWhite     = Color.White;                  // 卡片/面板背景
        public static readonly Color BgCardAlt   = Color.FromArgb(250, 250, 253); // 备选卡片背景

        // ==================== 品牌金色系 ====================
        public static readonly Color Gold        = Color.FromArgb(255, 190, 40);  // 主按钮/强调色
        public static readonly Color GoldHover   = Color.FromArgb(240, 170, 20);  // 按钮悬浮
        public static readonly Color GoldLight   = Color.FromArgb(255, 215, 60);  // Logo/品牌文字
        public static readonly Color GoldPale    = Color.FromArgb(255, 240, 200); // 淡金背景（选中）

        // ==================== 功能色 ====================
        public static readonly Color Danger      = Color.FromArgb(240, 70, 60);   // 删除/取消订单
        public static readonly Color DangerHover = Color.FromArgb(215, 55, 45);
        public static readonly Color Success     = Color.FromArgb(46, 204, 113);  // 成功/确认
        public static readonly Color Info        = Color.FromArgb(52, 152, 219);  // 信息/刷新

        // ==================== 次要按钮 ====================
        public static readonly Color BtnCancelBg = Color.FromArgb(225, 227, 232);
        public static readonly Color BtnCancelFg = Color.FromArgb(80, 82, 100);
        public static readonly Color BtnCancelHover = Color.FromArgb(210, 212, 218);

        // ==================== 文字色 ====================
        public static readonly Color TextDark    = Color.FromArgb(34, 36, 58);    // 标题
        public static readonly Color TextBody    = Color.FromArgb(62, 64, 82);    // 正文
        public static readonly Color TextMuted   = Color.FromArgb(140, 142, 158); // 辅助文字
        public static readonly Color TextLight   = Color.FromArgb(195, 197, 210); // 深色底上的浅字
        public static readonly Color TextWhite   = Color.White;

        // ==================== 边框/分隔 ====================
        public static readonly Color Border      = Color.FromArgb(222, 224, 235); // 卡片/面板边框
        public static readonly Color GridLine    = Color.FromArgb(235, 237, 243); // DataGridView 网格线
        public static readonly Color Divider     = Color.FromArgb(85, 87, 105);   // 深色底分隔线

        // ==================== DataGridView 样式 ====================
        public static readonly Color DgvHeaderBg = Color.FromArgb(246, 247, 251); // 列头背景
        public static readonly Color DgvHeaderFg = Color.FromArgb(52, 54, 72);    // 列头文字
        public static readonly Color DgvCellFg   = Color.FromArgb(60, 62, 80);    // 单元格文字
        public static readonly Color DgvSelectBg = Color.FromArgb(255, 242, 210); // 选中行背景
        public static readonly Color DgvSelectFg = Color.FromArgb(30, 32, 58);    // 选中行文字

        // ==================== 座位颜色 ====================
        public static readonly Color SeatAvail   = Color.FromArgb(80, 190, 110);  // 可选
        public static readonly Color SeatAvailHover = Color.FromArgb(60, 160, 90);
        public static readonly Color SeatSelected = Color.FromArgb(80, 160, 255); // 已选
        public static readonly Color SeatSold    = Color.FromArgb(180, 182, 190); // 已售
        public static readonly Color SeatVip     = Color.FromArgb(255, 210, 120); // VIP
        public static readonly Color SeatVipText = Color.FromArgb(180, 100, 20);

        // ==================== 订单状态色 ====================
        public static readonly Color StatusPending   = Color.FromArgb(255, 150, 30);
        public static readonly Color StatusPaid      = Color.FromArgb(50, 180, 80);
        public static readonly Color StatusCancelled = Color.FromArgb(160, 162, 170);
        public static readonly Color StatusRefunded  = Color.FromArgb(52, 152, 219);

        // ==================== 即将上映标签 ====================
        public static readonly Color UpcomingBadge = Color.FromArgb(245, 110, 35);

        // ==================== 管理端专用色 ====================
        public static readonly Color AdminBg     = Color.FromArgb(245, 246, 250);
        public static readonly Color AdminPrimary = Color.FromArgb(52, 152, 219);
        public static readonly Color AdminSuccess = Color.FromArgb(46, 204, 113);
        public static readonly Color AdminWarning = Color.FromArgb(241, 196, 15);
        public static readonly Color AdminDanger  = Color.FromArgb(231, 76, 60);
        public static readonly Color AdminTitleFg = Color.FromArgb(44, 62, 80);

        // ==================== 字体 ====================
        public const string FontName = "微软雅黑";
        public static readonly Font FrmDefault   = new(FontName, 9f);
        public static readonly Font FrmDefault10 = new(FontName, 10f);
        public static readonly Font Heading14    = new(FontName, 14f, FontStyle.Bold);
        public static readonly Font Heading12    = new(FontName, 12f, FontStyle.Bold);
        public static readonly Font Heading10    = new(FontName, 10f, FontStyle.Bold);
        public static readonly Font Body9        = new(FontName, 9f);
        public static readonly Font Body8        = new(FontName, 8f);
        public static readonly Font Small7       = new(FontName, 7f);
        public static readonly Font Nav10        = new(FontName, 10f, FontStyle.Bold);
        public static readonly Font DgvHeader    = new(FontName, 9f, FontStyle.Bold);
        public static readonly Font DgvCell      = new(FontName, 9f);
        public static readonly Font DgvCellSm    = new(FontName, 8f);

        // ==================== 尺寸 ====================
        public const int TitleBarH   = 50;  // 自定义标题栏高度
        public const int NavBarH     = 42;  // 导航栏高度
        public const int TopBarH     = 55;  // 主顶栏高度（含用户信息）
        public const int DgvRowH     = 34;  // DataGridView 行高
        public const int DgvRowHSm   = 32;  // DataGridView 行高(紧凑)
        public const int BtnPrimaryH = 42;  // 主按钮高度
        public const int BtnSecH     = 36;  // 次要按钮高度

        // ==================== 复用方法 ====================

        /// <summary>创建标准自定义标题栏 Panel</summary>
        public static Panel CreateTitleBar(int width, string title, bool showClose = true, EventHandler? onClose = null)
        {
            var bar = new Panel
            {
                Size = new Size(width, TitleBarH),
                BackColor = DarkNavy,
                Location = new Point(0, 0)
            };
            var lbl = new Label
            {
                Text = title,
                Font = new Font(FontName, 14f, FontStyle.Bold),
                ForeColor = TextWhite,
                Location = new Point(16, 10),
                Size = new Size(width - 50, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            bar.Controls.Add(lbl);

            if (showClose)
            {
                var btnClose = new Label
                {
                    Text = "✕", Font = new Font(FontName, 12f, FontStyle.Bold),
                    ForeColor = TextLight, Location = new Point(width - 30, 12),
                    Size = new Size(24, 24), TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };
                btnClose.Click += (s, e) => {
                    onClose?.Invoke(s, e);
                    (bar.FindForm() as Form)?.Close();
                };
                btnClose.MouseEnter += (s, e) => btnClose.ForeColor = Color.White;
                btnClose.MouseLeave += (s, e) => btnClose.ForeColor = TextLight;
                bar.Controls.Add(btnClose);
            }

            // 支持拖拽
            Point dragStart = Point.Empty;
            bar.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) dragStart = e.Location; };
            bar.MouseMove += (s, e) => {
                if (e.Button == MouseButtons.Left && dragStart != Point.Empty)
                {
                    var frm = bar.FindForm(); if (frm == null) return;
                    frm.Location = new Point(frm.Left + e.X - dragStart.X, frm.Top + e.Y - dragStart.Y);
                }
            };
            bar.MouseUp += (s, e) => dragStart = Point.Empty;
            return bar;
        }

        /// <summary>创建标准金色主按钮</summary>
        public static Button CreatePrimaryButton(string text, int width, int height)
        {
            var btn = new Button
            {
                Text = text, Size = new Size(width, height),
                Font = new Font(FontName, 11f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, BackColor = Gold,
                ForeColor = Color.White, Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = GoldHover;
            btn.MouseLeave += (s, e) => btn.BackColor = Gold;
            return btn;
        }

        /// <summary>创建标准灰色次要按钮</summary>
        public static Button CreateSecondaryButton(string text, int width, int height)
        {
            var btn = new Button
            {
                Text = text, Size = new Size(width, height),
                Font = new Font(FontName, 10f),
                FlatStyle = FlatStyle.Flat, BackColor = BtnCancelBg,
                ForeColor = BtnCancelFg, Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = BtnCancelHover;
            btn.MouseLeave += (s, e) => btn.BackColor = BtnCancelBg;
            return btn;
        }

        /// <summary>创建标准红色危险按钮</summary>
        public static Button CreateDangerButton(string text, int width, int height)
        {
            var btn = new Button
            {
                Text = text, Size = new Size(width, height),
                Font = new Font(FontName, 10f),
                FlatStyle = FlatStyle.Flat, BackColor = Danger,
                ForeColor = Color.White, Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = DangerHover;
            btn.MouseLeave += (s, e) => btn.BackColor = Danger;
            return btn;
        }

        /// <summary>为 Panel 添加统一边框绘制</summary>
        public static void PaintBorder(Panel panel)
        {
            panel.Paint += (s, e) =>
                ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle,
                    Border, 1, ButtonBorderStyle.Solid,
                    Border, 1, ButtonBorderStyle.Solid,
                    Border, 1, ButtonBorderStyle.Solid,
                    Border, 1, ButtonBorderStyle.Solid);
        }

        /// <summary>为 Panel 添加统一边框 + 白色背景</summary>
        public static Panel CreateCard(int x, int y, int w, int h)
        {
            var card = new Panel
            {
                Location = new Point(x, y), Size = new Size(w, h),
                BackColor = BgWhite
            };
            PaintBorder(card);
            return card;
        }

        /// <summary>应用标准 DataGridView 样式（顾客端）</summary>
        public static void StyleDataGridView(DataGridView dgv, bool compact = false)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = BgWhite;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = GridLine;
            dgv.RowTemplate.Height = compact ? DgvRowHSm : DgvRowH;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = DgvHeaderBg, ForeColor = DgvHeaderFg,
                Font = DgvHeader, Padding = new Padding(0, 4, 0, 4)
            };
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                ForeColor = DgvCellFg, SelectionBackColor = DgvSelectBg,
                SelectionForeColor = DgvSelectFg,
                Font = compact ? DgvCellSm : DgvCell,
                Padding = new Padding(3, 2, 3, 2)
            };
        }
    }
}
