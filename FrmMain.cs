using CinemaBooking;
using zb2026;

namespace FrmLogin
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            Text = "元宝电影院 - 管理后台";
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnZgInfo_Click(object sender, EventArgs e)
        {
            FrmzgInfo frmZgInfo = new FrmzgInfo();
            frmZgInfo.ShowDialog();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
        }

        private void btnAdminDashboard_Click(object sender, EventArgs e)
        {
            FrmAdminMain admin = new FrmAdminMain();
            admin.ShowDialog();
        }
    }
}
