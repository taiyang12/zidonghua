using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms;

namespace TestPro.Dialog
{
    public partial class WorkNoDialog : Form
    {
        private readonly Regex _validationRegex = new Regex(@"-?[1-9]\d*");

        public WorkNoDialog()
        {
            InitializeComponent();
        }

        public string SNCode
        {
            get { return WorkBill.Text; }
            set { WorkBill.Text = value; }
        }

        public void BackResult()
        {
            SNCode = WorkBill.Text;
        }

        private void WorkNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //添加回车事件了!
                if (!string.IsNullOrWhiteSpace(WorkBill.Text.Trim()))
                {
                    if (!_validationRegex.IsMatch(WorkBill.Text))
                    {
                        MessageBox.Show("产品SN码格式不正确!", "提示");
                    }
                    else
                    {
                        SNCode = WorkBill.Text;
                        this.DialogResult = DialogResult.OK;
                    }
                }
                else
                {
                    MessageBox.Show("请扫描或者输入被测试产品SN码!", "提示");
                }
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(WorkBill.Text.Trim()))
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("请扫描或者输入被测试产品SN码", "提示");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void WorkNoDialog_Load(object sender, EventArgs e)
        {
            BtnOk.Visible = false;
            button1.Visible = false;
        }
    }
}