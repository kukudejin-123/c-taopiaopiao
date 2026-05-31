using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmAdminMain : Form
    {
        private TabControl tabControl;
        private DataGridView dgvMovies;
        private DataGridView dgvScreenings;
        private DataGridView dgvOrders;

        public FrmAdminMain()
        {
            Text = "元宝电影院 - 管理后台";
            Size = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.AdminBg;
            Font = new Font("微软雅黑", 10);

            InitializeLayout();
            LoadMovies();
            LoadScreenings();
            LoadOrders();
        }

        private void InitializeLayout()
        {
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("微软雅黑", 11),
                Padding = new Point(15, 8)
            };

            // ========== Tab 1: 电影管理 ==========
            var tabMovies = new TabPage("电影管理");
            dgvMovies = CreateDataGrid();
            tabMovies.Controls.Add(dgvMovies);

            var pnlMovieBtns = new FlowLayoutPanel { Height = 45, Dock = DockStyle.Top, Padding = new Padding(5, 8, 5, 0), BackColor = Theme.AdminBg };
            var btnRefreshMovies = MakeAdminBtn("刷新", Theme.AdminPrimary, () => LoadMovies());
            var btnAutoUpdate = MakeAdminBtn("自动上下架", Theme.AdminSuccess, () => RunAutoUpdate());
            var btnAddMovie = MakeAdminBtn("添加电影", Theme.AdminSuccess, () =>
            {
                using var frm = new FrmAddMovie();
                if (frm.ShowDialog() == DialogResult.OK) LoadMovies();
            });
            var btnEditMovie = MakeAdminBtn("编辑电影", Theme.AdminWarning, () => EditMovie());
            var btnOffline = MakeAdminBtn("下架选中", Theme.AdminDanger, () => SetMovieStatus(2, "下架"));
            var btnOnline = MakeAdminBtn("上架选中", Theme.AdminPrimary, () => SetMovieStatus(1, "上架"));
            var btnDelMovie = MakeAdminBtn("删除电影", Theme.Danger, () => DeleteMovie());

            pnlMovieBtns.Controls.AddRange(new Control[] { btnRefreshMovies, btnAutoUpdate, btnAddMovie, btnEditMovie, btnOffline, btnOnline, btnDelMovie });
            tabMovies.Controls.Add(pnlMovieBtns);

            // ========== Tab 2: 场次管理 ==========
            var tabScreenings = new TabPage("场次管理");
            dgvScreenings = CreateDataGrid();
            tabScreenings.Controls.Add(dgvScreenings);
            var pnlScrBtns = new FlowLayoutPanel { Height = 45, Dock = DockStyle.Top, Padding = new Padding(5, 8, 5, 0), BackColor = Theme.AdminBg };
            var btnRefreshScr = MakeAdminBtn("刷新", Theme.AdminPrimary, () => LoadScreenings());
            var btnAddScr = MakeAdminBtn("添加场次", Theme.AdminSuccess, () =>
            {
                using var frm = new FrmAddScreening();
                if (frm.ShowDialog() == DialogResult.OK) LoadScreenings();
            });
            var btnEditScr = MakeAdminBtn("编辑场次", Theme.AdminWarning, () => EditScreening());
            var btnDelScr = MakeAdminBtn("删除场次", Theme.AdminDanger, () => DeleteScreening());
            pnlScrBtns.Controls.AddRange(new Control[] { btnRefreshScr, btnAddScr, btnEditScr, btnDelScr });
            tabScreenings.Controls.Add(pnlScrBtns);

            // ========== Tab 3: 订单管理 ==========
            var tabOrders = new TabPage("订单管理");
            dgvOrders = CreateDataGrid();
            tabOrders.Controls.Add(dgvOrders);
            var pnlOrdBtns = new FlowLayoutPanel { Height = 45, Dock = DockStyle.Top, Padding = new Padding(5, 8, 5, 0), BackColor = Theme.AdminBg };
            var btnRefreshOrd = MakeAdminBtn("刷新订单", Theme.AdminPrimary, () => LoadOrders());
            pnlOrdBtns.Controls.Add(btnRefreshOrd);
            tabOrders.Controls.Add(pnlOrdBtns);

            tabControl.TabPages.Add(tabMovies);
            tabControl.TabPages.Add(tabScreenings);
            tabControl.TabPages.Add(tabOrders);

            Controls.Add(tabControl);
        }

        private DataGridView CreateDataGrid()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = Theme.FrmDefault
            };
            Theme.StyleDataGridView(dgv);
            return dgv;
        }

        private Button MakeAdminBtn(string text, Color color, Action onClick)
        {
            var btn = new Button
            {
                Text = text, Size = new Size(100, 32),
                BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = Theme.Body8,
                Margin = new Padding(3, 0, 3, 0), Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => onClick();
            return btn;
        }

        // ==================== 电影管理 ====================

        private void LoadMovies()
        {
            try
            {
                DataTable dt = DBHelper.GetDataTable(
                    @"SELECT id, title, genre, duration,
                      CASE WHEN status=1 THEN '上映中' WHEN status=0 THEN '即将上映' ELSE '已下架' END as status_text,
                      release_date, show_end_date FROM movies ORDER BY id");
                dgvMovies.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载电影失败: " + ex.Message);
            }
        }

        private void EditMovie()
        {
            if (dgvMovies.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要编辑的电影", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvMovies.SelectedRows[0];
            int movieId = Convert.ToInt32(row.Cells["id"].Value);

            try
            {
                var parameters = new Dictionary<string, object> { { "@id", movieId } };
                DataTable dt = DBHelper.GetDataTable("SELECT * FROM movies WHERE id = @id", parameters);
                if (dt.Rows.Count == 0) return;

                DataRow movieRow = dt.Rows[0];
                using var frm = new FrmAddMovie(movieRow);
                if (frm.ShowDialog() == DialogResult.OK) LoadMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载电影信息失败: " + ex.Message);
            }
        }

        private void DeleteMovie()
        {
            if (dgvMovies.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要删除的电影", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvMovies.SelectedRows[0];
            int movieId = Convert.ToInt32(row.Cells["id"].Value);
            string title = row.Cells["title"].Value?.ToString() ?? "";

            var result = MessageBox.Show($"确定要删除电影《{title}》吗？\n同时会删除该电影的所有场次数据。", "确认删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                var p = new Dictionary<string, object> { { "@id", movieId } };
                DBHelper.ExecuteNonQuery("DELETE FROM screenings WHERE movie_id = @id", p);
                DBHelper.ExecuteNonQuery("DELETE FROM movies WHERE id = @id", p);
                MessageBox.Show($"《{title}》已删除", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMovies();
                LoadScreenings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetMovieStatus(int newStatus, string actionName)
        {
            if (dgvMovies.SelectedRows.Count == 0)
            {
                MessageBox.Show($"请先在列表中选择要{actionName}的电影", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvMovies.SelectedRows[0];
            int movieId = Convert.ToInt32(row.Cells["id"].Value);
            string title = row.Cells["title"].Value?.ToString() ?? "";

            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "@status", newStatus },
                    { "@id", movieId }
                };
                DBHelper.ExecuteNonQuery("UPDATE movies SET status = @status WHERE id = @id", parameters);

                if (newStatus == 2)
                {
                    var scrParams = new Dictionary<string, object> { { "@movie_id", movieId } };
                    DBHelper.ExecuteNonQuery(
                        @"UPDATE screenings SET status = 0 WHERE movie_id = @movie_id AND show_date >= CURDATE() AND status = 1",
                        scrParams);
                }

                MessageBox.Show($"《{title}》已{actionName}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMovies();
                LoadScreenings();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{actionName}失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RunAutoUpdate()
        {
            try
            {
                var (published, unpublished) = MovieService.AutoUpdateStatus();
                int closedScreenings = MovieService.CloseExpiredScreenings();

                string msg = $"自动上下架完成！\n\n";
                if (published > 0) msg += $"自动上线: {published} 部\n";
                if (unpublished > 0) msg += $"自动下架: {unpublished} 部\n";
                if (published == 0 && unpublished == 0) msg += "所有电影状态已是最新，无需变更。\n";
                if (closedScreenings > 0) msg += $"关闭过期场次: {closedScreenings} 个\n";

                MessageBox.Show(msg, "自动上下架", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadMovies();
                LoadScreenings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("操作失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== 场次管理 ====================

        private void LoadScreenings()
        {
            try
            {
                DataTable dt = DBHelper.GetDataTable(
                    @"SELECT s.id, m.title as movie, c.name as cinema, h.hall_name,
                      s.show_date, s.start_time, s.end_time, s.base_price,
                      s.remaining_seats, s.total_seats,
                      CASE WHEN s.status=1 THEN '开放' ELSE '关闭' END as status_text
                      FROM screenings s
                      INNER JOIN movies m ON m.id = s.movie_id
                      INNER JOIN cinema_halls h ON h.id = s.hall_id
                      INNER JOIN cinemas c ON c.id = h.cinema_id
                      ORDER BY s.show_date DESC, s.start_time");
                dgvScreenings.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载场次失败: " + ex.Message);
            }
        }

        private void EditScreening()
        {
            if (dgvScreenings.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要编辑的场次", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvScreenings.SelectedRows[0];
            int screeningId = Convert.ToInt32(row.Cells["id"].Value);

            try
            {
                var parameters = new Dictionary<string, object> { { "@id", screeningId } };
                DataTable dt = DBHelper.GetDataTable("SELECT * FROM screenings WHERE id = @id", parameters);
                if (dt.Rows.Count == 0) return;

                DataRow scrRow = dt.Rows[0];
                using var frm = new FrmAddScreening(scrRow);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadScreenings();
                    LoadMovies();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载场次信息失败: " + ex.Message);
            }
        }

        private void DeleteScreening()
        {
            if (dgvScreenings.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要删除的场次", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvScreenings.SelectedRows[0];
            int screeningId = Convert.ToInt32(row.Cells["id"].Value);
            string movie = row.Cells["movie"].Value?.ToString() ?? "";
            string showDate = row.Cells["show_date"].Value?.ToString() ?? "";

            var result = MessageBox.Show($"确定要删除《{movie}》{showDate} 的场次吗？", "确认删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                var p = new Dictionary<string, object> { { "@id", screeningId } };
                DBHelper.ExecuteNonQuery("DELETE FROM screenings WHERE id = @id", p);
                MessageBox.Show("场次已删除", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadScreenings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== 订单管理 ====================

        private void LoadOrders()
        {
            try
            {
                DBHelper.ExpireTimedOutOrders();
                DataTable dt = DBHelper.GetDataTable(
                    @"SELECT o.id, o.order_no, u.username as user, m.title as movie,
                      o.total_amount, o.pay_amount,
                      CASE WHEN o.order_status=0 THEN '待支付' WHEN o.order_status=1 THEN '已支付' WHEN o.order_status=3 THEN '已退款' ELSE '已取消' END as status_text,
                      o.pay_method, o.order_time, o.pay_time
                      FROM orders o
                      INNER JOIN users u ON u.id = o.user_id
                      INNER JOIN screenings s ON s.id = o.screening_id
                      INNER JOIN movies m ON m.id = s.movie_id
                      ORDER BY o.order_time DESC");
                dgvOrders.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载订单失败: " + ex.Message);
            }
        }
    }
}
