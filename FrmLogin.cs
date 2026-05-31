using FrmLogin;
using System.Data;

namespace WinFormsApp1
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string zg_code = this.tbzg_code.Text.Trim();
            string zg_pwd = this.tbzg_pwd.Text.Trim();

            if (string.IsNullOrWhiteSpace(zg_code) || string.IsNullOrWhiteSpace(zg_pwd))
            {
                MessageBox.Show("请输入职工号和密码");
                return;
            }

            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "@zg_code", zg_code },
                    { "@zg_pwd", zg_pwd }
                };
                DataTable dt = DBHelper.GetDataTable(
                    "SELECT * FROM zg_info WHERE zg_code=@zg_code AND zg_pwd=@zg_pwd",
                    parameters);

                if (dt.Rows.Count > 0)
                {
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("用户名密码输入错误，请重试");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("连接失败: " + ex.Message);
            }
        }
    }
}
