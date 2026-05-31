using FrmLogin;

namespace zb2026
{
    public partial class frmAddZgInfo : Form
    {
        private string? originalZgCode;

        public bool IsEditMode => originalZgCode != null;

        public frmAddZgInfo()
        {
            InitializeComponent();
        }

        public void SetEditMode(string zgCode, string zgName, string zgPwd)
        {
            originalZgCode = zgCode;
            Text = "修改职工信息";
            btnOk.Text = "修改";
            tbZgCode.Text = zgCode;
            tbZgCode.ReadOnly = true;
            tbZgName.Text = zgName;
            tbZgPwd.Text = zgPwd;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string zgCode = tbZgCode.Text.Trim();
            string zgName = tbZgName.Text.Trim();
            string zgPwd = tbZgPwd.Text.Trim();

            if (string.IsNullOrWhiteSpace(zgCode) || string.IsNullOrWhiteSpace(zgName) || string.IsNullOrWhiteSpace(zgPwd))
            {
                MessageBox.Show("请填写完整的职工信息");
                return;
            }

            try
            {
                if (IsEditMode)
                {
                    var parameters = new Dictionary<string, object>
                    {
                        { "@zg_name", zgName },
                        { "@zg_pwd", zgPwd },
                        { "@zg_code", originalZgCode }
                    };
                    int flag = DBHelper.ExecuteNonQuery(
                        "UPDATE zg_info SET zg_name = @zg_name, zg_pwd = @zg_pwd WHERE zg_code = @zg_code",
                        parameters);
                    if (flag > 0)
                        this.DialogResult = DialogResult.OK;
                    else
                        MessageBox.Show("修改失败");
                }
                else
                {
                    var parameters = new Dictionary<string, object>
                    {
                        { "@zg_code", zgCode },
                        { "@zg_name", zgName },
                        { "@zg_pwd", zgPwd }
                    };
                    int flag = DBHelper.ExecuteNonQuery(
                        "INSERT INTO zg_info (zg_code, zg_name, zg_pwd, zg_status) VALUES (@zg_code, @zg_name, @zg_pwd, 1)",
                        parameters);
                    if (flag > 0)
                        this.DialogResult = DialogResult.OK;
                    else
                        MessageBox.Show("添加失败");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
