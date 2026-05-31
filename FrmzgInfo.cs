using FrmLogin;
using System.Data;

namespace zb2026
{
    public partial class FrmzgInfo : Form
    {
        private DataTable dtZgInfo;

        public FrmzgInfo()
        {
            InitializeComponent();
        }

        private void FrmZginfo_load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                this.dtZgInfo = DBHelper.GetDataTable("SELECT * FROM zg_info");
                this.dgvZgInfo.DataSource = this.dtZgInfo;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载数据失败: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddZgInfo frmAddZgInfo = new frmAddZgInfo();
            DialogResult result = frmAddZgInfo.ShowDialog();

            if (result == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvZgInfo.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要修改的职工");
                return;
            }

            var row = dgvZgInfo.SelectedRows[0];
            string zgCode = row.Cells["zg_code"].Value?.ToString() ?? "";
            string zgName = row.Cells["zg_name"].Value?.ToString() ?? "";
            string zgPwd = row.Cells["zg_pwd"].Value?.ToString() ?? "";

            var editForm = new frmAddZgInfo();
            editForm.SetEditMode(zgCode, zgName, zgPwd);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvZgInfo.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要删除的职工");
                return;
            }

            var row = dgvZgInfo.SelectedRows[0];
            string zgCode = row.Cells["zg_code"].Value?.ToString() ?? "";
            string zgName = row.Cells["zg_name"].Value?.ToString() ?? "";

            var result = MessageBox.Show($"确定要删除职工「{zgName}」吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "@zg_code", zgCode }
                };
                DBHelper.ExecuteNonQuery("DELETE FROM zg_info WHERE zg_code = @zg_code", parameters);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
