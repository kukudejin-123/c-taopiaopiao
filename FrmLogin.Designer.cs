namespace WinFormsApp1
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tbzg_code = new TextBox();
            tbzg_pwd = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("楷体", 22.125F, FontStyle.Bold);
            label1.Location = new Point(275, 58);
            label1.Name = "label1";
            label1.Size = new Size(251, 37);
            label1.TabIndex = 0;
            label1.Text = "员工登录";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(202, 132);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 1;
            label2.Text = "职工号：";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(217, 194);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "密码：";
            // 
            // tbzg_code
            // 
            tbzg_code.Location = new Point(277, 132);
            tbzg_code.Name = "tbzg_code";
            tbzg_code.Size = new Size(302, 27);
            tbzg_code.TabIndex = 3;
            // 
            // tbzg_pwd
            // 
            tbzg_pwd.Location = new Point(277, 194);
            tbzg_pwd.Name = "tbzg_pwd";
            tbzg_pwd.PasswordChar = '*';
            tbzg_pwd.Size = new Size(302, 27);
            tbzg_pwd.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(305, 270);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 5;
            button1.Text = "登录";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(445, 270);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 6;
            button2.Text = "取消";
            button2.UseVisualStyleBackColor = true;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(tbzg_pwd);
            Controls.Add(tbzg_code);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "员工登录";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbzg_code;
        private TextBox tbzg_pwd;
        private Button button1;
        private Button button2;
    }
}
