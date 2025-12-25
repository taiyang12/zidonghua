namespace TestPro
{
    partial class Login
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
            lblTip = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            LoginIn = new AntdUI.Button();
            BackOut = new AntdUI.Button();
            pictureBox1 = new PictureBox();
            txtAccount = new AntdUI.Input();
            txtPassword = new AntdUI.Input();
            label4 = new Label();
            Version = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTip
            // 
            lblTip.AutoSize = true;
            lblTip.ForeColor = Color.Red;
            lblTip.Location = new Point(365, 195);
            lblTip.Name = "lblTip";
            lblTip.Size = new Size(0, 17);
            lblTip.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.Location = new Point(351, 127);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(35, 17);
            label3.TabIndex = 12;
            label3.Text = "密码:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label2.Location = new Point(351, 60);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(47, 17);
            label2.TabIndex = 11;
            label2.Text = "用户名:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("宋体", 15.75F);
            label1.ForeColor = SystemColors.InactiveCaptionText;
            label1.Location = new Point(353, 12);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 21);
            label1.TabIndex = 10;
            // 
            // LoginIn
            // 
            LoginIn.Location = new Point(365, 214);
            LoginIn.Margin = new Padding(2);
            LoginIn.Name = "LoginIn";
            LoginIn.Size = new Size(88, 41);
            LoginIn.TabIndex = 18;
            LoginIn.Text = "登录";
            LoginIn.Type = AntdUI.TTypeMini.Primary;
            LoginIn.Click += LoginIn_Click;
            // 
            // BackOut
            // 
            BackOut.Location = new Point(497, 214);
            BackOut.Margin = new Padding(2);
            BackOut.Name = "BackOut";
            BackOut.Size = new Size(88, 41);
            BackOut.TabIndex = 19;
            BackOut.Text = "关闭";
            BackOut.Type = AntdUI.TTypeMini.Warn;
            BackOut.Click += BackOut_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._3;
            pictureBox1.Location = new Point(8, 7);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(337, 298);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 23;
            pictureBox1.TabStop = false;
            // 
            // txtAccount
            // 
            txtAccount.AllowClear = true;
            txtAccount.Location = new Point(360, 79);
            txtAccount.Margin = new Padding(2);
            txtAccount.Name = "txtAccount";
            txtAccount.Size = new Size(242, 35);
            txtAccount.TabIndex = 21;
            // 
            // txtPassword
            // 
            txtPassword.AllowClear = true;
            txtPassword.Location = new Point(360, 146);
            txtPassword.Margin = new Padding(2);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(242, 35);
            txtPassword.TabIndex = 22;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(497, 288);
            label4.Name = "label4";
            label4.Size = new Size(47, 17);
            label4.TabIndex = 24;
            label4.Text = "版本号:";
            // 
            // Version
            // 
            Version.AutoSize = true;
            Version.Location = new Point(550, 288);
            Version.Name = "Version";
            Version.Size = new Size(0, 17);
            Version.TabIndex = 25;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(611, 314);
            Controls.Add(Version);
            Controls.Add(label4);
            Controls.Add(txtPassword);
            Controls.Add(txtAccount);
            Controls.Add(pictureBox1);
            Controls.Add(BackOut);
            Controls.Add(LoginIn);
            Controls.Add(lblTip);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2);
            MaximizeBox = false;
            MaximumSize = new Size(611, 314);
            MinimizeBox = false;
            MinimumSize = new Size(611, 314);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTip;
        private Label label3;
        private Label label2;
        private Label label1;
        private AntdUI.Button LoginIn;
        private AntdUI.Button BackOut;
        private PictureBox pictureBox1;
        private AntdUI.Input txtAccount;
        private AntdUI.Input txtPassword;
        private Label label4;
        private Label Version;
    }
}