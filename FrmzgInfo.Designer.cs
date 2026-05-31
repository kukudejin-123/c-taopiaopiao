namespace zb2026
{
    partial class FrmzgInfo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvZgInfo = new DataGridView();
            zg_code = new DataGridViewTextBoxColumn();
            zg_name = new DataGridViewTextBoxColumn();
            zg_pwd = new DataGridViewTextBoxColumn();
            zg_status = new DataGridViewTextBoxColumn();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvZgInfo).BeginInit();
            SuspendLayout();
            // 
            // dgvZgInfo
            // 
            dgvZgInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvZgInfo.Columns.AddRange(new DataGridViewColumn[] { zg_code, zg_name, zg_pwd, zg_status });
            dgvZgInfo.Location = new Point(12, 32);
            dgvZgInfo.Name = "dgvZgInfo";
            dgvZgInfo.RowHeadersWidth = 51;
            dgvZgInfo.Size = new Size(760, 264);
            dgvZgInfo.TabIndex = 0;
            dgvZgInfo.CellContentClick += dataGridView1_CellContentClick;
            // 
            // zg_code
            // 
            zg_code.DataPropertyName = "zg_code";
            zg_code.HeaderText = "用户名";
            zg_code.MinimumWidth = 6;
            zg_code.Name = "zg_code";
            zg_code.Width = 125;
            // 
            // zg_name
            // 
            zg_name.DataPropertyName = "zg_name";
            zg_name.HeaderText = "职工名";
            zg_name.MinimumWidth = 6;
            zg_name.Name = "zg_name";
            zg_name.Width = 125;
            // 
            // zg_pwd
            // 
            zg_pwd.DataPropertyName = "zg_pwd";
            zg_pwd.HeaderText = "职工密码";
            zg_pwd.MinimumWidth = 6;
            zg_pwd.Name = "zg_pwd";
            zg_pwd.Width = 125;
            // 
            // zg_status
            // 
            zg_status.DataPropertyName = "zg_status";
            zg_status.HeaderText = "职工状态";
            zg_status.MinimumWidth = 6;
            zg_status.Name = "zg_status";
            zg_status.Width = 125;
            // 
            // button1
            // 
            button1.Location = new Point(12, 365);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "添加";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(168, 365);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "修改";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            //
            // button3
            //
            button3.Location = new Point(323, 365);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 3;
            button3.Text = "删除";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            //
            // button4
            //
            button4.Location = new Point(653, 409);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 4;
            button4.Text = "退出";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // FrmzgInfo
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dgvZgInfo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmzgInfo";
            Text = "职工信息";
            Load += FrmZginfo_load;
            ((System.ComponentModel.ISupportInitialize)dgvZgInfo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvZgInfo;
        private DataGridViewTextBoxColumn zg_code;
        private DataGridViewTextBoxColumn zg_name;
        private DataGridViewTextBoxColumn zg_pwd;
        private DataGridViewTextBoxColumn zg_status;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
    }
}