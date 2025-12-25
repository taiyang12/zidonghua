namespace TestProPrint
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.ModelLst = new System.Windows.Forms.ListBox();
            this.TimeText = new AntdUI.Input();
            this.MoText = new AntdUI.Input();
            this.SNText = new AntdUI.Input();
            this.label5 = new AntdUI.Label();
            this.label4 = new AntdUI.Label();
            this.label3 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
            this.CodeText = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.PrintBtn = new AntdUI.Button();
            this.SuspendLayout();
            // 
            // ModelLst
            // 
            this.ModelLst.FormattingEnabled = true;
            this.ModelLst.ItemHeight = 15;
            this.ModelLst.Location = new System.Drawing.Point(149, 154);
            this.ModelLst.Name = "ModelLst";
            this.ModelLst.Size = new System.Drawing.Size(293, 229);
            this.ModelLst.TabIndex = 22;
            // 
            // TimeText
            // 
            this.TimeText.Location = new System.Drawing.Point(532, 319);
            this.TimeText.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TimeText.Name = "TimeText";
            this.TimeText.Size = new System.Drawing.Size(207, 32);
            this.TimeText.TabIndex = 21;
            // 
            // MoText
            // 
            this.MoText.Location = new System.Drawing.Point(532, 241);
            this.MoText.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MoText.Name = "MoText";
            this.MoText.Size = new System.Drawing.Size(207, 32);
            this.MoText.TabIndex = 20;
            // 
            // SNText
            // 
            this.SNText.Location = new System.Drawing.Point(532, 173);
            this.SNText.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SNText.Name = "SNText";
            this.SNText.Size = new System.Drawing.Size(207, 32);
            this.SNText.TabIndex = 19;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(461, 319);
            this.label5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 32);
            this.label5.TabIndex = 18;
            this.label5.Text = "Time:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(461, 241);
            this.label4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 32);
            this.label4.TabIndex = 17;
            this.label4.Text = "MOCode:";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(461, 173);
            this.label3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 32);
            this.label3.TabIndex = 16;
            this.label3.Text = "SNCode:";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(62, 144);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 43);
            this.label2.TabIndex = 15;
            this.label2.Text = "模板列表:";
            // 
            // CodeText
            // 
            this.CodeText.Location = new System.Drawing.Point(149, 68);
            this.CodeText.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CodeText.Name = "CodeText";
            this.CodeText.Size = new System.Drawing.Size(485, 52);
            this.CodeText.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(62, 77);
            this.label1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 43);
            this.label1.TabIndex = 13;
            this.label1.Text = "请扫码:";
            // 
            // PrintBtn
            // 
            this.PrintBtn.Location = new System.Drawing.Point(640, 77);
            this.PrintBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PrintBtn.Name = "PrintBtn";
            this.PrintBtn.Size = new System.Drawing.Size(99, 35);
            this.PrintBtn.TabIndex = 12;
            this.PrintBtn.Text = "打印";
            this.PrintBtn.Type = AntdUI.TTypeMini.Primary;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ModelLst);
            this.Controls.Add(this.TimeText);
            this.Controls.Add(this.MoText);
            this.Controls.Add(this.SNText);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CodeText);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.PrintBtn);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox ModelLst;
        private AntdUI.Input TimeText;
        private AntdUI.Input MoText;
        private AntdUI.Input SNText;
        private AntdUI.Label label5;
        private AntdUI.Label label4;
        private AntdUI.Label label3;
        private AntdUI.Label label2;
        private AntdUI.Input CodeText;
        private AntdUI.Label label1;
        private AntdUI.Button PrintBtn;
    }
}

