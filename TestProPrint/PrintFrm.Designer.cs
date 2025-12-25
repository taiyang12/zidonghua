using System.Drawing;
using System.Windows.Forms;
using AntdUI;
using System;

namespace TestProPrint
{
    partial class PrintFrm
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
            this.PrintBtn = new AntdUI.Button();
            this.label1 = new AntdUI.Label();
            this.CodeText = new AntdUI.Input();
            this.label2 = new AntdUI.Label();
            this.label3 = new AntdUI.Label();
            this.label4 = new AntdUI.Label();
            this.label5 = new AntdUI.Label();
            this.SNText = new AntdUI.Input();
            this.MoText = new AntdUI.Input();
            this.TimeText = new AntdUI.Input();
            this.ModelLst = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // PrintBtn
            // 
            this.PrintBtn.Location = new System.Drawing.Point(596, 52);
            this.PrintBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PrintBtn.Name = "PrintBtn";
            this.PrintBtn.Size = new System.Drawing.Size(99, 35);
            this.PrintBtn.TabIndex = 0;
            this.PrintBtn.Text = "打印";
            this.PrintBtn.Type = AntdUI.TTypeMini.Primary;
            this.PrintBtn.Click += new System.EventHandler(this.PrintBtn_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(18, 52);
            this.label1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 43);
            this.label1.TabIndex = 1;
            this.label1.Text = "请扫码:";
            // 
            // CodeText
            // 
            this.CodeText.Location = new System.Drawing.Point(105, 43);
            this.CodeText.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CodeText.Name = "CodeText";
            this.CodeText.Size = new System.Drawing.Size(485, 52);
            this.CodeText.TabIndex = 2;
            this.CodeText.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CodeText_KeyDown);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(18, 119);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 43);
            this.label2.TabIndex = 4;
            this.label2.Text = "模板列表:";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(417, 148);
            this.label3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 32);
            this.label3.TabIndex = 5;
            this.label3.Text = "SNCode:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(417, 216);
            this.label4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 32);
            this.label4.TabIndex = 6;
            this.label4.Text = "MOCode:";
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(417, 294);
            this.label5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 32);
            this.label5.TabIndex = 7;
            this.label5.Text = "Time:";
            // 
            // SNText
            // 
            this.SNText.Location = new System.Drawing.Point(488, 148);
            this.SNText.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SNText.Name = "SNText";
            this.SNText.Size = new System.Drawing.Size(207, 32);
            this.SNText.TabIndex = 8;
            // 
            // MoText
            // 
            this.MoText.Location = new System.Drawing.Point(488, 216);
            this.MoText.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MoText.Name = "MoText";
            this.MoText.Size = new System.Drawing.Size(207, 32);
            this.MoText.TabIndex = 9;
            // 
            // TimeText
            // 
            this.TimeText.Location = new System.Drawing.Point(488, 294);
            this.TimeText.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TimeText.Name = "TimeText";
            this.TimeText.Size = new System.Drawing.Size(207, 32);
            this.TimeText.TabIndex = 10;
            // 
            // ModelLst
            // 
            this.ModelLst.FormattingEnabled = true;
            this.ModelLst.ItemHeight = 15;
            this.ModelLst.Location = new System.Drawing.Point(105, 129);
            this.ModelLst.Name = "ModelLst";
            this.ModelLst.Size = new System.Drawing.Size(293, 229);
            this.ModelLst.TabIndex = 11;
            // 
            // PrintFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(887, 470);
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
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "PrintFrm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.PrintFrm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Button PrintBtn;
        private AntdUI.Label label1;
        private AntdUI.Input CodeText;
        private AntdUI.Label label2;
        private AntdUI.Label label3;
        private AntdUI.Label label4;
        private AntdUI.Label label5;
        private AntdUI.Input SNText;
        private AntdUI.Input MoText;
        private AntdUI.Input TimeText;
        private ListBox ModelLst;
    }
}
