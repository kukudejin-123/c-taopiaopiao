using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmAddScreening : Form
    {
        private ComboBox cbMovie;
        private ComboBox cbHall;
        private DateTimePicker dtpShowDate;
        private DateTimePicker dtpStartTime;
        private DateTimePicker dtpEndTime;
        private NumericUpDown nudPrice;
        private NumericUpDown nudTotalSeats;
        private ComboBox cbStatus;
        private int? editScreeningId;

        public FrmAddScreening()
        {
            InitializeForm();
        }

        public FrmAddScreening(DataRow scrRow)
        {
            InitializeForm();
            editScreeningId = Convert.ToInt32(scrRow["id"]);
            Text = "编辑场次";

            // 预填数据
            dtpShowDate.Value = Convert.ToDateTime(scrRow["show_date"]);
            dtpStartTime.Value = DateTime.Today.Add((TimeSpan)scrRow["start_time"]);
            dtpEndTime.Value = DateTime.Today.Add((TimeSpan)scrRow["end_time"]);
            nudPrice.Value = Convert.ToDecimal(scrRow["base_price"] ?? 60);
            nudTotalSeats.Value = Convert.ToDecimal(scrRow["total_seats"] ?? 100);
            cbStatus.SelectedIndex = Convert.ToInt32(scrRow["status"] ?? 1) == 1 ? 0 : 1;

            // 延迟选中下拉框（数据已加载后）
            Load += (s, e) =>
            {
                SelectComboByValue(cbMovie, scrRow["movie_id"]?.ToString());
                SelectComboByValue(cbHall, scrRow["hall_id"]?.ToString());
            };
        }

        private void SelectComboByValue(ComboBox cb, string? value)
        {
            if (string.IsNullOrEmpty(value)) return;
            foreach (var item in cb.Items)
            {
                if (item is ComboItem ci && ci.Value == value)
                {
                    cb.SelectedItem = item;
                    return;
                }
            }
        }

        private void InitializeForm()
        {
            Text = "添加场次";
            Size = new Size(500, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Theme.AdminBg;
            Font = new Font("微软雅黑", 10);

            var lblTitle = new Label
            {
                Text = "添加新场次",
                Font = new Font("微软雅黑", 16, FontStyle.Bold),
                ForeColor = Theme.AdminTitleFg,
                Location = new Point(20, 15),
                Size = new Size(460, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };

            int y = 60;

            // 选择电影
            var lblMovie = new Label { Text = "选择电影", Location = new Point(25, y), Size = new Size(440, 22), ForeColor = Theme.AdminTitleFg };
            cbMovie = new ComboBox
            {
                Location = new Point(25, y + 22),
                Size = new Size(440, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("微软雅黑", 10)
            };
            LoadMoviesToCombo();
            Controls.Add(lblMovie);
            Controls.Add(cbMovie);
            y += 62;

            // 选择影厅
            var lblHall = new Label { Text = "选择影院/影厅", Location = new Point(25, y), Size = new Size(440, 22), ForeColor = Theme.AdminTitleFg };
            cbHall = new ComboBox
            {
                Location = new Point(25, y + 22),
                Size = new Size(440, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("微软雅黑", 10)
            };
            LoadHallsToCombo();
            Controls.Add(lblHall);
            Controls.Add(cbHall);
            y += 62;

            // 放映日期
            var lblDate = new Label { Text = "放映日期", Location = new Point(25, y), Size = new Size(200, 22), ForeColor = Theme.AdminTitleFg };
            dtpShowDate = new DateTimePicker
            {
                Location = new Point(25, y + 22),
                Size = new Size(200, 28),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Font = new Font("微软雅黑", 10)
            };
            Controls.Add(lblDate);
            Controls.Add(dtpShowDate);
            y += 62;

            // 开始/结束时间
            var lblStart = new Label { Text = "开始时间", Location = new Point(25, y), Size = new Size(200, 22), ForeColor = Theme.AdminTitleFg };
            dtpStartTime = new DateTimePicker
            {
                Location = new Point(25, y + 22),
                Size = new Size(200, 28),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(19),
                Font = new Font("微软雅黑", 10)
            };

            var lblEnd = new Label { Text = "结束时间", Location = new Point(250, y), Size = new Size(200, 22), ForeColor = Theme.AdminTitleFg };
            dtpEndTime = new DateTimePicker
            {
                Location = new Point(250, y + 22),
                Size = new Size(200, 28),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(21).AddMinutes(30),
                Font = new Font("微软雅黑", 10)
            };
            Controls.Add(lblStart);
            Controls.Add(dtpStartTime);
            Controls.Add(lblEnd);
            Controls.Add(dtpEndTime);
            y += 62;

            // 票价和座位数
            var lblPrice = new Label { Text = "票价（元）", Location = new Point(25, y), Size = new Size(200, 22), ForeColor = Theme.AdminTitleFg };
            nudPrice = new NumericUpDown
            {
                Location = new Point(25, y + 22),
                Size = new Size(200, 28),
                Minimum = 1,
                Maximum = 999,
                Value = 60,
                DecimalPlaces = 1,
                Font = new Font("微软雅黑", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblSeats = new Label { Text = "总座位数", Location = new Point(250, y), Size = new Size(200, 22), ForeColor = Theme.AdminTitleFg };
            nudTotalSeats = new NumericUpDown
            {
                Location = new Point(250, y + 22),
                Size = new Size(200, 28),
                Minimum = 1,
                Maximum = 999,
                Value = 100,
                Font = new Font("微软雅黑", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(lblPrice);
            Controls.Add(nudPrice);
            Controls.Add(lblSeats);
            Controls.Add(nudTotalSeats);
            y += 62;

            // 状态
            var lblStatus = new Label { Text = "状态", Location = new Point(25, y), Size = new Size(200, 22), ForeColor = Theme.AdminTitleFg };
            cbStatus = new ComboBox
            {
                Location = new Point(25, y + 22),
                Size = new Size(200, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("微软雅黑", 10)
            };
            cbStatus.Items.AddRange(new[] { "开放", "关闭" });
            cbStatus.SelectedIndex = 0;
            Controls.Add(lblStatus);
            Controls.Add(cbStatus);
            y += 62;

            // 按钮
            var btnCancel = new Button
            {
                Text = "取消",
                Location = new Point(100, y + 10),
                Size = new Size(120, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.BtnCancelBg,
                ForeColor = Color.White,
                Font = new Font("微软雅黑", 11),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            var btnSave = new Button
            {
                Text = "保存",
                Location = new Point(250, y + 10),
                Size = new Size(120, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.AdminSuccess,
                ForeColor = Color.White,
                Font = new Font("微软雅黑", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            Controls.AddRange(new Control[] { lblTitle, btnCancel, btnSave });
        }

        private void LoadMoviesToCombo()
        {
            try
            {
                DataTable dt = DBHelper.GetDataTable("SELECT id, title FROM movies WHERE status IN (0, 1) ORDER BY id");
                cbMovie.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    cbMovie.Items.Add(new ComboItem(row["id"].ToString()!, row["title"].ToString()!));
                }
                if (cbMovie.Items.Count > 0) cbMovie.SelectedIndex = 0;
            }
            catch { }
        }

        private void LoadHallsToCombo()
        {
            try
            {
                DataTable dt = DBHelper.GetDataTable(
                    @"SELECT h.id, CONCAT(c.name, ' - ', h.hall_name) as hall_info
                      FROM cinema_halls h INNER JOIN cinemas c ON c.id = h.cinema_id ORDER BY c.name, h.hall_name");
                cbHall.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    cbHall.Items.Add(new ComboItem(row["id"].ToString()!, row["hall_info"].ToString()!));
                }
                if (cbHall.Items.Count > 0) cbHall.SelectedIndex = 0;
            }
            catch { }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cbMovie.SelectedItem == null)
            {
                MessageBox.Show("请选择电影", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbHall.SelectedItem == null)
            {
                MessageBox.Show("请选择影厅", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string movieId = ((ComboItem)cbMovie.SelectedItem).Value;
            string hallId = ((ComboItem)cbHall.SelectedItem).Value;
            string showDate = dtpShowDate.Value.ToString("yyyy-MM-dd");
            string startTime = dtpStartTime.Value.ToString("HH:mm:ss");
            string endTime = dtpEndTime.Value.ToString("HH:mm:ss");
            decimal price = nudPrice.Value;
            int totalSeats = (int)nudTotalSeats.Value;
            int status = cbStatus.SelectedIndex == 0 ? 1 : 0;

            try
            {
                if (editScreeningId.HasValue)
                {
                    var parameters = new Dictionary<string, object>
                    {
                        { "@movie_id", movieId },
                        { "@hall_id", hallId },
                        { "@show_date", showDate },
                        { "@start_time", startTime },
                        { "@end_time", endTime },
                        { "@base_price", price },
                        { "@total_seats", totalSeats },
                        { "@remaining_seats", totalSeats },
                        { "@status", status },
                        { "@id", editScreeningId.Value }
                    };
                    DBHelper.ExecuteNonQuery(
                        @"UPDATE screenings SET movie_id=@movie_id, hall_id=@hall_id, show_date=@show_date,
                          start_time=@start_time, end_time=@end_time, base_price=@base_price,
                          total_seats=@total_seats, remaining_seats=@remaining_seats, status=@status
                          WHERE id=@id",
                        parameters);
                    MessageBox.Show("场次修改成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var parameters = new Dictionary<string, object>
                    {
                        { "@movie_id", movieId },
                        { "@hall_id", hallId },
                        { "@show_date", showDate },
                        { "@start_time", startTime },
                        { "@end_time", endTime },
                        { "@base_price", price },
                        { "@total_seats", totalSeats },
                        { "@remaining_seats", totalSeats },
                        { "@status", status }
                    };
                    DBHelper.ExecuteNonQuery(
                        @"INSERT INTO screenings (movie_id, hall_id, show_date, start_time, end_time,
                          base_price, total_seats, remaining_seats, status)
                          VALUES (@movie_id, @hall_id, @show_date, @start_time, @end_time,
                          @base_price, @total_seats, @remaining_seats, @status)",
                        parameters);
                    MessageBox.Show("场次添加成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal class ComboItem
    {
        public string Value { get; }
        public string Text { get; }

        public ComboItem(string value, string text)
        {
            Value = value;
            Text = text;
        }

        public override string ToString() => Text;
    }
}
