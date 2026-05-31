namespace FrmLogin
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnZgInfo = new Button();
            btnAdminDashboard = new Button();
            SuspendLayout();
            //
            // btnZgInfo
            //
            btnZgInfo.Location = new Point(30, 30);
            btnZgInfo.Name = "btnZgInfo";
            btnZgInfo.Size = new Size(140, 50);
            btnZgInfo.TabIndex = 0;
            btnZgInfo.Text = "职工信息管理";
            btnZgInfo.UseVisualStyleBackColor = true;
            btnZgInfo.Click += btnZgInfo_Click;
            //
            // btnAdminDashboard
            //
            btnAdminDashboard.Location = new Point(200, 30);
            btnAdminDashboard.Name = "btnAdminDashboard";
            btnAdminDashboard.Size = new Size(140, 50);
            btnAdminDashboard.TabIndex = 1;
            btnAdminDashboard.Text = "影院管理后台";
            btnAdminDashboard.UseVisualStyleBackColor = true;
            btnAdminDashboard.Click += btnAdminDashboard_Click;
            //
            // FrmMain
            //
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAdminDashboard);
            Controls.Add(btnZgInfo);
            Name = "FrmMain";
            Text = "元宝电影院 - 管理后台";
            Load += FrmMain_Load;
            ResumeLayout(false);
        }

        private Button btnZgInfo;
        private Button btnAdminDashboard;
    }
}
