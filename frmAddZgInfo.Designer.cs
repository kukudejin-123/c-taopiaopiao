namespace zb2026
{
    partial class frmAddZgInfo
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tbZgCode = new TextBox();
            tbZgName = new TextBox();
            tbZgPwd = new TextBox();
            btnOk = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(207, 86);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 0;
            label1.Text = "职工号：";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(222, 158);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 1;
            label2.Text = "姓名：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(222, 225);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "密码：";
            // 
            // tbZgCode
            // 
            tbZgCode.Location = new Point(282, 83);
            tbZgCode.Name = "tbZgCode";
            tbZgCode.Size = new Size(245, 27);
            tbZgCode.TabIndex = 3;
            // 
            // tbZgName
            // 
            tbZgName.Location = new Point(282, 150);
            tbZgName.Name = "tbZgName";
            tbZgName.Size = new Size(245, 27);
            tbZgName.TabIndex = 4;
            // 
            // tbZgPwd
            // 
            tbZgPwd.Location = new Point(282, 222);
            tbZgPwd.Name = "tbZgPwd";
            tbZgPwd.Size = new Size(245, 27);
            tbZgPwd.TabIndex = 5;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(243, 297);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(94, 29);
            btnOk.TabIndex = 6;
            btnOk.Text = "添加";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(416, 297);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 7;
            button2.Text = "取消";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // frmAddZgInfo
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(btnOk);
            Controls.Add(tbZgPwd);
            Controls.Add(tbZgName);
            Controls.Add(tbZgCode);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddZgInfo";
            Text = "职工数据添加";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        internal TextBox tbZgCode;
        internal TextBox tbZgName;
        internal TextBox tbZgPwd;
        private Button btnOk;
        private Button button2;
    }
}