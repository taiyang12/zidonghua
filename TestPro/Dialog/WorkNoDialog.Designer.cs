namespace TestPro.Dialog
{
    partial class WorkNoDialog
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
            WorkBill = new TextBox();
            BtnOk = new AntdUI.Button();
            button1 = new AntdUI.Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 13F);
            label1.Location = new Point(160, 36);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(197, 24);
            label1.TabIndex = 0;
            label1.Text = "请扫码被测试产品SN号";
            // 
            // WorkBill
            // 
            WorkBill.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold);
            WorkBill.Location = new Point(129, 73);
            WorkBill.Margin = new Padding(2, 2, 2, 2);
            WorkBill.Name = "WorkBill";
            WorkBill.Size = new Size(243, 30);
            WorkBill.TabIndex = 1;
            WorkBill.KeyDown += WorkNo_KeyDown;
            // 
            // BtnOk
            // 
            BtnOk.Location = new Point(160, 119);
            BtnOk.Margin = new Padding(2, 2, 2, 2);
            BtnOk.Name = "BtnOk";
            BtnOk.Size = new Size(85, 41);
            BtnOk.TabIndex = 2;
            BtnOk.Text = "确认";
            BtnOk.Type = AntdUI.TTypeMini.Success;
            BtnOk.Click += BtnOk_Click;
            // 
            // button1
            // 
            button1.Location = new Point(263, 119);
            button1.Margin = new Padding(2, 2, 2, 2);
            button1.Name = "button1";
            button1.Size = new Size(85, 41);
            button1.TabIndex = 3;
            button1.Text = "取消";
            button1.Type = AntdUI.TTypeMini.Warn;
            button1.Click += button1_Click;
            // 
            // WorkNoDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 199);
            Controls.Add(button1);
            Controls.Add(BtnOk);
            Controls.Add(WorkBill);
            Controls.Add(label1);
            Margin = new Padding(2, 2, 2, 2);
            Name = "WorkNoDialog";
            Text = "扫描SN码";
            Load += WorkNoDialog_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox WorkBill;
        private AntdUI.Button BtnOk;
        private AntdUI.Button button1;
    }
}