using CinemaBooking;
using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmCustomerMain : Form
    {
        // 导航
        private Panel navBar;
        private Label navMovies;
        private Label navUpcoming;
        private Label navCinemas;
        private Label navOrders;
        private Label navCoupons;
        private Label navActive;

        // 电影列表页
        private Panel pageMovies;
        private FlowLayoutPanel flpPosters;
        private DataGridView dgvMovieScreenings;
        private Label lblMovieScreeningTitle;
        private Label lblMovieDetail;

        // 即将上映页
        private Panel pageUpcoming;
        private FlowLayoutPanel flpUpcomingPosters;

        // 影院浏览页
        private Panel pageCinemas;
        private DataGridView dgvCinemas;
        private DataGridView dgvCinemaMovies;

        // 日期筛选
        private DateTimePicker dtpDate;
        private Button btnDateFilter;

        // 选座按钮
        private Button btnSelectSeat;
        private Button btnSelectSeatCinema;

        // 状态
        private int _selectedMovieId = 0;
        private int _selectedScreeningId = 0;
        private int _selectedCinemaScreeningId = 0;
        private Label lblPointsClick;
        private Panel? _selectedCard = null;
        private int _currentTab;

        private static readonly Color CardNormalBorder = Color.FromArgb(220, 220, 235);
        private static readonly Color CardHoverBorder = Color.FromArgb(255, 180, 30);
        private static readonly Color CardSelectedBorder = Color.FromArgb(255, 130, 0);

        public FrmCustomerMain()
        {
            InitializeComponent();
            LoadMovies();
        }

        private void InitializeComponent()
        {
            Text = "元宝电影院";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1060, 720);
            BackColor = Color.FromArgb(240, 242, 248);
            Font = new Font("微软雅黑", 9);

            // ========== 顶部栏 ==========
            var topBar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1060, 55),
                BackColor = Theme.DarkNavy
            };

            var lblLogo = new Label
            {
                Text = "🎬  元宝电影院",
                Font = new Font("微软雅黑", 14, FontStyle.Bold),
                ForeColor = Theme.GoldLight,
                Location = new Point(20, 12),
                Size = new Size(200, 30)
            };
            topBar.Controls.Add(lblLogo);

            var lblUser = new Label
            {
                Text = $"👤  {CurrentUser.Username}  |  {CurrentUser.Phone}",
                Font = new Font("微软雅黑", 9),
                ForeColor = Color.FromArgb(200, 200, 220),
                Location = new Point(680, 16),
                Size = new Size(220, 22),
                TextAlign = ContentAlignment.MiddleRight
            };
            topBar.Controls.Add(lblUser);

            lblPointsClick = new Label
            {
                Text = $"  ⭐ {CurrentUser.Points}积分  ▸",
                Font = new Font("微软雅黑", 9, FontStyle.Underline),
                ForeColor = Color.FromArgb(255, 200, 80),
                Location = new Point(900, 16),
                Size = new Size(140, 22),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            lblPointsClick.Click += (s, e) => new FrmMyCoupons().ShowDialog();
            lblPointsClick.MouseEnter += (s, e) => lblPointsClick.ForeColor = Color.White;
            lblPointsClick.MouseLeave += (s, e) => lblPointsClick.ForeColor = Color.FromArgb(255, 200, 80);
            topBar.Controls.Add(lblPointsClick);

            // ========== 导航栏 ==========
            navBar = new Panel
            {
                Location = new Point(0, 55),
                Size = new Size(1060, 42),
                BackColor = Theme.NavBar
            };

            navMovies = CreateNavItem("🎬  正在热映", 15, true);
            navUpcoming = CreateNavItem("📅  即将上映", 155, false);
            navCinemas = CreateNavItem("🏢  影院浏览", 295, false);
            navOrders = CreateNavItem("📋  我的订单", 435, false);
            navCoupons = CreateNavItem("🎫  优惠券", 575, false);
            navActive = navMovies;
            navBar.Controls.AddRange(new Control[] { navMovies, navUpcoming, navCinemas, navOrders, navCoupons });

            // ========== 电影列表页 (正在热映) ==========
            pageMovies = new Panel
            {
                Location = new Point(0, 97),
                Size = new Size(1060, 623)
            };

            // 电影海报区域 (上半部分)
            var posterPanel = new Panel
            {
                Location = new Point(10, 5),
                Size = new Size(730, 610),
                BackColor = Color.White
            };
            posterPanel.Paint += (s, e) =>
            {
                var c = Color.FromArgb(220, 220, 235);
                ControlPaint.DrawBorder(e.Graphics, posterPanel.ClientRectangle,
                    c, 1, ButtonBorderStyle.Solid, c, 1, ButtonBorderStyle.Solid,
                    c, 1, ButtonBorderStyle.Solid, c, 1, ButtonBorderStyle.Solid);
            };

            var posterHeader = new Label
            {
                Text = "🎬  正在热映 — 点击海报选片购票",
                Font = new Font("微软雅黑", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 100),
                Location = new Point(10, 5),
                Size = new Size(400, 20)
            };
            posterPanel.Controls.Add(posterHeader);

            flpPosters = new FlowLayoutPanel
            {
                Location = new Point(8, 28),
                Size = new Size(714, 575),
                AutoScroll = true,
                BackColor = Color.White,
                WrapContents = true,
                Padding = new Padding(5, 5, 0, 0)
            };
            posterPanel.Controls.Add(flpPosters);
            pageMovies.Controls.Add(posterPanel);

            // 场次面板 (右侧，加宽)
            var rightPanel = new Panel
            {
                Location = new Point(750, 5),
                Size = new Size(300, 610),
                BackColor = Color.White
            };
            rightPanel.Paint += (s, e) =>
            {
                var c = Color.FromArgb(220, 220, 235);
                ControlPaint.DrawBorder(e.Graphics, rightPanel.ClientRectangle,
                    c, 1, ButtonBorderStyle.Solid, c, 1, ButtonBorderStyle.Solid,
                    c, 1, ButtonBorderStyle.Solid, c, 1, ButtonBorderStyle.Solid);
            };

            // 选中电影信息 + 日期筛选
            lblMovieDetail = new Label
            {
                Location = new Point(12, 8),
                Size = new Size(276, 42),
                Font = new Font("微软雅黑", 8),
                ForeColor = Color.FromArgb(130, 130, 150),
                Text = "👈 点击左侧电影海报查看场次"
            };
            rightPanel.Controls.Add(lblMovieDetail);

            var datePanel = new Panel
            {
                Location = new Point(12, 52),
                Size = new Size(276, 30),
                BackColor = Color.FromArgb(248, 248, 252)
            };
            var lblDate = new Label { Text = "📅", Font = new Font("微软雅黑", 10), Location = new Point(6, 4), Size = new Size(22, 22) };
            dtpDate = new DateTimePicker { Location = new Point(28, 4), Size = new Size(125, 22), Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            btnDateFilter = new Button
            {
                Text = "筛选", Font = new Font("微软雅黑", 8), Location = new Point(158, 3), Size = new Size(50, 23),
                FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(255, 180, 30), ForeColor = Color.White,
                Cursor = Cursors.Hand, FlatAppearance = { BorderSize = 0 }
            };
            btnDateFilter.Click += (s, e) =>
            {
                if (_selectedMovieId > 0) LoadScreenings(_selectedMovieId);
            };
            datePanel.Controls.AddRange(new Control[] { lblDate, dtpDate, btnDateFilter });
            rightPanel.Controls.Add(datePanel);

            lblMovieScreeningTitle = new Label
            {
                Text = "📅  场次信息（请先选片）",
                Font = new Font("微软雅黑", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 60),
                Location = new Point(12, 88),
                Size = new Size(276, 24)
            };
            rightPanel.Controls.Add(lblMovieScreeningTitle);

            dgvMovieScreenings = new DataGridView
            {
                Location = new Point(8, 114),
                Size = new Size(284, 410),
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(245, 245, 250),
                    ForeColor = Color.FromArgb(50, 50, 70),
                    Font = new Font("微软雅黑", 8, FontStyle.Bold),
                    Padding = new Padding(0, 3, 0, 3)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    ForeColor = Color.FromArgb(60, 60, 80),
                    SelectionBackColor = Color.FromArgb(255, 235, 180),
                    SelectionForeColor = Color.FromArgb(30, 30, 60),
                    Font = new Font("微软雅黑", 8),
                    Padding = new Padding(2, 2, 2, 2)
                },
                GridColor = Color.FromArgb(235, 235, 242),
                RowTemplate = { Height = 32 }
            };
            dgvMovieScreenings.SelectionChanged += DgvMovieScreenings_SelectionChanged;
            rightPanel.Controls.Add(dgvMovieScreenings);

            btnSelectSeat = new Button
            {
                Text = "🎫  选 座 购 票",
                Location = new Point(12, 535),
                Size = new Size(276, 48),
                Font = new Font("微软雅黑", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(255, 180, 30),
                ForeColor = Color.White, Cursor = Cursors.Hand,
                Enabled = false, FlatAppearance = { BorderSize = 0 }
            };
            btnSelectSeat.Click += BtnSelectSeat_Click;
            btnSelectSeat.MouseEnter += (s, e) => { if (btnSelectSeat.Enabled) btnSelectSeat.BackColor = Color.FromArgb(240, 160, 20); };
            btnSelectSeat.MouseLeave += (s, e) => btnSelectSeat.BackColor = Color.FromArgb(255, 180, 30);
            rightPanel.Controls.Add(btnSelectSeat);

            pageMovies.Controls.Add(rightPanel);

            // ========== 即将上映页 ==========
            pageUpcoming = new Panel
            {
                Location = new Point(0, 97),
                Size = new Size(1060, 623),
                Visible = false
            };

            var upcomingPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1040, 600),
                BackColor = Color.White
            };
            upcomingPanel.Paint += (s, e) =>
            {
                var c = Color.FromArgb(220, 220, 235);
                ControlPaint.DrawBorder(e.Graphics, upcomingPanel.ClientRectangle,
                    c, 1, ButtonBorderStyle.Solid, c, 1, ButtonBorderStyle.Solid,
                    c, 1, ButtonBorderStyle.Solid, c, 1, ButtonBorderStyle.Solid);
            };

            var upcomingHeader = new Label
            {
                Text = "📅  即将上映 — 敬请期待",
                Font = new Font("微软雅黑", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 80),
                Location = new Point(15, 10),
                Size = new Size(400, 25)
            };
            upcomingPanel.Controls.Add(upcomingHeader);

            flpUpcomingPosters = new FlowLayoutPanel
            {
                Location = new Point(10, 40),
                Size = new Size(1020, 550),
                AutoScroll = true,
                BackColor = Color.White,
                WrapContents = true,
                Padding = new Padding(10, 5, 0, 0)
            };
            upcomingPanel.Controls.Add(flpUpcomingPosters);
            pageUpcoming.Controls.Add(upcomingPanel);

            // ========== 影院浏览页 ==========
            pageCinemas = new Panel
            {
                Location = new Point(0, 97),
                Size = new Size(1060, 623),
                Visible = false
            };

            var cinemaHeader = new Panel
            {
                Location = new Point(15, 10), Size = new Size(380, 30),
                BackColor = Color.FromArgb(255, 180, 30)
            };
            cinemaHeader.Controls.Add(new Label
            {
                Text = "🏢  选择影院", Font = new Font("微软雅黑", 10, FontStyle.Bold),
                ForeColor = Color.White, Location = new Point(10, 4), Size = new Size(200, 22)
            });
            pageCinemas.Controls.Add(cinemaHeader);

            var cinemaLeft = new Panel
            { Location = new Point(15, 40), Size = new Size(380, 500), BackColor = Color.White };
            dgvCinemas = new DataGridView
            {
                Location = new Point(0, 0), Size = new Size(380, 500),
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(245, 245, 250), ForeColor = Color.FromArgb(50, 50, 70),
                    Font = new Font("微软雅黑", 9, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    ForeColor = Color.FromArgb(60, 60, 80),
                    SelectionBackColor = Color.FromArgb(255, 235, 180),
                    SelectionForeColor = Color.FromArgb(30, 30, 60)
                },
                GridColor = Color.FromArgb(235, 235, 242), RowTemplate = { Height = 38 }
            };
            dgvCinemas.SelectionChanged += DgvCinemas_SelectionChanged;
            cinemaLeft.Controls.Add(dgvCinemas);
            pageCinemas.Controls.Add(cinemaLeft);

            var cinemaRightHeader = new Panel
            {
                Location = new Point(415, 10), Size = new Size(630, 30),
                BackColor = Color.FromArgb(60, 62, 100)
            };
            cinemaRightHeader.Controls.Add(new Label
            {
                Text = "🎬  该影院热映场次", Font = new Font("微软雅黑", 10, FontStyle.Bold),
                ForeColor = Color.White, Location = new Point(10, 4), Size = new Size(400, 22)
            });
            pageCinemas.Controls.Add(cinemaRightHeader);

            var cinemaRight = new Panel
            { Location = new Point(415, 40), Size = new Size(630, 470), BackColor = Color.White };
            dgvCinemaMovies = new DataGridView
            {
                Location = new Point(0, 0), Size = new Size(630, 470),
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(245, 245, 250), ForeColor = Color.FromArgb(50, 50, 70),
                    Font = new Font("微软雅黑", 9, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    ForeColor = Color.FromArgb(60, 60, 80),
                    SelectionBackColor = Color.FromArgb(255, 235, 180),
                    SelectionForeColor = Color.FromArgb(30, 30, 60)
                },
                GridColor = Color.FromArgb(235, 235, 242), RowTemplate = { Height = 34 }
            };
            dgvCinemaMovies.SelectionChanged += DgvCinemaMovies_SelectionChanged;
            cinemaRight.Controls.Add(dgvCinemaMovies);
            pageCinemas.Controls.Add(cinemaRight);

            btnSelectSeatCinema = new Button
            {
                Text = "🎫  选 座 购 票", Location = new Point(880, 530), Size = new Size(165, 45),
                Font = new Font("微软雅黑", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 180, 30), ForeColor = Color.White,
                Cursor = Cursors.Hand, Enabled = false, FlatAppearance = { BorderSize = 0 }
            };
            btnSelectSeatCinema.Click += BtnSelectSeatCinema_Click;
            btnSelectSeatCinema.MouseEnter += (s, e) => { if (btnSelectSeatCinema.Enabled) btnSelectSeatCinema.BackColor = Color.FromArgb(240, 160, 20); };
            btnSelectSeatCinema.MouseLeave += (s, e) => btnSelectSeatCinema.BackColor = Color.FromArgb(255, 180, 30);
            pageCinemas.Controls.Add(btnSelectSeatCinema);

            // 布局
            Controls.AddRange(new Control[] { topBar, navBar, pageMovies, pageUpcoming, pageCinemas });
        }

        // ==================== 导航 ====================
        private Label CreateNavItem(string text, int x, bool active)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("微软雅黑", 10, FontStyle.Bold),
                ForeColor = active ? Color.FromArgb(255, 200, 50) : Color.FromArgb(180, 180, 200),
                Location = new Point(x, 8),
                Size = new Size(135, 26),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            if (active)
            {
                var indicator = new Panel
                { Location = new Point(x + 17, 37), Size = new Size(100, 3), BackColor = Color.FromArgb(255, 200, 50) };
                lbl.Tag = indicator;
                navBar.Controls.Add(indicator);
            }
            lbl.Click += (s, e) => SwitchPage(lbl);
            lbl.MouseEnter += (s, e) => { if (lbl != navActive) lbl.ForeColor = Color.White; };
            lbl.MouseLeave += (s, e) => { if (lbl != navActive) lbl.ForeColor = Color.FromArgb(180, 180, 200); };
            return lbl;
        }

        private void SwitchPage(Label target)
        {
            if (navActive == target) return;
            if (navActive.Tag is Panel oldIndicator) navBar.Controls.Remove(oldIndicator);

            navActive.ForeColor = Color.FromArgb(180, 180, 200);
            navActive = target;
            navActive.ForeColor = Color.FromArgb(255, 200, 50);

            var indicator = new Panel
            { Location = new Point(target.Location.X + 17, 37), Size = new Size(100, 3), BackColor = Color.FromArgb(255, 200, 50) };
            target.Tag = indicator;
            navBar.Controls.Add(indicator);

            pageMovies.Visible = target == navMovies;
            pageUpcoming.Visible = target == navUpcoming;
            pageCinemas.Visible = target == navCinemas;

            if (target == navMovies) { _currentTab = 0; LoadMovies(); }
            if (target == navUpcoming) { _currentTab = 1; LoadUpcomingMovies(); }
            if (target == navCinemas) { _currentTab = 2; LoadCinemas(); }
            if (target == navOrders) OpenMyOrders();
            if (target == navCoupons) OpenMyCoupons();
        }

        // ==================== 电影海报列表 ====================
        private void LoadMovies()
        {
            flpPosters.Controls.Clear();
            _selectedMovieId = 0;
            _selectedScreeningId = 0;
            btnSelectSeat.Enabled = false;
            dgvMovieScreenings.DataSource = null;
            lblMovieScreeningTitle.Text = "📅  场次信息（请点击海报选片）";
            lblMovieDetail.Text = "👈 点击左侧电影海报查看场次";

            DataTable dt = DBHelper.GetDataTable(
                "SELECT id, title, genre, duration, description FROM movies WHERE status=1 ORDER BY id");
            foreach (DataRow row in dt.Rows)
            {
                int movieId = Convert.ToInt32(row["id"]);
                string title = row["title"].ToString() ?? "";
                string genre = row["genre"]?.ToString() ?? "";
                int duration = Convert.ToInt32(row["duration"]);

                var card = CreateMovieCard(movieId, title, genre, duration);
                flpPosters.Controls.Add(card);
            }
        }

        private void LoadUpcomingMovies()
        {
            flpUpcomingPosters.Controls.Clear();

            DataTable dt = DBHelper.GetDataTable(
                "SELECT id, title, genre, duration, description FROM movies WHERE status=2 ORDER BY id");
            if (dt.Rows.Count == 0)
            {
                flpUpcomingPosters.Controls.Add(new Label
                {
                    Text = "暂无即将上映的电影，敬请期待！",
                    Font = new Font("微软雅黑", 12),
                    ForeColor = Color.FromArgb(150, 150, 170),
                    Location = new Point(20, 30),
                    Size = new Size(500, 30)
                });
                return;
            }
            foreach (DataRow row in dt.Rows)
            {
                int movieId = Convert.ToInt32(row["id"]);
                string title = row["title"].ToString() ?? "";
                string genre = row["genre"]?.ToString() ?? "";
                int duration = Convert.ToInt32(row["duration"]);

                var card = CreateUpcomingCard(movieId, title, genre, duration);
                flpUpcomingPosters.Controls.Add(card);
            }
        }

        /// <summary>
        /// 创建"正在热映"电影海报卡片
        /// </summary>
        private Panel CreateMovieCard(int movieId, string title, string genre, int duration)
        {
            int cardW = 168, cardH = 260;

            var card = new Panel
            {
                Size = new Size(cardW, cardH),
                BackColor = Color.White,
                Margin = new Padding(6, 6, 6, 6),
                Cursor = Cursors.Hand,
                Tag = movieId
            };
            card.Paint += (s, e) =>
            {
                var c = s as Control;
                if (c == null) return;
                var borderColor = c == _selectedCard ? CardSelectedBorder : CardNormalBorder;
                if (c == _selectedCard)
                    ControlPaint.DrawBorder(e.Graphics, c.ClientRectangle,
                        CardSelectedBorder, 3, ButtonBorderStyle.Solid,
                        CardSelectedBorder, 3, ButtonBorderStyle.Solid,
                        CardSelectedBorder, 3, ButtonBorderStyle.Solid,
                        CardSelectedBorder, 3, ButtonBorderStyle.Solid);
                else
                    ControlPaint.DrawBorder(e.Graphics, c.ClientRectangle,
                        CardNormalBorder, 1, ButtonBorderStyle.Solid,
                        CardNormalBorder, 1, ButtonBorderStyle.Solid,
                        CardNormalBorder, 1, ButtonBorderStyle.Solid,
                        CardNormalBorder, 1, ButtonBorderStyle.Solid);
            };

            // 海报图片
            string posterPath = PosterGenerator.GetPosterPath(movieId);
            var picBox = new PictureBox
            {
                Location = new Point(9, 9),
                Size = new Size(cardW - 18, 200),
                SizeMode = PictureBoxSizeMode.Zoom,
                Cursor = Cursors.Hand
            };
            if (File.Exists(posterPath))
            {
                try { picBox.Image = Image.FromFile(posterPath); }
                catch { /* 图片加载失败则留空 */ }
            }
            picBox.Click += (s, e) => SelectMovieCard(card, movieId);
            card.Controls.Add(picBox);

            // 标题
            string displayTitle = title.Length > 8 ? title[..7] + "…" : title;
            var lblTitle = new Label
            {
                Text = displayTitle,
                Font = new Font("微软雅黑", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 60),
                Location = new Point(9, 212),
                Size = new Size(cardW - 18, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lblTitle.Click += (s, e) => SelectMovieCard(card, movieId);
            card.Controls.Add(lblTitle);

            // 类型+时长
            var lblInfo = new Label
            {
                Text = $"{genre} | {duration}分钟",
                Font = new Font("微软雅黑", 7),
                ForeColor = Color.FromArgb(150, 150, 170),
                Location = new Point(9, 233),
                Size = new Size(cardW - 18, 18),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lblInfo.Click += (s, e) => SelectMovieCard(card, movieId);
            card.Controls.Add(lblInfo);

            // 鼠标悬浮效果
            card.MouseEnter += (s, e) =>
            {
                if (card != _selectedCard) card.BackColor = Color.FromArgb(255, 248, 230);
            };
            card.MouseLeave += (s, e) =>
            {
                if (card != _selectedCard) card.BackColor = Color.White;
            };
            card.Click += (s, e) => SelectMovieCard(card, movieId);

            return card;
        }

        /// <summary>
        /// 创建"即将上映"电影海报卡片
        /// </summary>
        private Panel CreateUpcomingCard(int movieId, string title, string genre, int duration)
        {
            int cardW = 168, cardH = 260;

            var card = new Panel
            {
                Size = new Size(cardW, cardH),
                BackColor = Color.FromArgb(250, 250, 252),
                Margin = new Padding(6, 6, 6, 6),
                Cursor = Cursors.Hand,
                Tag = movieId
            };
            card.Paint += (s, e) =>
            {
                var borderC = Color.FromArgb(210, 210, 225);
                ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle,
                    borderC, 1, ButtonBorderStyle.Solid,
                    borderC, 1, ButtonBorderStyle.Solid,
                    borderC, 1, ButtonBorderStyle.Solid,
                    borderC, 1, ButtonBorderStyle.Solid);
            };

            // 海报图片
            string posterPath = PosterGenerator.GetPosterPath(movieId);
            var picBox = new PictureBox
            {
                Location = new Point(9, 9),
                Size = new Size(cardW - 18, 200),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            if (File.Exists(posterPath))
            {
                try { picBox.Image = Image.FromFile(posterPath); }
                catch { }
            }
            card.Controls.Add(picBox);

            // 即将上映覆盖标签
            var comingLabel = new Label
            {
                Text = "即将上映",
                Font = new Font("微软雅黑", 8, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(180, Color.FromArgb(255, 120, 40)),
                Location = new Point(9, 9),
                Size = new Size(70, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(comingLabel);
            comingLabel.BringToFront();

            string displayTitle = title.Length > 8 ? title[..7] + "…" : title;
            var lblTitle = new Label
            {
                Text = displayTitle,
                Font = new Font("微软雅黑", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 80),
                Location = new Point(9, 212),
                Size = new Size(cardW - 18, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lblTitle);

            var lblInfo = new Label
            {
                Text = $"{genre} | {duration}分钟",
                Font = new Font("微软雅黑", 7),
                ForeColor = Color.FromArgb(150, 150, 170),
                Location = new Point(9, 233),
                Size = new Size(cardW - 18, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lblInfo);

            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(255, 245, 235);
            card.MouseLeave += (s, e) => card.BackColor = Color.FromArgb(250, 250, 252);

            return card;
        }

        private void SelectMovieCard(Panel card, int movieId)
        {
            // 取消旧选中
            if (_selectedCard != null)
            {
                _selectedCard.BackColor = Color.White;
                _selectedCard.Invalidate();
            }

            // 设置新选中
            _selectedCard = card;
            card.BackColor = Color.FromArgb(255, 245, 225);
            card.Invalidate();

            _selectedMovieId = movieId;
            _selectedScreeningId = 0;
            btnSelectSeat.Enabled = false;

            // 加载电影详情和场次
            LoadMovieDetail(movieId);
            LoadScreenings(movieId);
        }

        private void LoadMovieDetail(int movieId)
        {
            DataTable dt = DBHelper.GetDataTable(
                "SELECT title, genre, duration, description FROM movies WHERE id=" + movieId);
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                string title = row["title"]?.ToString() ?? "";
                string genre = row["genre"]?.ToString() ?? "";
                int duration = Convert.ToInt32(row["duration"]);
                string desc = row["description"]?.ToString() ?? "";
                if (desc.Length > 60) desc = desc[..60] + "...";

                lblMovieDetail.Text = $"🎬 {title}\n{genre} | {duration}分钟\n📖 {desc}";
            }
        }

        private void LoadScreenings(int movieId)
        {
            string dateFilter = dtpDate.Value.ToString("yyyy-MM-dd");
            DataTable dt = DBHelper.GetDataTable(
                @"SELECT s.id, s.show_date, s.start_time, s.end_time, s.base_price,
                         s.remaining_seats,
                         c.name AS cinema_name, ch.hall_name, ch.hall_type,
                         c.address, s.status
                  FROM screenings s
                  JOIN cinemas c ON c.id = (SELECT cinema_id FROM cinema_halls WHERE id = s.hall_id)
                  JOIN cinema_halls ch ON ch.id = s.hall_id
                  WHERE s.movie_id = " + movieId + @" AND s.status = 1
                    AND s.show_date >= '" + dateFilter + @"'
                    AND CONCAT(s.show_date, ' ', s.start_time) > NOW()
                  ORDER BY s.show_date, s.start_time");

            dgvMovieScreenings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvMovieScreenings.DataSource = dt;
            lblMovieScreeningTitle.Text = $"📅  场次信息（共 {dt.Rows.Count} 场）";
            SetupScreeningColumns(dgvMovieScreenings);
            dgvMovieScreenings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void DgvMovieScreenings_SelectionChanged(object? sender, EventArgs e)
        {
            btnSelectSeat.Enabled = dgvMovieScreenings.SelectedRows.Count > 0;
            _selectedScreeningId = 0;
            if (dgvMovieScreenings.SelectedRows.Count > 0)
            {
                var row = dgvMovieScreenings.SelectedRows[0].DataBoundItem as DataRowView;
                if (row != null) _selectedScreeningId = Convert.ToInt32(row["id"]);
            }
        }

        private void BtnSelectSeat_Click(object? sender, EventArgs e)
        {
            OpenSeatSelection(_selectedScreeningId);
        }

        // ==================== 影院浏览 ====================
        private void LoadCinemas()
        {
            if (dgvCinemas.DataSource != null) return;
            DataTable dt = DBHelper.GetDataTable(
                "SELECT id, name, address, city, phone FROM cinemas WHERE status=1 ORDER BY id");
            dgvCinemas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvCinemas.DataSource = dt;
            if (dgvCinemas.Columns.Contains("id")) dgvCinemas.Columns["id"].Visible = false;
            if (dgvCinemas.Columns.Contains("name")) dgvCinemas.Columns["name"].HeaderText = "影院名称";
            if (dgvCinemas.Columns.Contains("address")) dgvCinemas.Columns["address"].HeaderText = "地址";
            if (dgvCinemas.Columns.Contains("city")) { dgvCinemas.Columns["city"].HeaderText = "城市"; dgvCinemas.Columns["city"].Width = 60; }
            if (dgvCinemas.Columns.Contains("phone")) dgvCinemas.Columns["phone"].HeaderText = "电话";
            dgvCinemas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void DgvCinemas_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCinemas.SelectedRows.Count == 0) return;
            var row = dgvCinemas.SelectedRows[0].DataBoundItem as DataRowView;
            if (row == null) return;
            int cinemaId = Convert.ToInt32(row["id"]);
            LoadCinemaScreenings(cinemaId);
            btnSelectSeatCinema.Enabled = false;
            _selectedCinemaScreeningId = 0;
        }

        private void LoadCinemaScreenings(int cinemaId)
        {
            string dateFilter = DateTime.Today.ToString("yyyy-MM-dd");
            DataTable dt = DBHelper.GetDataTable(
                @"SELECT s.id, m.title AS movie_title, ch.hall_name, ch.hall_type,
                         s.show_date, s.start_time, s.end_time, s.base_price, s.remaining_seats
                  FROM screenings s
                  JOIN movies m ON m.id = s.movie_id
                  JOIN cinema_halls ch ON ch.id = s.hall_id
                  WHERE ch.cinema_id = " + cinemaId + @" AND s.status = 1
                    AND s.show_date >= '" + dateFilter + @"'
                    AND CONCAT(s.show_date, ' ', s.start_time) > NOW()
                  ORDER BY s.show_date, s.start_time, m.title");
            dgvCinemaMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvCinemaMovies.DataSource = dt;
            if (dgvCinemaMovies.Columns.Contains("id")) dgvCinemaMovies.Columns["id"].Visible = false;
            if (dgvCinemaMovies.Columns.Contains("movie_title")) dgvCinemaMovies.Columns["movie_title"].HeaderText = "电影";
            if (dgvCinemaMovies.Columns.Contains("hall_name")) dgvCinemaMovies.Columns["hall_name"].HeaderText = "影厅";
            if (dgvCinemaMovies.Columns.Contains("hall_type")) dgvCinemaMovies.Columns["hall_type"].HeaderText = "厅类型";
            if (dgvCinemaMovies.Columns.Contains("show_date")) dgvCinemaMovies.Columns["show_date"].HeaderText = "日期";
            if (dgvCinemaMovies.Columns.Contains("start_time")) dgvCinemaMovies.Columns["start_time"].HeaderText = "开始";
            if (dgvCinemaMovies.Columns.Contains("end_time")) dgvCinemaMovies.Columns["end_time"].HeaderText = "结束";
            if (dgvCinemaMovies.Columns.Contains("base_price")) { dgvCinemaMovies.Columns["base_price"].HeaderText = "票价"; dgvCinemaMovies.Columns["base_price"].DefaultCellStyle.Format = "¥#0.00"; }
            if (dgvCinemaMovies.Columns.Contains("remaining_seats")) dgvCinemaMovies.Columns["remaining_seats"].HeaderText = "余座";
            dgvCinemaMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void DgvCinemaMovies_SelectionChanged(object? sender, EventArgs e)
        {
            btnSelectSeatCinema.Enabled = dgvCinemaMovies.SelectedRows.Count > 0;
            _selectedCinemaScreeningId = 0;
            if (dgvCinemaMovies.SelectedRows.Count > 0)
            {
                var row = dgvCinemaMovies.SelectedRows[0].DataBoundItem as DataRowView;
                if (row != null) _selectedCinemaScreeningId = Convert.ToInt32(row["id"]);
            }
        }

        private void BtnSelectSeatCinema_Click(object? sender, EventArgs e)
        {
            OpenSeatSelection(_selectedCinemaScreeningId);
        }

        // ==================== 我的订单 ====================
        private void OpenMyOrders()
        {
            navActive.ForeColor = Color.FromArgb(180, 180, 200);
            if (navActive.Tag is Panel oldIndicator) navBar.Controls.Remove(oldIndicator);
            navActive = navMovies;
            navActive.ForeColor = Color.FromArgb(255, 200, 50);
            var indicator = new Panel
            { Location = new Point(navMovies.Location.X + 17, 37), Size = new Size(100, 3), BackColor = Color.FromArgb(255, 200, 50) };
            navMovies.Tag = indicator;
            navBar.Controls.Add(indicator);
            pageMovies.Visible = true;
            pageUpcoming.Visible = false;
            pageCinemas.Visible = false;

            var ordersForm = new FrmMyOrders();
            ordersForm.ShowDialog();
            LoadMovies();
        }

        // ==================== 我的优惠券 ====================
        private void OpenMyCoupons()
        {
            navActive.ForeColor = Color.FromArgb(180, 180, 200);
            if (navActive.Tag is Panel oldIndicator) navBar.Controls.Remove(oldIndicator);
            navActive = navMovies;
            navActive.ForeColor = Color.FromArgb(255, 200, 50);
            var indicator = new Panel
            { Location = new Point(navMovies.Location.X + 17, 37), Size = new Size(100, 3), BackColor = Color.FromArgb(255, 200, 50) };
            navMovies.Tag = indicator;
            navBar.Controls.Add(indicator);
            pageMovies.Visible = true;
            pageUpcoming.Visible = false;
            pageCinemas.Visible = false;

            var couponForm = new FrmMyCoupons();
            couponForm.ShowDialog();
        }

        // ==================== 公用 ====================
        private void SetupScreeningColumns(DataGridView dgv)
        {
            if (dgv.Columns.Contains("id")) dgv.Columns["id"].Visible = false;
            if (dgv.Columns.Contains("status")) dgv.Columns["status"].Visible = false;
            if (dgv.Columns.Contains("address")) dgv.Columns["address"].Visible = false;
            if (dgv.Columns.Contains("hall_type")) dgv.Columns["hall_type"].Visible = false;
            if (dgv.Columns.Contains("end_time")) dgv.Columns["end_time"].Visible = false;
            if (dgv.Columns.Contains("cinema_name")) { dgv.Columns["cinema_name"].HeaderText = "影院"; dgv.Columns["cinema_name"].MinimumWidth = 80; }
            if (dgv.Columns.Contains("hall_name")) { dgv.Columns["hall_name"].HeaderText = "影厅"; dgv.Columns["hall_name"].MinimumWidth = 55; }
            if (dgv.Columns.Contains("show_date")) { dgv.Columns["show_date"].HeaderText = "放映日期"; dgv.Columns["show_date"].MinimumWidth = 85; }
            if (dgv.Columns.Contains("start_time")) { dgv.Columns["start_time"].HeaderText = "时间"; dgv.Columns["start_time"].MinimumWidth = 55; }
            if (dgv.Columns.Contains("base_price")) { dgv.Columns["base_price"].HeaderText = "票价"; dgv.Columns["base_price"].DefaultCellStyle.Format = "¥#0.00"; dgv.Columns["base_price"].MinimumWidth = 60; }
            if (dgv.Columns.Contains("remaining_seats")) { dgv.Columns["remaining_seats"].HeaderText = "余座"; dgv.Columns["remaining_seats"].MinimumWidth = 45; }
        }

        private void OpenSeatSelection(int screeningId)
        {
            if (screeningId <= 0)
            {
                MessageBox.Show("请先选择一个场次", "提示");
                return;
            }
            string movieTitle = "";
            DataTable info = DBHelper.GetDataTable(
                @"SELECT m.title FROM screenings s
                  JOIN movies m ON m.id = s.movie_id
                  WHERE s.id = " + screeningId);
            if (info.Rows.Count > 0)
                movieTitle = info.Rows[0]["title"].ToString() ?? "";
            if (string.IsNullOrEmpty(movieTitle))
                movieTitle = "未知电影";

            var seatForm = new FrmSeatSelection(screeningId, movieTitle);
            if (seatForm.ShowDialog() == DialogResult.OK)
            {
                if (_selectedMovieId > 0) LoadScreenings(_selectedMovieId);
                ReloadPoints();
            }
        }

        private void ReloadPoints()
        {
            DataTable dt = DBHelper.GetDataTable("SELECT points FROM users WHERE id=" + CurrentUser.UserId);
            if (dt.Rows.Count > 0) CurrentUser.Points = Convert.ToInt32(dt.Rows[0]["points"]);
            lblPointsClick.Text = $"  ⭐ {CurrentUser.Points}积分  ▸";
        }
    }
}
