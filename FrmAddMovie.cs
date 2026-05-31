using FrmLogin;
using System.Data;

namespace CinemaBooking
{
    public partial class FrmAddMovie : Form
    {
        private TextBox tbTitle;
        private TextBox tbGenre;
        private NumericUpDown nudDuration;
        private TextBox tbDescription;
        private DateTimePicker dtpRelease;
        private DateTimePicker dtpEnd;
        private ComboBox cbStatus;
        private Label lblFormTitle;
        private int? editMovieId;

        public FrmAddMovie()
        {
            InitializeForm();
        }

        public FrmAddMovie(DataRow movieRow)
        {
            InitializeForm();
            editMovieId = Convert.ToInt32(movieRow["id"]);
            Text = "编辑电影";
            lblFormTitle.Text = "编辑电影";

            tbTitle.Text = movieRow["title"]?.ToString() ?? "";
            tbGenre.Text = movieRow["genre"]?.ToString() ?? "";
            nudDuration.Value = Convert.ToDecimal(movieRow["duration"] ?? 120);
            tbDescription.Text = movieRow["description"]?.ToString() ?? "";

            if (movieRow["release_date"] != DBNull.Value)
                dtpRelease.Value = Convert.ToDateTime(movieRow["release_date"]);
            if (movieRow["show_end_date"] != DBNull.Value)
                dtpEnd.Value = Convert.ToDateTime(movieRow["show_end_date"]);

            int status = Convert.ToInt32(movieRow["status"] ?? 0);
            cbStatus.SelectedIndex = status switch
            {
                1 => 1,
                2 => 2,
                _ => 0
            };
        }

        private void InitializeForm()
        {
            Text = "添加电影";
            Size = new Size(520, 600);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Theme.AdminBg;
            Font = new Font("微软雅黑", 10);

            InitializeControls();
        }

        private void InitializeControls()
        {
            lblFormTitle = new Label
            {
                Text = "添加新电影",
                Font = new Font("微软雅黑", 16, FontStyle.Bold),
                ForeColor = Theme.AdminTitleFg,
                Location = new Point(20, 15),
                Size = new Size(480, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };

            int y = 65;
            AddField("电影名称", out tbTitle, ref y);
            AddField("类型（如：科幻,冒险）", out tbGenre, ref y);
            AddDurationField(ref y);
            AddField("剧情简介", out tbDescription, ref y, multiLine: true);
            AddDateField("上映日期", out dtpRelease, ref y);
            AddDateField("下映日期", out dtpEnd, ref y);
            AddStatusField(ref y);

            var btnCancel = new Button
            {
                Text = "取消",
                Location = new Point(100, y + 15),
                Size = new Size(130, 38),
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
                Location = new Point(260, y + 15),
                Size = new Size(130, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.AdminSuccess,
                ForeColor = Color.White,
                Font = new Font("微软雅黑", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            Controls.AddRange(new Control[] { lblFormTitle, btnCancel, btnSave });
        }

        private void AddField(string label, out TextBox tb, ref int y, bool multiLine = false)
        {
            var lbl = new Label
            {
                Text = label,
                Location = new Point(25, y),
                Size = new Size(460, 22),
                ForeColor = Theme.AdminTitleFg
            };
            tb = new TextBox
            {
                Location = new Point(25, y + 22),
                Size = new Size(460, multiLine ? 70 : 28),
                Font = new Font("微软雅黑", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = multiLine,
                MaxLength = multiLine ? 500 : 100
            };
            if (multiLine) tb.ScrollBars = ScrollBars.Vertical;

            Controls.Add(lbl);
            Controls.Add(tb);
            y += multiLine ? 100 : 58;
        }

        private void AddDurationField(ref int y)
        {
            var lbl = new Label { Text = "时长（分钟）", Location = new Point(25, y), Size = new Size(460, 22), ForeColor = Theme.AdminTitleFg };
            nudDuration = new NumericUpDown
            {
                Location = new Point(25, y + 22),
                Size = new Size(160, 28),
                Minimum = 1, Maximum = 600, Value = 120,
                Font = new Font("微软雅黑", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(lbl);
            Controls.Add(nudDuration);
            y += 58;
        }

        private void AddDateField(string label, out DateTimePicker dtp, ref int y)
        {
            var lbl = new Label { Text = label, Location = new Point(25, y), Size = new Size(460, 22), ForeColor = Theme.AdminTitleFg };
            dtp = new DateTimePicker
            {
                Location = new Point(25, y + 22),
                Size = new Size(220, 28),
                Font = new Font("微软雅黑", 10),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            Controls.Add(lbl);
            Controls.Add(dtp);
            y += 58;
        }

        private void AddStatusField(ref int y)
        {
            var lbl = new Label { Text = "初始状态", Location = new Point(25, y), Size = new Size(460, 22), ForeColor = Theme.AdminTitleFg };
            cbStatus = new ComboBox
            {
                Location = new Point(25, y + 22),
                Size = new Size(220, 28),
                Font = new Font("微软雅黑", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbStatus.Items.AddRange(new[] { "即将上映（按日期自动更新）", "上映中", "已下架" });
            cbStatus.SelectedIndex = 0;
            Controls.Add(lbl);
            Controls.Add(cbStatus);
            y += 58;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTitle.Text))
            {
                MessageBox.Show("请输入电影名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbTitle.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(tbGenre.Text))
            {
                MessageBox.Show("请输入电影类型", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbGenre.Focus();
                return;
            }

            int status = cbStatus.SelectedIndex switch
            {
                1 => 1,
                2 => 2,
                _ => 0
            };

            string title = tbTitle.Text.Trim();
            string genre = tbGenre.Text.Trim();
            string desc = tbDescription.Text.Trim();
            string releaseDate = dtpRelease.Value.ToString("yyyy-MM-dd");
            string endDate = dtpEnd.Value.ToString("yyyy-MM-dd");
            int duration = (int)nudDuration.Value;

            try
            {
                if (editMovieId.HasValue)
                {
                    var parameters = new Dictionary<string, object>
                    {
                        { "@title", title },
                        { "@genre", genre },
                        { "@duration", duration },
                        { "@description", desc },
                        { "@release_date", releaseDate },
                        { "@show_end_date", endDate },
                        { "@status", status },
                        { "@id", editMovieId.Value }
                    };
                    DBHelper.ExecuteNonQuery(
                        @"UPDATE movies SET title=@title, genre=@genre, duration=@duration,
                          description=@description, release_date=@release_date,
                          show_end_date=@show_end_date, status=@status WHERE id=@id",
                        parameters);
                    MessageBox.Show($"电影《{title}》修改成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var parameters = new Dictionary<string, object>
                    {
                        { "@title", title },
                        { "@genre", genre },
                        { "@duration", duration },
                        { "@description", desc },
                        { "@release_date", releaseDate },
                        { "@show_end_date", endDate },
                        { "@status", status }
                    };
                    DBHelper.ExecuteNonQuery(
                        @"INSERT INTO movies (title, genre, duration, description, release_date, show_end_date, status)
                          VALUES (@title, @genre, @duration, @description, @release_date, @show_end_date, @status)",
                        parameters);
                    MessageBox.Show($"电影《{title}》添加成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
}
