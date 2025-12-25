namespace AutoUpdate
{
    partial class AutoUp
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
            lblTitle = new Label();
            lblVersion = new Label();
            txtUpdateDesc = new TextBox();
            lblDescTitle = new Label();
            progressBar = new ProgressBar();
            lblProgress = new Label();
            btnUpdate = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("微软雅黑", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblTitle.ForeColor = Color.FromArgb(60, 100, 150);
            lblTitle.Location = new Point(31, 28);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(185, 37);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "发现新版本！";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblVersion.Location = new Point(36, 78);
            lblVersion.Margin = new Padding(5, 0, 5, 0);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(300, 24);
            lblVersion.TabIndex = 5;
            lblVersion.Text = "当前版本：1.0.0 → 最新版本：1.0.1";
            // 
            // txtUpdateDesc
            // 
            txtUpdateDesc.BackColor = Color.White;
            txtUpdateDesc.BorderStyle = BorderStyle.FixedSingle;
            txtUpdateDesc.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtUpdateDesc.Location = new Point(41, 155);
            txtUpdateDesc.Margin = new Padding(5, 4, 5, 4);
            txtUpdateDesc.Multiline = true;
            txtUpdateDesc.Name = "txtUpdateDesc";
            txtUpdateDesc.ReadOnly = true;
            txtUpdateDesc.ScrollBars = ScrollBars.Vertical;
            txtUpdateDesc.Size = new Size(698, 197);
            txtUpdateDesc.TabIndex = 3;
            txtUpdateDesc.Text = "1. 修复了数据加载慢的问题\n2. 新增导出Excel功能\n3. 优化界面响应速度";
            // 
            // lblDescTitle
            // 
            lblDescTitle.AutoSize = true;
            lblDescTitle.Font = new Font("微软雅黑", 10F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblDescTitle.Location = new Point(36, 120);
            lblDescTitle.Margin = new Padding(5, 0, 5, 0);
            lblDescTitle.Name = "lblDescTitle";
            lblDescTitle.Size = new Size(112, 27);
            lblDescTitle.TabIndex = 4;
            lblDescTitle.Text = "更新说明：";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(42, 383);
            progressBar.Margin = new Padding(5, 4, 5, 4);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(699, 35);
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.TabIndex = 3;
            progressBar.Visible = false;
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Font = new Font("微软雅黑", 8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblProgress.Location = new Point(41, 445);
            lblProgress.Margin = new Padding(5, 0, 5, 0);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(86, 21);
            lblProgress.TabIndex = 2;
            lblProgress.Text = "准备下载...";
            lblProgress.Visible = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(220, 220, 220);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("微软雅黑", 10F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnUpdate.Location = new Point(42, 507);
            btnUpdate.Margin = new Padding(5, 4, 5, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(189, 49);
            btnUpdate.TabIndex = 0;
            btnUpdate.Text = "立即更新";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            btnUpdate.MouseEnter += btn_MouseEnter;
            btnUpdate.MouseLeave += btn_MouseLeave;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(220, 220, 220);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("微软雅黑", 10F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnCancel.Location = new Point(552, 507);
            btnCancel.Margin = new Padding(5, 4, 5, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(189, 49);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "关闭";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            btnCancel.MouseEnter += btn_MouseEnter;
            btnCancel.MouseLeave += btn_MouseLeave;
            // 
            // AutoUp
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(786, 593);
            Controls.Add(btnCancel);
            Controls.Add(btnUpdate);
            Controls.Add(lblProgress);
            Controls.Add(progressBar);
            Controls.Add(txtUpdateDesc);
            Controls.Add(lblDescTitle);
            Controls.Add(lblVersion);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5, 4, 5, 4);
            Name = "AutoUp";
            Text = "发现新版本";
            Load += AutoUp_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.TextBox txtUpdateDesc;
        private System.Windows.Forms.Label lblDescTitle;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnCancel;
    }
}